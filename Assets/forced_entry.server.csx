/* Forced Entry, based on Rough Breaking Door by Hazardooo
MIT License

Copyright (c) 2024 Pavel

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
*/
public enum ForcedEntryMode
{
    [Title( "#forced_entry.classic" )] Classic,
    [Title( "#forced_entry.physics" )] Physics,
    [Title( "#forced_entry.hybrid" )] Hybrid
}

public sealed class ForcedEntrySettings
{
    [Property, Title( "#forced_entry.enabled" ), Group( "#forced_entry.group.basic" ), Order( 0 )]
    public bool ActiveBreach { get; set; } = true;

    [Property, Title( "#forced_entry.mode" ), Group( "#forced_entry.group.basic" ), Order( 1 )]
    public ForcedEntryMode Mode { get; set; } = ForcedEntryMode.Hybrid;

    [Property, Title( "#forced_entry.health" ), Group( "#forced_entry.group.basic" ), Order( 2 ), Range( 1, 1000 ), Step( 1f )]
    public float InitialHealth { get; set; } = 100f;

    [Property, Title( "#forced_entry.hingehealth" ), Group( "#forced_entry.group.basic" ), Order( 3 ), Range( 1, 200 ), Step( 1f )]
    public float HingeHealth { get; set; } = 20f;

    [Property, Title( "#forced_entry.recovery" ), Group( "#forced_entry.group.basic" ), Order( 4 ), Range( 0, 300 ), Step( 1f )]
    public float Recovery { get; set; } = 30f;

    [Property, Title( "#forced_entry.hingerepairdelay" ), Group( "#forced_entry.group.basic" ), Order( 5 ), Range( 1, 600 ), Step( 1f )]
    public float HingeRepairDelay { get; set; } = 60f;

    [Property, Title( "#forced_entry.launchmultiplier" ), Group( "#forced_entry.group.basic" ), Order( 6 ), Range( 0, 5 ), Step( 0.1f )]
    public float LaunchMultiplier { get; set; } = 1f;

    [Property, Title( "#forced_entry.sound.enabled" ), Group( "#forced_entry.group.basic" ), Order( 7 )]
    public bool SoundEnabled { get; set; } = true;

    [Property, Title( "#forced_entry.effects.enabled" ), Group( "#forced_entry.group.basic" ), Order( 8 )]
    public bool EffectsEnabled { get; set; } = true;

    [Property, Title( "#forced_entry.bullet.enabled" ), Group( "#forced_entry.group.advanced" ), Order( 9 )]
    public bool BulletEnabled { get; set; } = true;

    [Property, Title( "#forced_entry.bullet.multiplier" ), Group( "#forced_entry.group.advanced" ), Order( 10 ), Range( 0, 10 ), Step( 0.1f )]
    public float BulletDamageMultiplier { get; set; } = 1f;

    [Property, Title( "#forced_entry.bullet.speed" ), Group( "#forced_entry.group.advanced" ), Order( 11 ), Range( 1, 2000 ), Step( 1f )]
    public float Speed { get; set; } = 500f;

    [Property, Title( "#forced_entry.handle.multiplier" ), Group( "#forced_entry.group.advanced" ), Order( 12 ), Range( 0, 10 ), Step( 0.1f )]
    public float Multiplier { get; set; } = 2f;

    [Property, Title( "#forced_entry.handle.radius" ), Group( "#forced_entry.group.advanced" ), Order( 13 ), Range( 0, 50 ), Step( 0.5f )]
    public float Radius { get; set; } = 5f;

    [Property, Title( "#forced_entry.blast.enabled" ), Group( "#forced_entry.group.advanced" ), Order( 14 )]
    public bool ExplosionEnabled { get; set; } = true;

    [Property, Title( "#forced_entry.blast.multiplier" ), Group( "#forced_entry.group.advanced" ), Order( 15 ), Range( 0, 10 ), Step( 0.1f )]
    public float ExplosionDamageMultiplier { get; set; } = 1.5f;

    [Property, Title( "#forced_entry.blast.speed" ), Group( "#forced_entry.group.advanced" ), Order( 16 ), Range( 1, 2000 ), Step( 1f )]
    public float ExplosionOpenSpeed { get; set; } = 800f;

    [Property, Title( "#forced_entry.blast.minimum" ), Group( "#forced_entry.group.advanced" ), Order( 17 ), Range( 0, 500 ), Step( 1f )]
    public float MinimumExplosionDamage { get; set; } = 0f;

    [Property, Title( "#forced_entry.detachthreshold" ), Group( "#forced_entry.group.advanced" ), Order( 18 ), Range( 0, 500 ), Step( 1f )]
    public float DetachThreshold { get; set; } = 75f;

    [Property, Title( "#forced_entry.impactdamageenabled" ), Group( "#forced_entry.group.advanced" ), Order( 19 )]
    public bool ImpactDamageEnabled { get; set; } = false;

    [Property, Title( "#forced_entry.debrislifetime" ), Group( "#forced_entry.group.advanced" ), Order( 20 ), Range( 0, 300 ), Step( 1f )]
    public float DebrisLifetime { get; set; } = 15f;

    [Property, Title( "#forced_entry.hingesenabled" ), Group( "#forced_entry.group.advanced" ), Order( 21 )]
    public bool HingesEnabled { get; set; } = true;

