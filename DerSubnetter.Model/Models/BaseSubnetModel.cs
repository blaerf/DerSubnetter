using DerSubnetter.Model.Interfaces;

namespace DerSubnetter.Model.Models;

/// <summary>
///     Stellt einen gemeinsamen Eigenschaftssatz für IPv4- und IPv6-Subnetzmodelle bereit, der der UI-Schicht
///     zur Verfügung gestellt wird.
/// </summary>
public abstract class BaseSubnetModel : ISubnetModel
{
    /// <summary>
    ///     Ruft den Anzeigenamen ab oder legt ihn fest, der das Subnetz in generierten Übersichten identifiziert.
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    ///     Ruft die kanonische Netzwerkadresse (z. B. 192.168.0.0) des Subnetzes ab oder legt sie fest.
    /// </summary>
    public string NetworkAddress { get; set; }

    /// <summary>
    ///     Ruft die erste nutzbare Host-Adresse des Subnetzes ab oder legt sie fest.
    /// </summary>
    public string FirstHost { get; set; }

    /// <summary>
    ///     Ruft die letzte nutzbare Host-Adresse des Subnetzes ab oder legt sie fest.
    /// </summary>
    public string LastHost { get; set; }

    /// <summary>
    ///     Ruft die Präfixlänge ab oder legt sie fest, die den Netzwerkteil der Adresse definiert.
    /// </summary>
    public int Prefix { get; set; }

    /// <summary>
    ///     Ruft die Anzahl der Hosts ab oder legt sie fest, die im Subnetz adressierbar sind.
    /// </summary>
    public int UsableHostCount { get; set; }

    /// <summary>
    ///     Gibt an, ob das Modell ein IPv6-Subnetz repräsentiert.
    /// </summary>
    public abstract bool IsIPv6 { get; }
}
