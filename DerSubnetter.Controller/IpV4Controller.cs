using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
using DerSubnetter.Model.Interfaces;
using DerSubnetter.Model.Models;

namespace DerSubnetter.Controller;

/// <summary>
///     Stellt höherwertige Hilfsmethoden bereit, um IPv4-bezogene Eingaben zu validieren und Subnetzinformationen
///     zu berechnen.
/// </summary>
public class IpV4Controller
{
    private string _strNetworkAddress;
    private string _strSubnetMask;
    private string _strPrefix;
    private string _strNumberOfSubnets;
    private uint _networkAdress = 0;
    private uint _subnetMask = 0;
    private int _prefix = 0;
    private int _numberOfSubnets = 0;
    private uint _neededBits = 0;
    private uint _usableHosts = 0;
    private uint _firstUsableHostAddress = 0;
    private uint _lastUsableHostAddress = 0;
    private uint _broadcastAddress = 0;

    /// <summary>
    ///     Ruft die in der Benutzeroberfläche eingegebene IPv4-Netzwerkadresse ab oder legt sie fest.
    /// </summary>
    public string StrNetworkAddress
    {
        get { return _strNetworkAddress; }
        set
        {
            if (!IsValidIPv4Network(value))
                throw new ArgumentException("Ungültige Netzwerk-Adresse.");
            _strNetworkAddress = value;
        }
    }

    /// <summary>
    ///     Ruft die als Punkt-Notation eingegebene IPv4-Subnetzmaske ab oder legt sie fest.
    /// </summary>
    public string StrSubnetMask
    {
        get { return _strSubnetMask; }
        set
        {
            if (!IsValidSubnetMask(value))
                throw new ArgumentException("Ungültige Subnetzmaske.");
            _strSubnetMask = value;
        }
    }

    /// <summary>
    ///     Ruft den CIDR-Präfix ab oder legt ihn fest, der die Länge der Subnetzmaske bestimmt.
    /// </summary>
    public string StrPrefix
    {
        get { return _strPrefix; }
        set
        {
            if (!IsValidPrefix(value))
                throw new ArgumentException("Ungültiger Präfix.");
            _strPrefix = value;
        }
    }

    /// <summary>
    ///     Ruft die gewünschte Anzahl zu erzeugender Subnetze für die Berechnung ab oder legt sie fest.
    /// </summary>
    public string StrNumberOfSubnets
    {
        get { return _strNumberOfSubnets; }
        set
        {
            if (!int.TryParse(value, out _numberOfSubnets))
                throw new ArgumentException("Ungültige Anzahl an Teilnetzen");
            _strNumberOfSubnets = value;
        }
    }

    /// <summary>
    ///     Initialisiert eine neue Instanz der <see cref="IpV4Controller"/>-Klasse ohne vorgegebene Werte.
    /// </summary>
    public IpV4Controller()
    {
    }

    /// <summary>
    ///     Initialisiert eine neue Instanz der <see cref="IpV4Controller"/>-Klasse mit den übergebenen Benutzerwerten.
    /// </summary>
    /// <param name="networkAddress">Die Basis-Netzwerkadresse, die subnettet werden soll.</param>
    /// <param name="subnetMask">Die ursprüngliche Subnetzmaske in Punktnotation.</param>
    /// <param name="numberOfSubnets">Die gewünschte Anzahl zu erzeugender Subnetze.</param>
    /// <param name="prefix">Optionales Präfix, der anstelle der Subnetzmaske verwendet werden kann.</param>
    public IpV4Controller(string networkAddress, string subnetMask, string numberOfSubnets, string prefix)
    {
        StrNetworkAddress = networkAddress;
        StrSubnetMask = subnetMask;
        StrPrefix = prefix;
        StrNumberOfSubnets = numberOfSubnets;
    }
    