    [Property, Title( "#forced_entry.hingeradius" ), Group( "#forced_entry.group.advanced" ), Order( 22 ), Range( 0, 20 ), Step( 0.5f )]
    public float HingeRadius { get; set; } = 5f;

    [Property, Title( "#forced_entry.hingeautorepair" ), Group( "#forced_entry.group.advanced" ), Order( 23 )]
    public bool HingeAutoRepair { get; set; } = true;

    [Property, Title( "#forced_entry.sound.volume" ), Group( "#forced_entry.group.advanced" ), Order( 24 ), Range( 0, 100 ), Step( 1f )]
    public float SoundVolume { get; set; } = 100f;

    private bool CanDetach()
    {
        return Mode != ForcedEntryMode.Classic;
    }

    public bool CanDamageHinges()
    {
        return HingesEnabled && CanDetach();
    }

    public bool ShouldDetach( bool hingesBroken, float blastDamage )
    {
        if ( hingesBroken ) return CanDamageHinges();
        if ( !CanDetach() ) return false;
        return blastDamage > 0 && (Mode == ForcedEntryMode.Physics || blastDamage >= DetachThreshold);
    }

    public void Normalize()
    {
        SoundVolume = Math.Clamp( SoundVolume, 0f, 100f );
        HingeRepairDelay = Math.Clamp( HingeRepairDelay, 1f, 600f );
        HingeHealth = MathF.Max( 1f, HingeHealth );
        HingeRadius = MathF.Max( 0f, HingeRadius );
        DetachThreshold = MathF.Max( 0f, DetachThreshold );
        LaunchMultiplier = Math.Clamp( LaunchMultiplier, 0f, 5f );
        DebrisLifetime = MathF.Max( 0f, DebrisLifetime );
        InitialHealth = MathF.Max( 1f, InitialHealth );
        Multiplier = MathF.Max( 0f, Multiplier );
        Radius = MathF.Max( 0f, Radius );
        Speed = MathF.Max( 1f, Speed );
        Recovery = MathF.Max( 0f, Recovery );
        BulletDamageMultiplier = MathF.Max( 0f, BulletDamageMultiplier );
        ExplosionDamageMultiplier = MathF.Max( 0f, ExplosionDamageMultiplier );
        ExplosionOpenSpeed = MathF.Max( 1f, ExplosionOpenSpeed );
        MinimumExplosionDamage = MathF.Max( 0f, MinimumExplosionDamage );
    }
}

public enum ForcedEntryPreset
{
    [Title( "#forced_entry.arcade" )] Arcade,
    [Title( "#forced_entry.balanced" )] Balanced,
    [Title( "#forced_entry.realistic" )] Realistic,
    [Title( "#forced_entry.custom" )] Custom
}

[Title( "Forced Entry" ), Group( "#spawnmenu.utility.group.server" ), Icon( "meeting_room" ), Order( 50 )]
public sealed class ForcedEntryPage : UtilityPage
{
    private ForcedEntryEditor editor;

    public override bool IsPageVisible() => Networking.IsHost;

    public override void Tick()
    {
        if ( !Networking.IsHost )
        {
            Delete();
            return;
        }

        var system = Game.ActiveScene.GetSystem<ForcedEntrySystem>();
        if ( system == null || system.Current == null ) return;
        if ( editor == null )
        {
            AddClass( "page" );
            editor = new ForcedEntryEditor();
            var options = AddChild<UISheet>();
            options.PropertyFilter = editor.IsOption;
            options.Target = editor;
            editor.Fields = AddChild<UISheet>();
            editor.Fields.PropertyFilter = editor.IsVisible;
            var actions = AddChild<UISheet>();
            actions.PropertyFilter = editor.IsAction;
            actions.Target = editor;
            editor.Status = AddChild<Sandbox.UI.Label>();
        }
        if ( editor.Source != system.Current ) editor.Load( system.Current );
    }
}

// Only the draft is bound to controls. A menu edit must not mutate live door state.
public sealed class ForcedEntryEditor
{
    public UISheet Fields { get; set; }
    public Sandbox.UI.Label Status { get; set; }
    public ForcedEntrySettings Source { get; set; }
    private ForcedEntrySettings Draft => (ForcedEntrySettings)Fields.Target;
    private bool advanced;
    private bool custom;

    public bool IsOption( SerializedProperty p ) => !p.IsMethod && UISheet.PropertiesAndButtons( p );
    public bool IsAction( SerializedProperty p ) => p.IsMethod && UISheet.PropertiesAndButtons( p );
    public bool IsVisible( SerializedProperty p ) => UISheet.PropertiesAndButtons( p ) &&
        (advanced || p.GroupName == "#forced_entry.group.basic");

    [Property, Title( "#forced_entry.advanced" ), Order( 1 )]
    public bool Advanced
    {
        get => advanced;
        set
        {
            if ( advanced == value ) return;
            advanced = value;
            Fields.Rebuild();
        }
    }

    // Presets only own these five values. The saved JSON stays editable without a preset override.
    private static readonly ForcedEntrySettings Arcade = new ForcedEntrySettings
    {
        InitialHealth = 50, HingeHealth = 10, Recovery = 10, HingeRepairDelay = 20, DetachThreshold = 40
    };
    private static readonly ForcedEntrySettings Balanced = new ForcedEntrySettings();
    private static readonly ForcedEntrySettings Realistic = new ForcedEntrySettings
    {
        InitialHealth = 200, HingeHealth = 40, Recovery = 120, HingeRepairDelay = 180, DetachThreshold = 150
    };

