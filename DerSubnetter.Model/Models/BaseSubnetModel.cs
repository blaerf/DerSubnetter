using DerSubnetter.Model.Interfaces;

namespace DerSubnetter.Model.Models;

public abstract class BaseSubnetModel:ISubnetModel
{
    public string Name { get; set; }
    public string NetworkAddress { get; set; }
    public string FirstHost { get; set; }
    public string LastHost { get; set; }
    public int Prefix { get; set; }
    public int UsableHostCount { get; set; }

    public abstract bool IsIPv6 { get; }
    
}