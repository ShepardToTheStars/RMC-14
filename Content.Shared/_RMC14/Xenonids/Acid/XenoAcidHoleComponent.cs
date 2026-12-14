using Robust.Shared.GameStates;
using Robust.Shared.Maths;

namespace Content.Shared._RMC14.Xenonids.Acid;

[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
[Access(typeof(XenoAcidHoleSystem))]
public sealed partial class XenoAcidHoleComponent : Component
{
    /// <summary>
    /// The doafter time it takes for a small xeno to crawl through the acid hole.
    /// </summary>
    [DataField]
    public TimeSpan CrawlDelay = TimeSpan.FromSeconds(1.5);

    /// <summary>
    /// The doafter time it takes for a larger xeno to break open a wall with an acid hole.
    /// </summary>
    [DataField]
    public TimeSpan BreakDelay = TimeSpan.FromSeconds(10);

    /// <summary>
    /// The doafter time it takes for an entity with a nailgun to repair the hole.
    /// </summary>
    [DataField]
    public TimeSpan RepairDelay = TimeSpan.FromSeconds(2);

    /// <summary>
    /// The amount of metal to consume after after a hole is repaired.
    /// </summary>
    [DataField]
    public int RepairMaterialCost = 3;

    /// <summary>
    /// The amount of nails to consume after a hole is repaired.
    /// </summary>
    [DataField]
    public int RepairNailCost = 4;

    /// <summary>
    /// The wall entity that this hole is attached to.
    /// </summary>
    [AutoNetworkedField]
    public EntityUid? Wall;

    /// <summary>
    /// The direction which the xeno can crawl through the hole.
    /// </summary>
    [AutoNetworkedField]
    public Direction EntranceDirection = Direction.South;
}