    private bool Matches( ForcedEntrySettings values )
    {
        return Draft.InitialHealth == values.InitialHealth && Draft.HingeHealth == values.HingeHealth &&
            Draft.Recovery == values.Recovery && Draft.HingeRepairDelay == values.HingeRepairDelay &&
            Draft.DetachThreshold == values.DetachThreshold;
    }

    [Property, Title( "#forced_entry.preset" ), Order( 0 )]
    public ForcedEntryPreset Preset
    {
        get
        {
            if ( custom || Draft == null ) return ForcedEntryPreset.Custom;
            if ( Matches( Balanced ) ) return ForcedEntryPreset.Balanced;
            if ( Matches( Arcade ) ) return ForcedEntryPreset.Arcade;
            if ( Matches( Realistic ) ) return ForcedEntryPreset.Realistic;
            return ForcedEntryPreset.Custom;
        }
        set
        {
            custom = value == ForcedEntryPreset.Custom;
            if ( custom ) return;
            var values = value == ForcedEntryPreset.Arcade ? Arcade :
                value == ForcedEntryPreset.Realistic ? Realistic : Balanced;
            Draft.InitialHealth = values.InitialHealth;
            Draft.HingeHealth = values.HingeHealth;
            Draft.Recovery = values.Recovery;
            Draft.HingeRepairDelay = values.HingeRepairDelay;
            Draft.DetachThreshold = values.DetachThreshold;
            Fields.Rebuild();
            Status.Text = "#forced_entry.pending";
        }
    }

    public void Load( ForcedEntrySettings settings )
    {
        Source = settings;
        custom = false;
        Fields.Target = Json.Deserialize<ForcedEntrySettings>( Json.Serialize( settings ) );
        Status.Text = "";
    }

    [Button( "#forced_entry.apply", "save" ), Order( 0 )]
    public void Save()
    {
        if ( !Networking.IsHost ) return;
        var system = Game.ActiveScene.GetSystem<ForcedEntrySystem>();
        if ( system == null || system.Current != Source ) return;
        system.Save( Draft );
        Load( system.Current );
        Status.Text = "#forced_entry.saved";
    }

    [Button( "#forced_entry.defaults", "restart_alt" ), Order( 1 )]
    public void Defaults()
    {
        custom = false;
        Fields.Target = new ForcedEntrySettings();
        Status.Text = "#forced_entry.pending";
    }
}

// Read old opt-outs without writing obsolete keys into new configurations.
public sealed class ForcedEntryLegacyOptions
{
    public bool DetachEnabled { get; set; } = true;
    public bool ShotgunDetachEnabled { get; set; } = true;

    public void Migrate( ForcedEntrySettings settings )
    {
        if ( !DetachEnabled ) settings.Mode = ForcedEntryMode.Classic;
        if ( !ShotgunDetachEnabled ) settings.HingesEnabled = false;
    }
}

public sealed class ForcedEntrySystem : GameObjectSystem
{
    public ForcedEntrySystem( Scene scene ) : base( scene )
    {
        Listen( GameObjectSystem.Stage.StartUpdate, 0, Scan, "Forced Entry" );
    }

    private TimeUntil nextScan;
    private const string SettingsPath = "forced_entry.json";
    public ForcedEntrySettings Current { get; set; }

    private TimeUntil nextRead;
    private string lastJson;

    private void ReadSettings()
    {
        if ( !FileSystem.Data.FileExists( SettingsPath ) )
            FileSystem.Data.WriteJson( SettingsPath, new ForcedEntrySettings() );

        var json = FileSystem.Data.ReadAllText( SettingsPath );
        if ( json == lastJson ) return;
        lastJson = json;
        var updated = FileSystem.Data.ReadJsonOrDefault<ForcedEntrySettings>( SettingsPath, null );
        if ( updated == null )
        {
            Log.Warning( "Forced Entry: invalid forced_entry.json, keeping previous settings." );
            return;
        }

        if ( json.Contains( "DetachEnabled", StringComparison.OrdinalIgnoreCase ) )
        {
            var legacy = FileSystem.Data.ReadJsonOrDefault<ForcedEntryLegacyOptions>( SettingsPath, null );
            if ( legacy == null )
            {
                Log.Warning( "Forced Entry: invalid legacy options, keeping previous settings." );
                return;
            }
            legacy.Migrate( updated );
        }
        updated.Normalize();
        Apply( updated );
    }

    public void Save( ForcedEntrySettings draft )
    {
        if ( !Networking.IsHost || Scene.IsEditor ) return;
        draft.Normalize();
        FileSystem.Data.WriteJson( SettingsPath, draft );
        lastJson = FileSystem.Data.ReadAllText( SettingsPath );
        Apply( draft );
    }

    private void Apply( ForcedEntrySettings updated )
    {
        Current = updated;
        foreach ( var state in Scene.GetAllComponents<ForcedEntryDoor>() )
        {
            if ( state.Settings != null && state.Remaining > 0 )
                state.Remaining = (state.Remaining / state.Settings.InitialHealth) * Current.InitialHealth;
            state.Settings = Current;
        }

    }

