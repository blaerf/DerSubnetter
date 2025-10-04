namespace DerSubnetter.Model.Models;

/// <summary>
///     Repräsentiert IPv6-Subnetzmetadaten unter Verwendung des gemeinsamen <see cref="BaseSubnetModel"/>-
///     Vertrages.
/// </summary>
public class IpV6SubnetModel : BaseSubnetModel
{
    /// <inheritdoc />
    public override bool IsIPv6 => true;
}