    /// <summary>
    ///     Prüft, ob die übergebene Zeichenfolge eine syntaktisch korrekte IPv4-Netzwerkadresse darstellt.
    /// </summary>
    /// <param name="input">Die zu prüfende Netzwerkadresse.</param>
    /// <returns><c>true</c>, wenn das Format einer IPv4-Adresse entspricht, andernfalls <c>false</c>.</returns>
    public bool IsValidIPv4Network(string input)
    {
        var pattern = @"^(25[0-5]|2[0-4]\d|1\d{2}|[1-9]?\d)\." +
                      @"(25[0-5]|2[0-4]\d|1\d{2}|[1-9]?\d)\." +
                      @"(25[0-5]|2[0-4]\d|1\d{2}|[1-9]?\d)\." +
                      @"(25[0-5]|2[0-4]\d|1\d{2}|[1-9]?\d)$";

        return Regex.IsMatch(input, pattern);
    }

    /// <summary>
    ///     Validiert, ob die übergebene Zeichenfolge eine unterstützte IPv4-Subnetzmaske beschreibt.
    /// </summary>
    /// <param name="input">Die zu prüfende Subnetzmaske.</param>
    /// <returns><c>true</c>, wenn die Subnetzmaske gültig ist, andernfalls <c>false</c>.</returns>
    public bool IsValidSubnetMask(string input)
    {
        var pattern = @"^(255\.255\.255\.(255|254|252|248|240|224|192|128|0)|" +
                      @"255\.255\.(254|252|248|240|224|192|128|0)\.0|" +
                      @"255\.(252|248|240|224|192|128|0)\.0\.0|" +
                      @"(248|240|224|192|128)\.0\.0\.0)$";

        return Regex.IsMatch(input, pattern);
    }

    /// <summary>
    ///     Prüft, ob die übergebene Zeichenfolge einen gültigen IPv4-Präfix (0-32) repräsentiert.
    /// </summary>
    /// <param name="input">Der zu prüfende Präfix.</param>
    /// <returns><c>true</c>, wenn die Präfixlänge gültig ist, andernfalls <c>false</c>.</returns>
    public bool IsValidPrefix(string input)
    {
        var pattern = @"^(3[0-2]|[12]?\d)$";
        return Regex.IsMatch(input, pattern);
    }

    /// <summary>
    ///     Wandelt eine IPv4-Adresse in Punktnotation in ihre binäre 32-Bit-Repräsentation um.
    /// </summary>
    /// <param name="ipv4Address">Die zu konvertierende IPv4-Adresse.</param>
    /// <returns>Die als <see cref="uint"/> dargestellte IPv4-Adresse.</returns>
    public uint GetIpv4Bin(string ipv4Address)
    {
        // Array für die einzelnen Oktette der IPv4-Adresse vorbereiten.
        var ipOctets = new byte[4];
        // IPv4-Adresse an den Punkten trennen, um die vier Oktette zu erhalten.
        var ipString = ipv4Address.Split('.');
        // Die einzelnen Oktette als Byte-Werte speichern.
        for (var i = 0; i < ipString.Length; i++) ipOctets[i] = byte.Parse(ipString[i]);

        // Byte-Werte per Bitverschiebung zu einer 32-Bit-Unsigned-Integer zusammenfügen.
        var ip = ((uint)ipOctets[0] << 24) | ((uint)ipOctets[1] << 16) | ((uint)ipOctets[2] << 8) | ipOctets[3];

        return ip;
    }

    /// <summary>
    ///     Leitet die Subnetzmaske aus der angegebenen Präfixlänge ab.
    /// </summary>
    /// <param name="prefix">Die Präfixlänge als Zeichenfolge.</param>
    /// <returns>Die Subnetzmaske als 32-Bit-Unsigned-Integer.</returns>
    public uint GetSubnetmaskFromPrefix(string prefix)
    {
        if (!int.TryParse(prefix, out var subnetmaskBin)) return 0;

        return uint.MaxValue << (32 - subnetmaskBin);
    }