    private void Scan()
    {
        if ( !Networking.IsHost || Scene.IsEditor || nextScan > 0 ) return;
        nextScan = 0.5f;
        if ( nextRead <= 0 )
        {
            nextRead = 3f;
            ReadSettings();
        }
        if ( Current == null || !Current.ActiveBreach ) return;
        foreach ( var door in Scene.GetAllComponents<Sandbox.Mapping.Door>() )
        {
            if ( door.GetComponent<ForcedEntryDoor>().IsValid() ) continue;
            var state = door.GameObject.AddComponent<ForcedEntryDoor>();
            state.Flags |= ComponentFlags.NotNetworked | ComponentFlags.NotSaved | ComponentFlags.NotCloned;
            state.Settings = Current;
        }
        foreach ( var leaf in Scene.GetAllComponents<Sandbox.Mapping.Door>() )
        {
            var mate = leaf.LinkedDoor;
            if ( !mate.IsValid() || mate == leaf ) continue;
            var a = leaf.GetComponent<ForcedEntryDoor>();
            var b = mate.GetComponent<ForcedEntryDoor>();
            if ( !a.IsValid() || !b.IsValid() || a.Link != null || b.Link != null ) continue;
            if ( mate.LinkedDoor.IsValid() && mate.LinkedDoor != leaf ) continue;
            var link = new ForcedEntryLink();
            link.Bind( leaf, mate );
            a.Link = link;
            b.Link = link;
        }
    }
}

// Build an inert visual copy. Never clone the door controller, map events or damage receiver.
public sealed class ForcedEntryDebris
{
    private GameObject body;
    private List<Component> hidden = new List<Component>();
    private TimeUntil expires;

    public bool Launch( Sandbox.Mapping.Door door, ForcedEntrySettings settings, Vector3 direction )
    {
        var shape = door.GetComponent<Collider>();
        if ( !shape.IsValid() || shape.IsTrigger || !shape.Enabled ) return false;
        var bounds = shape.LocalBounds;
        var size = bounds.Size * shape.WorldScale;
        if ( size.x <= 0 || size.y <= 0 || size.z <= 0 ) return false;

        body = new GameObject( false, "Forced Entry | Debris" );
        body.WorldPosition = shape.WorldTransform.PointToWorld( bounds.Center );
        body.WorldRotation = shape.WorldRotation;
        foreach ( var source in door.GetComponentsInChildren<ModelRenderer>( true ) )
        {
            if ( !source.Active || source.Model == null ) continue;
            var part = new GameObject( body, true, source.GameObject.Name );
            part.WorldTransform = source.WorldTransform;
            var mesh = part.AddComponent<ModelRenderer>();
            mesh.Model = source.Model;
            mesh.Tint = source.Tint;
            mesh.BodyGroups = source.BodyGroups;
            mesh.MaterialGroup = source.MaterialGroup;
            mesh.MaterialOverride = source.MaterialOverride;
            hidden.Add( source );
        }
        // Some map doors only have a collision hull.
        if ( hidden.Count == 0 )
        {
            var part = new GameObject( body, true, "Panel" );
            part.LocalScale = size / Model.Cube.Bounds.Size;
            part.AddComponent<ModelRenderer>().Model = Model.Cube;
        }
        foreach ( var collider in door.GetComponentsInChildren<Collider>( true ) )
        {
            if ( collider.Active && !collider.IsTrigger ) hidden.Add( collider );
        }

        // Give the loose panel clearance from the threshold and the adjacent leaf.
        body.AddComponent<BoxCollider>().Scale = size * 0.97f;
        var rigid = body.AddComponent<Rigidbody>();
        rigid.MassOverride = 30f;
        rigid.EnhancedCcd = true;
        rigid.EnableImpactDamage = settings.ImpactDamageEnabled;
        rigid.MinImpactDamageSpeed = 220f;
        rigid.ImpactDamage = 25f;

        foreach ( var item in hidden ) item.Enabled = false;
        body.Enabled = true;
        body.NetworkSpawn();
        var push = direction.Normal;
        rigid.Velocity = (push * 420f + Vector3.Up * 65f) * settings.LaunchMultiplier;
        rigid.AngularVelocity = Vector3.Cross( Vector3.Up, push ) * (4f * settings.LaunchMultiplier);
        expires = settings.DebrisLifetime;
        return true;
    }

    public void Tick()
    {
        if ( body.IsValid() && expires <= 0 ) body.Destroy();
    }

    public void Restore()
    {
        if ( body.IsValid() ) body.Destroy();
        foreach ( var item in hidden )
        {
            if ( item.IsValid() ) item.Enabled = true;
        }
        hidden.Clear();
    }
}

// Hinge coordinates stay in the leaf's local space, including during the tilt.
public sealed class ForcedEntryHinges
{
    private Vector3 upper;
    private Vector3 lower;
    private Vector3 normal;
    private bool ready;
    private float upperDamage;
    private float lowerDamage;
    private bool tilted;
    private Transform rest;
    private float repairStart = -1f;
    private Vector3 support;
    private float motionStart;
    private float startAngle;
    private float goalAngle;
    private float lastAngle;

