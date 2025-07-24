namespace DerSubnetter.Model.Interfaces;

public interface ISubnetModel
{
    
    string Name { get; }
    string NetworkAddress { get; }
    string FirstHost { get; }
    string LastHost { get; }
    int Prefix { get; }
    int UsableHostCount { get; }
    
    bool IsIPv6 { get; }
}