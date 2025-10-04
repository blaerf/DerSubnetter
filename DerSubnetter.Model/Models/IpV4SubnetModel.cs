namespace DerSubnetter.Model.Models;

/// <summary>
///     Kapselt IPv4-spezifische Subnetzinformationen wie Subnetzmaske und Broadcast-Adresse.
/// </summary>
public class IpV4SubnetModel : BaseSubnetModel
{
    /// <inheritdoc />
    public override bool IsIPv6 => false;

    /// <summary>
    ///     Ruft die berechnete Subnetzmaske in Punktnotation ab oder legt sie fest.
    /// </summary>
    public string SubnetMask { get; set; }

    /// <summary>
    ///     Ruft die Broadcast-Adresse ab oder legt sie fest, welche den Adressbereich des Subnetzes begrenzt.
    /// </summary>
    public string BroadcastAddress { get; set; }

    /// <summary>
    ///     Ruft die klassische IPv4-Netzklasse (A, B, C, …) ab oder legt sie fest, sofern anwendbar.
    /// </summary>
    public string NetworkClass { get; set; }
}