    private bool Locate( Sandbox.Mapping.Door door )
    {
        var shape = door.GetComponent<Collider>();
        if ( !shape.IsValid() || shape.IsTrigger ) return false;
        var bounds = shape.LocalBounds;
        var center = bounds.Center;
        var size = bounds.Size;
        var pivot = door.Pivot.IsValid() ? door.WorldTransform.PointToLocal( door.Pivot.WorldPosition ) : Vector3.Zero;
        var widthAlongY = size.y > size.x;
        normal = widthAlongY ? Vector3.Forward : Vector3.Left;
        var edge = center;
        if ( widthAlongY ) edge.y += (pivot.y < center.y ? -0.5f : 0.5f) * size.y;
        else edge.x += (pivot.x < center.x ? -0.5f : 0.5f) * size.x;

        // Unmarked doors use the outer tenth at each end of the hinge edge.
        upper = edge + Vector3.Up * (size.z * 0.4f);
        lower = edge - Vector3.Up * (size.z * 0.4f);
        foreach ( var child in door.GameObject.Children )
        {
            var name = child.Name.ToLowerInvariant();
            if ( name == "hinge_top" ) upper = child.LocalPosition;
            if ( name == "hinge_bottom" ) lower = child.LocalPosition;
        }
        ready = upper.Distance( lower ) > 0.01f;
        return ready;
    }

    // Project through the panel so the same marker works from either face.
    private float DistanceTo( Sandbox.Mapping.Door door, Vector3 hit, Vector3 hinge )
    {
        var axis = door.WorldRotation * normal;
        var offset = hit - door.WorldTransform.PointToWorld( hinge );
        return (offset - axis * Vector3.Dot( offset, axis )).Length;
    }

    public int Target( Sandbox.Mapping.Door door, Vector3 hit, float radius )
    {
        if ( door.Mode != Sandbox.Mapping.Door.DoorMode.Rotating || radius <= 0 ) return 0;
        if ( !ready && !Locate( door ) ) return 0;
        var top = DistanceTo( door, hit, upper );
        var bottom = DistanceTo( door, hit, lower );
        if ( MathF.Min( top, bottom ) > radius ) return 0;
        return top < bottom ? 1 : -1;
    }

    // Store fractions so live changes to health preserve the damage already done.
    public bool IsBroken( int target )
    {
        return target == 1 ? upperDamage >= 1 : lowerDamage >= 1;
    }

    public bool Damage( int target, float damage, ForcedEntrySettings settings )
    {
        if ( settings.HingeAutoRepair )
            repairStart = Time.Now;

        var fraction = damage / settings.HingeHealth;
        if ( target == 1 ) upperDamage = MathF.Min( 1f, upperDamage + fraction );
        else lowerDamage = MathF.Min( 1f, lowerDamage + fraction );
        return upperDamage >= 1 && lowerDamage >= 1;
    }

    // Each leaf owns one clock. Repair never changes panel health or the breach cooldown.
    private void TickRepair( ForcedEntrySettings settings )
    {
        if ( !settings.HingeAutoRepair )
        {
            repairStart = -1f;
            return;
        }
        if ( upperDamage == 0 && lowerDamage == 0 ) return;
        if ( repairStart < 0 ) repairStart = Time.Now;
        if ( Time.Now - repairStart < settings.HingeRepairDelay ) return;

        upperDamage = 0f;
        lowerDamage = 0f;
        repairStart = -1f;
    }

    public void Tick( Sandbox.Mapping.Door door, ForcedEntrySettings settings )
    {
        TickRepair( settings );
        if ( !tilted && upperDamage < 1 && lowerDamage < 1 ) return;
        if ( door.State != Sandbox.Mapping.Door.DoorState.Closed )
        {
            // Moving doors belong to the map controller, including during repair.
            tilted = false;
            return;
        }

        var broken = upperDamage >= 1 || lowerDamage >= 1;
        // Retain the supporting pin until the return animation completes.
        if ( broken )
        {
            var pinPosition = upperDamage >= 1 ? lower : upper;
            if ( tilted && support != pinPosition ) Straighten( door );
            support = pinPosition;
        }
        Animate( door, broken ? 4f : 0f );
    }

    private void Animate( Sandbox.Mapping.Door door, float degrees )
    {
        if ( !tilted )
        {
            rest = door.LocalTransform;
            lastAngle = 0f;
            goalAngle = 0f;
            tilted = true;
        }
        if ( goalAngle != degrees )
        {
            motionStart = Time.Now;
            startAngle = lastAngle;
            goalAngle = degrees;
        }

        var t = Math.Clamp( (Time.Now - motionStart) / 0.32f, 0f, 1f );
        var angle = goalAngle + (startAngle - goalAngle) * (1f - t) * (1f - t);
        // Restore the exact cached pose before tiny rotations fall below engine precision.
        if ( goalAngle == 0 && angle < 0.02f )
        {
            Straighten( door );
            return;
        }
        if ( angle == lastAngle ) return;
        var pose = door.WorldTransform;
        var pin = pose.PointToWorld( support );
        var axis = pose.Rotation * normal;
        var arm = door.GetComponent<Collider>().GetWorldBounds().Center - pin;
        if ( Vector3.Dot( Vector3.Cross( axis, arm ), Vector3.Up ) > 0 ) axis = -axis;
        var turn = Rotation.FromAxis( axis, angle - lastAngle );
        door.WorldPosition = pin + turn * (pose.Position - pin);
        door.WorldRotation = turn * pose.Rotation;
        lastAngle = angle;
    }

