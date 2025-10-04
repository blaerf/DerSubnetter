namespace DerSubnetter.Model.Interfaces;

/// <summary>
///     Definiert die gemeinsamen Eigenschaften, die alle Subnetzmodelle bereitstellen müssen.
/// </summary>
public interface ISubnetModel
{
    /// <summary>
    ///     Ruft den eindeutigen Namen des Subnetzes ab.
    /// </summary>
    string Name { get; }

    /// <summary>
    ///     Ruft die Netzwerkadresse des Subnetzes ab.
    /// </summary>
    string NetworkAddress { get; }

    /// <summary>
    ///     Ruft die erste nutzbare Host-Adresse innerhalb des Subnetzes ab.
    /// </summary>
    string FirstHost { get; }

    /// <summary>
    ///     Ruft die letzte nutzbare Host-Adresse innerhalb des Subnetzes ab.
    /// </summary>
    string LastHost { get; }

    /// <summary>
    ///     Ruft den Präfixwert ab, der die Netzwerklänge beschreibt.
    /// </summary>
    int Prefix { get; }

    /// <summary>
    ///     Ruft die Anzahl der nutzbaren Hosts innerhalb des Subnetzes ab.
    /// </summary>
    int UsableHostCount { get; }

    /// <summary>
    ///     Gibt an, ob es sich bei dem Subnetz um ein IPv6-Subnetz handelt.
    /// </summary>
    bool IsIPv6 { get; }
}