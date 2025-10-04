namespace DerSubnetter.Model.Models;

/// <summary>
///     Encapsulates IPv4 specific subnet information such as subnet mask and broadcast address.
/// </summary>
public class IpV4SubnetModel : BaseSubnetModel
{
    /// <inheritdoc />
    public override bool IsIPv6 => false;

    /// <summary>
    ///     Gets or sets the dotted decimal subnet mask calculated for the subnet.
    /// </summary>
    public string SubnetMask { get; set; }

    /// <summary>
    ///     Gets or sets the broadcast address that terminates the subnet's address range.
    /// </summary>
    public string BroadcastAddress { get; set; }

    /// <summary>
    ///     Gets or sets the traditional IPv4 network class (A, B, C, ...), if applicable.
    /// </summary>
    public string NetworkClass { get; set; }
}