    public void Straighten( Sandbox.Mapping.Door door )
    {
        if ( tilted && door.IsValid() ) door.LocalTransform = rest;
        tilted = false;
    }
}

// A linked door forwards Close even when the other leaf has IsUsable disabled.
// Keep one snapshot for the pair until both recovery timers have finished.
public sealed class ForcedEntryLink
{
    private Sandbox.Mapping.Door first;
    private Sandbox.Mapping.Door second;
    private bool reverseLink;
    private int recovering;

    private void Sync( Sandbox.Mapping.Door leaf )
    {
        if ( leaf.IsValid() && leaf.GameObject.Network.Active ) leaf.GameObject.Network.Refresh( leaf );
    }

    public void Bind( Sandbox.Mapping.Door a, Sandbox.Mapping.Door b )
    {
        first = a;
        second = b;
        reverseLink = b.LinkedDoor == a;
    }

    public void Suspend()
    {
        recovering++;
        if ( recovering != 1 || !first.IsValid() || !second.IsValid() ) return;
        first.LinkedDoor = null;
        if ( reverseLink ) second.LinkedDoor = null;
        Sync( first );
        Sync( second );
    }

    public void Resume()
    {
        recovering--;
        if ( recovering > 0 ) return;
        if ( first.IsValid() )
        {
            if ( second.IsValid() && !first.LinkedDoor.IsValid() ) first.LinkedDoor = second;
            Sync( first );
        }
        if ( second.IsValid() )
        {
            if ( reverseLink && first.IsValid() && !second.LinkedDoor.IsValid() ) second.LinkedDoor = first;
            Sync( second );
        }
    }
}

// Native networked components play once on every peer. Only the host creates them.
public sealed class ForcedEntryFeedback
{
    public void Play( ForcedEntrySettings settings, DamageInfo hit, bool hinge )
    {
        var audible = settings.SoundEnabled && settings.SoundVolume > 0;
        if ( !audible && !settings.EffectsEnabled ) return;

        var outward = (hit.Origin - hit.Position).Normal;
        if ( outward.LengthSquared < 0.01f ) outward = Vector3.Up;
        var pose = new Transform( hit.Position + outward * 2f, Rotation.LookAt( outward ) );
        GameObject prefab = null;
        if ( settings.EffectsEnabled )
            prefab = GameObject.GetPrefab( hinge ? "particles/sparks_heavy.prefab" : "particles/sparks_light.prefab" );
        var fx = prefab.IsValid() ? prefab.Clone( pose, null, false, "Forced Entry | Impact" ) : new GameObject( false, "Forced Entry | Impact" );
        fx.WorldTransform = pose;
        if ( audible ) AddSound( fx, hinge, settings.SoundVolume / 100f );
        var lifetime = fx.AddComponent<TemporaryEffect>();
        lifetime.DestroyAfterSeconds = 2f;
        fx.Enabled = true;
        fx.NetworkSpawn();
    }

    private void AddSound( GameObject fx, bool hinge, float volume )
    {
        var path = hinge ? "sounds/impacts/melee/impact-melee-metal.sound" : "sounds/vehicles/buggy/impact_medium.sound";
        var sound = Json.Deserialize<SoundEvent>( Json.Serialize( path ) );
        if ( sound != null )
        {
            var audio = fx.AddComponent<SoundPointComponent>();
            audio.SoundEvent = sound;
            audio.SoundOverride = true;
            audio.Volume = volume;
            audio.PlayOnStart = true;
            audio.Repeat = false;
        }
    }
}

// Classify the attack on the host. A display name or pellet count alone is ambiguous.
public static class ForcedEntryWeaponClassifier
{
    public static bool IsShotgun( GameObject source )
    {
        if ( !source.IsValid() ) return false;
        if ( source.Tags.Has( "shotgun" ) ) return true;

        var weapon = source.GetComponentInParent<BaseCombatWeapon>( true );
        if ( !weapon.IsValid() ) return false;
        if ( weapon is ShotgunWeapon ) return true;
        if ( weapon.GameObject != source && weapon.GameObject.Tags.Has( "shotgun" ) ) return true;
        if ( weapon.AttackDamageTags != null && weapon.AttackDamageTags.Contains( "shotgun" ) ) return true;
        var ammo = weapon.PrimaryAmmoType;
        if ( ammo != null && ammo.ResourcePath == "ammo/shotgun.ammo" ) return true;
        return weapon.HoldType == "shotgun" && weapon.Ballistics.Pellets > 1;
    }
}

public sealed class ForcedEntryDoor : Component
{
    public ForcedEntrySettings Settings { get; set; }
    public float Remaining { get; set; }
    private Prop receiver;
    private bool ownsReceiver;
    private Sandbox.Mapping.Door door;
    private float oldSpeed;
    private bool oldUsable;
    private bool changedDirection;
    private bool oldOpenAway;
    private float oldAngle;
    private TimeUntil recoverAt;
    private ForcedEntryDebris debris;
    private ForcedEntryHinges hinges;
    private bool hingeShot;
    private bool brokenHinges;
    private float volleyDamage;
    private GameObject volleyWeapon;
    private float volleyTime;
    public ForcedEntryLink Link { get; set; }
    private bool suspended;
    private ForcedEntryFeedback feedback = new ForcedEntryFeedback();
    private bool pendingVolley;
    private DamageInfo finalHit;