    /// <summary>
    ///     Formatiert eine Bitmaske zu einer lesbaren Darstellung mit Abständen zwischen den Oktetten.
    /// </summary>
    /// <param name="bits">Die zu formatierende binäre Maske.</param>
    /// <returns>Eine menschenlesbare 32-Bit-Binärzeichenfolge.</returns>
    public string BitToString(uint bits)
    {
        // Führende Nullen auffüllen, die durch die Konvertierung verloren gegangen sind.
        var binaryMask = Convert.ToString(bits, 2).PadLeft(32, '0');
        // Nach jedem Oktett ein Leerzeichen einfügen, um die Lesbarkeit zu erhöhen.
        binaryMask = binaryMask.Insert(8, " ");
        binaryMask = binaryMask.Insert(17, " ");
        binaryMask = binaryMask.Insert(26, " ");
        return binaryMask;
    }

    /// <summary>
    ///     Berechnet die Anzahl der Host-Bits, die in Subnetz-Bits umgewandelt werden müssen, um die gewünschte
    ///     Subnetzanzahl zu erreichen.
    /// </summary>
    /// <param name="numberOfSubnets">Die gewünschte Anzahl an Subnetzen.</param>
    /// <returns>Die Anzahl der für das Subnetting benötigten Bits.</returns>
    public uint GetNeededBits(int numberOfSubnets)
    {
        int i = 0;
        while ((1U << i) < numberOfSubnets)
            i++;
        return (uint)i;
    }

    /// <summary>
    ///     Erstellt alle Subnetz-Objekte für die angegebene Basis-Netzwerkadresse und die Subnetting-Parameter.
    /// </summary>
    /// <param name="networkAdress">Die Basis-Netzwerkadresse in binärer Form.</param>
    /// <param name="prefix">Die ursprüngliche Präfixlänge.</param>
    /// <param name="neededBits">Die zusätzlich für das Subnetting verwendeten Bits.</param>
    /// <returns>Eine Liste mit Subnetzmodellen, die berechnete Adressen und Metadaten enthalten.</returns>
    public List<ISubnetModel> GetNetworkAdresses(uint networkAdress, int prefix, uint neededBits)
    {
        // Liste für die Subnetze vorbereiten.
        List<ISubnetModel> subnetList = new();

        int subnetCount = 1 << (int)neededBits;

        for (int i = 0; i < subnetCount; i++)
        {
            int shift = 32 - (prefix + (int)neededBits);
            uint subnetIndex = (uint)i << shift;

            uint subnetAddress = networkAdress | subnetIndex;
            subnetList.Add(new IpV4SubnetModel
            {
                Name = (i + 1).ToString(),
                NetworkAddress = GetIpAddress(subnetAddress),
                FirstHost = GetIpAddress(GetFirstUsableNetworkAdress(subnetAddress)),
                UsableHostCount = GetUsableHosts(shift),
                BroadcastAddress = GetIpAddress(GetBroadcastAddress(subnetAddress, shift)),
                LastHost = GetIpAddress(GetBroadcastAddress(subnetAddress, shift) - 1),
                SubnetMask = GetIpAddress(GetSubnetmaskFromPrefix((prefix + neededBits).ToString())),
                Prefix = prefix + (int)neededBits
            });
            // Die Ermittlung der Netzwerkadresse erfolgt ausschließlich über das Subnetzmodell.
        }
        return subnetList;
    }

    /// <summary>
    ///     Wandelt eine als <see cref="uint"/> dargestellte IPv4-Adresse in die übliche Punktnotation um.
    /// </summary>
    /// <param name="ipAddress">Die IPv4-Adresse als 32-Bit-Unsigned-Integer.</param>
    /// <returns>Die IPv4-Adresse in Punktnotation.</returns>
    private string GetIpAddress(uint ipAddress)
    {
        var ipOctets = new uint[4];

        ipOctets[0] = (ipAddress >> 24) & 0xFF;
        ipOctets[1] = (ipAddress >> 16) & 0xFF;
        ipOctets[2] = (ipAddress >> 8) & 0xFF;
        ipOctets[3] = ipAddress & 0xFF;

        string ipString = $"{ipOctets[0]}.{ipOctets[1]}.{ipOctets[2]}.{ipOctets[3]}";
        return ipString;
    }

