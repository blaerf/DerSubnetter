using DerSubnetter.Model.Interfaces;

namespace DerSubnetter.Model.Models;

/// <summary>
///     Provides a common set of properties for IPv4 and IPv6 subnet representations that are exposed to the UI layer.
/// </summary>
public abstract class BaseSubnetModel : ISubnetModel
{
    /// <summary>
    ///     Gets or sets the display name used to identify the subnet within generated overviews.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    ///     Gets or sets the canonical network address (e.g. 192.168.0.0) of the subnet.
    /// </summary>
    public string NetworkAddress { get; set; }

    /// <summary>
    ///     Gets or sets the first usable host address that belongs to the subnet.
    /// </summary>
    public string FirstHost { get; set; }

    /// <summary>
    ///     Gets or sets the last usable host address that belongs to the subnet.
    /// </summary>
    public string LastHost { get; set; }

    /// <summary>
    ///     Gets or sets the prefix length that defines the network portion of the address.
    /// </summary>
    public int Prefix { get; set; }

    /// <summary>
    ///     Gets or sets the number of hosts that can effectively be addressed within the subnet.
    /// </summary>
    public int UsableHostCount { get; set; }

    /// <summary>
    ///     Gets a value indicating whether the model represents an IPv6 subnet.
    /// </summary>
    public abstract bool IsIPv6 { get; }
}