    protected override void OnStart()
    {
        if ( Settings == null || !Networking.IsHost ) return;
        Remaining = Settings.InitialHealth;
        door = GetComponent<Sandbox.Mapping.Door>();
        // Prop forwards host trace hits without requiring a script implementation of an in-parameter interface.
        receiver = GetComponent<Prop>();
        if ( !receiver.IsValid() )
        {
            receiver = GameObject.AddComponent<Prop>();
            ownsReceiver = true;
            receiver.Health = float.MaxValue;
            // Client weapons only report hits on damageable targets. Replicate the
            // native receiver, keeping ForcedEntryDoor and breach health host-only.
            if ( GameObject.Network.Active ) GameObject.Network.Refresh( receiver );
        }
        receiver.OnPropTakeDamage += Hit;
    }

    private void Hit( DamageInfo hit )
    {
        if ( !Networking.IsHost || !door.IsValid() || Remaining <= 0 ) return;
        if ( !float.IsFinite( hit.Damage ) || hit.Damage <= 0 ) return;
        if ( !Settings.ActiveBreach ) return;
        if ( hit.Tags.Contains( "melee" ) ) return;

        var blast = hit.IsExplosion || hit.Tags.Contains( "explosion" );
        if ( blast )
        {
            if ( !Settings.ExplosionEnabled || hit.Damage < Settings.MinimumExplosionDamage ) return;
        }
        else if ( !Settings.BulletEnabled ) return;

        var damage = hit.Damage * (blast ? Settings.ExplosionDamageMultiplier : Settings.BulletDamageMultiplier);
        if ( damage <= 0 || !float.IsFinite( damage ) ) return;
        var shotgun = !blast && hit.Tags.Contains( "shotgun" );
        if ( !blast && !shotgun )
        {
            if ( !hit.Tags.Contains( "bullet" ) ) return;
            shotgun = ForcedEntryWeaponClassifier.IsShotgun( hit.Weapon );
        }
        if ( pendingVolley && (!shotgun || volleyWeapon != hit.Weapon || volleyTime != Time.Now) )
        {
            FinishVolley();
            if ( Remaining <= 0 ) return;
        }

        // All pellets from a hinge shot count toward the individual hinges they hit.
        // A volley that damages hinges cannot also break the lock.
        if ( shotgun && !pendingVolley )
        {
            pendingVolley = true;
            volleyWeapon = hit.Weapon;
            volleyTime = Time.Now;
            volleyDamage = 0f;
            hingeShot = false;
        }

        if ( shotgun && Settings.CanDamageHinges() && door.Mode == Sandbox.Mapping.Door.DoorMode.Rotating )
        {
            if ( hinges == null ) hinges = new ForcedEntryHinges();
            var target = hinges.Target( door, hit.Position, Settings.HingeRadius );
            if ( target != 0 )
            {
                var intact = !hinges.IsBroken( target );
                brokenHinges = hinges.Damage( target, damage, Settings );
                if ( intact && hinges.IsBroken( target ) ) feedback.Play( Settings, hit, true );
                hingeShot = true;
                finalHit = hit;
                return;
            }
        }

        if ( !blast && !IsLockHit( hit.Position ) ) return;
        var dealt = blast ? damage : damage * Settings.Multiplier;
        if ( shotgun )
        {
            if ( hingeShot ) return;
            finalHit = hit;
            volleyDamage += dealt;
            return;
        }
        Remaining = MathF.Max( 0f, Remaining - dealt );
        if ( Remaining <= 0 ) Breach( hit, blast ? damage : 0f );
    }

    private void FinishVolley()
    {
        pendingVolley = false;
        volleyWeapon = null;
        if ( Settings.ActiveBreach )
        {
            if ( !hingeShot ) Remaining = MathF.Max( 0f, Remaining - volleyDamage );
            if ( brokenHinges || Remaining <= 0 ) Breach( finalHit, 0f );
        }
        finalHit = default;
    }

    private void ResetHinges()
    {
        if ( hinges != null ) hinges.Straighten( door );
        hinges = null;
        brokenHinges = false;
    }

    private void Breach( DamageInfo hit, float blastDamage )
    {
        var blast = blastDamage > 0;
        Remaining = 0f;
        if ( Link != null )
        {
            Link.Suspend();
            suspended = true;
        }
        oldSpeed = door.Speed;
        oldUsable = door.IsUsable;
        door.IsUsable = false;
        door.IsLocked = false;
        recoverAt = Settings.Recovery;
        // A sagging corner can intersect the frame. Start the free body in its fitted pose.
        var detach = door.Mode == Sandbox.Mapping.Door.DoorMode.Rotating && Settings.ShouldDetach( brokenHinges, blastDamage );
        var hingeRelease = brokenHinges;
        ResetHinges();
        if ( detach )
        {
            var copy = new ForcedEntryDebris();
            var center = GameObject.GetBounds().Center;
            var direction = (blast ? center : hit.Position) - hit.Origin;
            // A downward shot at the bottom hinge should push through the doorway, not into the floor.
            if ( hingeRelease && direction.z < 0 ) direction = new Vector3( direction.x, direction.y, 0f );
            if ( copy.Launch( door, Settings, direction ) )
            {
                debris = copy;
                if ( GameObject.Network.Active ) GameObject.Network.Refresh();
                return;
            }
        }
        door.Speed = blast ? Settings.ExplosionOpenSpeed : Settings.Speed;
        ChooseDirection( hit, blast );
        if ( GameObject.Network.Active ) GameObject.Network.Refresh( door );
        door.Open( hit.Attacker );
        if ( !blast && !hingeRelease ) feedback.Play( Settings, hit, false );
    }