    /// <summary>
    ///     Berechnet die erste nutzbare Host-Adresse eines Subnetzes, indem die Netzwerkadresse übersprungen wird.
    /// </summary>
    /// <param name="networkAddress">Die Basis-Netzwerkadresse als Unsigned-Integer.</param>
    /// <returns>Die erste nutzbare Host-Adresse des Subnetzes.</returns>
    private uint GetFirstUsableNetworkAdress(uint networkAddress)
    {
        return networkAddress + 1;
    }

    /// <summary>
    ///     Berechnet die letzte nutzbare Host-Adresse eines Subnetzes, indem die Broadcast-Adresse reduziert wird.
    /// </summary>
    /// <param name="networkAddress">Die Netzwerkadresse des Subnetzes.</param>
    /// <param name="hostBits">Die Anzahl der im Subnetz verfügbaren Host-Bits.</param>
    /// <returns>Die letzte nutzbare Host-Adresse (derzeit noch nicht implementiert).</returns>
    public uint GetLastUsableNetworkAddress(uint networkAddress, int hostBits)
    {
        return 0;
    }

    /// <summary>
    ///     Ermittelt die Broadcast-Adresse eines Subnetzes anhand seiner Netzwerkadresse und der Host-Bits.
    /// </summary>
    /// <param name="networkAdress">Die Netzwerkadresse des Subnetzes.</param>
    /// <param name="hostBits">Die im Subnetz verwendete Anzahl an Host-Bits.</param>
    /// <returns>Die berechnete Broadcast-Adresse als Unsigned-Integer.</returns>
    public uint GetBroadcastAddress(uint networkAdress, int hostBits)
    {
        uint hostBitsMask = (1u << hostBits) - 1;
        return networkAdress | hostBitsMask;
    }

    /// <summary>
    ///     Ermittelt die Anzahl der nutzbaren Host-Adressen, indem Netzwerk- und Broadcast-Adresse ausgeschlossen
    ///     werden.
    /// </summary>
    /// <param name="hostBits">Die Anzahl der Host-Bits innerhalb des Subnetzes.</param>
    /// <returns>Die Anzahl der nutzbaren Host-Adressen.</returns>
    private int GetUsableHosts(int hostBits)
    {
        return (1 << hostBits) - 2;
    }

    /// <summary>
    ///     Statische Fabrikmethode, die auf Basis der UI-Eingaben entsprechende Subnetzmodelle erzeugt.
    /// </summary>
    /// <param name="networkAddress">Die vom Benutzer angegebene Basis-Netzwerkadresse.</param>
    /// <param name="subnetMask">Die Subnetzmaske in Punktnotation.</param>
    /// <param name="prefix">Ein optionaler Präfix, der anstelle der Subnetzmaske verwendet wird.</param>
    /// <param name="subnets">Die Anzahl der gewünschten Subnetze.</param>
    /// <returns>Eine Liste von IPv4-Subnetzmodellen mit berechneten Werten.</returns>
    /// <exception cref="NotImplementedException">Ausnahme, da die Methode noch nicht implementiert ist.</exception>
    public static List<IpV4SubnetModel> CreateFromInputFields(string networkAddress, string subnetMask, string prefix,
        string subnets)
    {
        if (!string.IsNullOrWhiteSpace(networkAddress) && !string.IsNullOrWhiteSpace(subnets))
        {
            if (!string.IsNullOrWhiteSpace(subnetMask))
            {
                var controller = new IpV4Controller(networkAddress, subnetMask, subnets, "");
            }
            else if (!string.IsNullOrWhiteSpace(prefix))
            {
                var controller = new IpV4Controller(networkAddress, "", subnets, prefix);
            }
        }
        
        // Must be implemented!!
        throw new NotImplementedException();
    }
}