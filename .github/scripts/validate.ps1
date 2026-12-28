param([Parameter(Mandatory)][string]$Archive)

$ErrorActionPreference = 'Stop'
Set-Location "$PSScriptRoot/../.."

function Read-ProjectJson([string]$Path) {
    Get-Content -LiteralPath $Path -Raw -Encoding utf8 | ConvertFrom-Json -AsHashtable
}

$projectFile = 'sbox_forced_entry.sbproj'
$project = Read-ProjectJson $projectFile
if ($project.Type -cne 'addon' -or $project.Metadata.ParentPackage -cne 'facepunch.sandbox') {
    throw 'Expected an add-on for facepunch.sandbox'
}

$scriptFile = 'Assets/forced_entry.server.csx'
$langFile = 'Assets/resources/forced_entry.lang'
$sceneFile = "Assets/$($project.Metadata.StartupScene)"
if (($project.Resources -split '\s*[,;]\s*') -cnotcontains 'forced_entry.server.csx') {
    throw "Missing $scriptFile in project Resources"
}
$null = Read-ProjectJson $sceneFile
foreach ($file in Get-ChildItem ProjectSettings -Filter '*.config') {
    $null = Read-ProjectJson $file.FullName
}

# Parse source without executing it or requiring an s&box installation.
Add-Type -AssemblyName Microsoft.CodeAnalysis.CSharp
foreach ($file in Get-ChildItem Assets, Code, Editor -Recurse -File -Include '*.cs', '*.csx') {
    $tree = [Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree]::ParseText((Get-Content $file.FullName -Raw))
    foreach ($diagnostic in $tree.GetDiagnostics()) {
        if ($diagnostic.Severity -eq 'Error') { throw "$file $diagnostic" }
    }
    if ($file.FullName -eq (Resolve-Path $scriptFile).Path) { $root = $tree.GetRoot() }
}

$lang = Read-ProjectJson $langFile
if ($lang['@prefix'] -cne 'forced_entry') { throw "Invalid prefix in $langFile" }
$keys = [regex]::Matches($root.ToString(), '"#forced_entry\.([^"]+)"') |
    ForEach-Object { $_.Groups[1].Value } | Sort-Object -Unique
if (!$keys) { throw 'No localization keys found' }
foreach ($key in $keys) {
    foreach ($locale in 'en', 'ru') {
        if (!$lang.Contains($key) -or [string]::IsNullOrWhiteSpace($lang[$key][$locale])) {
            throw "Missing $locale translation for $key"
        }
    }
}

$settings = $root.Members | Where-Object { $_.Identifier.ValueText -ceq 'ForcedEntrySettings' }
$defaults = @{}
foreach ($member in $settings.Members) {
    if ($member -is [Microsoft.CodeAnalysis.CSharp.Syntax.PropertyDeclarationSyntax]) {
        $defaults[$member.Identifier.ValueText] = $member.Initializer.Value.ToString() -creplace '^ForcedEntryMode\.|(?<=\d)f$',''
    }
}
if (!$defaults.Count) { throw 'No settings found' }
$docs = 'README.md', 'README.ru.md'
foreach ($doc in $docs) {
    $seen = @()
    foreach ($line in Get-Content $doc) {
        if ($line -match '^\|\s*`([^`]+)`\s*\|\s*`([^`]+)`\s*\|') {
            $name = $Matches[1]
            if ($defaults.Keys -cnotcontains $name -or $defaults[$name] -cne $Matches[2] -or $seen -ccontains $name) {
                throw "Unexpected or duplicate setting in $doc — $line"
            }
            $seen += $name
        }
    }
    foreach ($name in $defaults.Keys) {
        if ($seen -cnotcontains $name) { throw "Missing $name in $doc" }
    }
}

# Package only tracked project files from the exact commit being tested.
$paths = @($projectFile, 'Assets', 'Code', 'Editor', 'ProjectSettings', 'LICENSE') + $docs
git archive --format=zip --output=$Archive HEAD -- $paths
if ($LASTEXITCODE) { throw 'git archive failed' }
$zip = [IO.Compression.ZipFile]::OpenRead($Archive)
try {
    foreach ($file in $scriptFile, $langFile, $sceneFile) {
        $null = Read-ProjectJson "$file.meta"
        foreach ($entry in $file, "$file.meta") {
            if (!$zip.GetEntry($entry).Length) { throw "Missing or empty archive entry $entry" }
        }
    }
    Write-Output "Validated $($defaults.Count) settings, $($keys.Count) translations per language and $($zip.Entries.Count) ZIP entries."
} finally {
    $zip.Dispose()
}