    private void ChooseDirection( DamageInfo hit, bool blast )
    {
        if ( door.Mode != Sandbox.Mapping.Door.DoorMode.Rotating ||
            door.State != Sandbox.Mapping.Door.DoorState.Closed ) return;

        var pivot = door.Pivot.IsValid() ? door.Pivot : GameObject;
        var collider = GetComponent<Collider>();
        var center = collider.IsValid() ? collider.GetWorldBounds().Center : WorldPosition;
        var arm = center - pivot.WorldPosition;
        if ( arm.LengthSquared < 0.001f ) arm = hit.Position - pivot.WorldPosition;

        // The tangent of a positive rotation tells us which sign moves the panel away.
        var tangent = Vector3.Cross( pivot.WorldRotation.Up, arm );
        var push = blast ? center - hit.Origin : hit.Position - hit.Origin;
        var side = Vector3.Dot( tangent, push );
        if ( MathF.Abs( side ) < 0.001f ) return;

        var sign = side > 0 ? 1f : -1f;
        oldOpenAway = door.OpenAwayFromPlayer;
        oldAngle = door.TargetAngle;
        changedDirection = true;
        door.OpenAwayFromPlayer = false;
        door.TargetAngle = sign * MathF.Abs( oldAngle );
    }

    protected override void OnUpdate()
    {
        if ( !Networking.IsHost ) return;
        if ( !door.IsValid() )
        {
            Destroy();
            return;
        }
        if ( pendingVolley ) FinishVolley();
        if ( hinges != null )
        {
            if ( !Settings.ActiveBreach || !Settings.CanDamageHinges() ||
                !door.GetComponent<Collider>().IsValid() ) ResetHinges();
            else hinges.Tick( door, Settings );
        }
        if ( debris != null ) debris.Tick();
        if ( Remaining == 0 && (recoverAt <= 0 || !Settings.ActiveBreach) ) Restore();
    }

    private void ResumeLink()
    {
        if ( !suspended ) return;
        suspended = false;
        Link.Resume();
    }

    private void Restore()
    {
        if ( changedDirection )
        {
            door.TargetAngle = oldAngle;
            door.OpenAwayFromPlayer = oldOpenAway;
            changedDirection = false;
        }
        door.Speed = oldSpeed;
        door.IsUsable = oldUsable;
        ResumeLink();
        if ( debris != null )
        {
            debris.Restore();
            debris = null;
            if ( GameObject.Network.Active ) GameObject.Network.Refresh();
        }
        else if ( GameObject.Network.Active ) GameObject.Network.Refresh( door );
        Remaining = Settings.InitialHealth;
    }

    protected override void OnDestroy()
    {
        ResetHinges();
        if ( Settings != null && Remaining == 0 && door.IsValid() ) Restore();
        else if ( debris != null ) debris.Restore();
        ResumeLink();
        if ( !receiver.IsValid() ) return;
        receiver.OnPropTakeDamage -= Hit;
        if ( ownsReceiver ) receiver.Destroy();
    }

    private bool IsLockHit( Vector3 point )
    {
        if ( Settings.Radius <= 0 ) return false;
        var shape = door.GetComponent<Collider>();
        if ( !shape.IsValid() ) return false;
        var size = shape.LocalBounds.Size;
        var normal = door.WorldRotation * (size.y > size.x ? Vector3.Forward : Vector3.Left);
        return HitsMarker( "lock", point, normal ) ?? HitsMarker( "handle", point, normal ) ?? false;
    }

    // Null means the marker is absent. A miss on an explicit lock must not fall back to the handle.
    private bool? HitsMarker( string name, Vector3 point, Vector3 normal )
    {
        bool? result = null;
        foreach ( var child in GameObject.Children )
        {
            if ( child.Name.ToLowerInvariant() != name ) continue;
            result = false;
            if ( InLockRadius( point - child.WorldPosition, normal ) ) return true;
        }

        foreach ( var renderer in GetComponentsInChildren<ModelRenderer>( true ) )
        {
            if ( renderer is SkinnedModelRenderer skin && skin.TryGetBoneTransform( name, out var bone ) )
            {
                result = false;
                if ( InLockRadius( point - bone.Position, normal ) ) return true;
            }
            var model = renderer.Model;
            if ( model == null ) continue;
            var attachment = model.GetAttachment( name );
            if ( !attachment.HasValue ) continue;
            result = false;
            if ( InLockRadius( point - renderer.WorldTransform.PointToWorld( attachment.Value.Position ), normal ) ) return true;
        }
        return result;
    }

    private bool InLockRadius( Vector3 offset, Vector3 normal )
    {
        // Ignore panel thickness so the lock works from either side.
        return (offset - normal * Vector3.Dot( offset, normal )).Length <= Settings.Radius;
    }
}
