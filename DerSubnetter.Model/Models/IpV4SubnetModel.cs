namespace DerSubnetter.Model.Models;

public class IpV4SubnetModel : BaseSubnetModel
{
    public override bool IsIPv6 => false;

    public string SubnetMask { get; set; }
    public string BroadcastAddress { get; set; }
    public string NetworkClass { get; set; }
}