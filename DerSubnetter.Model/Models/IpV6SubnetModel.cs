namespace DerSubnetter.Model.Models;

/// <summary>
///     Represents IPv6 subnet metadata while reusing the shared <see cref="BaseSubnetModel"/> contract.
/// </summary>
public class IpV6SubnetModel : BaseSubnetModel
{
    /// <inheritdoc />
    public override bool IsIPv6 => true;
}
