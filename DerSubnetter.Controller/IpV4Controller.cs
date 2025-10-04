using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
using DerSubnetter.Model.Interfaces;
using DerSubnetter.Model.Models;

namespace DerSubnetter.Controller;

/// <summary>
///     Provides high level helper methods to validate IPv4 related user input and to calculate subnet information.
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
    ///     Gets or sets the IPv4 network address provided by the user interface.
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
    ///     Gets or sets the IPv4 subnet mask provided as dotted decimal notation.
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
    ///     Gets or sets the CIDR prefix that determines the subnet mask length.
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
    ///     Gets or sets the desired number of resulting subnets for subnetting calculations.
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
    ///     Initializes a new instance of the <see cref="IpV4Controller"/> class without any preset values.
    /// </summary>
    public IpV4Controller()
    {
    }

    /// <summary>
    ///     Initializes a new instance of the <see cref="IpV4Controller"/> class with the provided user input values.
    /// </summary>
    /// <param name="networkAdress">The base network address that should be subnetted.</param>
    /// <param name="subnetMask">The original subnet mask in dotted decimal notation.</param>
    /// <param name="numberOfSubnets">The desired number of subnets that should be created.</param>
    /// <param name="prefix">The prefix that can be used instead of the subnet mask.</param>
    public IpV4Controller(string networkAddress, string subnetMask, string numberOfSubnets, string prefix)
    {
        StrNetworkAddress = networkAddress;
        StrSubnetMask = subnetMask;
        StrPrefix = prefix;
        StrNumberOfSubnets = numberOfSubnets;
    }
    

    /// <summary>
    ///     Validates whether the supplied string represents a syntactically correct IPv4 network address.
    /// </summary>
    /// <param name="input">The network address to validate.</param>
    /// <returns><c>true</c> if the address matches the IPv4 pattern; otherwise <c>false</c>.</returns>
    public bool IsValidIPv4Network(string input)
    {
        var pattern = @"^(25[0-5]|2[0-4]\d|1\d{2}|[1-9]?\d)\." +
                      @"(25[0-5]|2[0-4]\d|1\d{2}|[1-9]?\d)\." +
                      @"(25[0-5]|2[0-4]\d|1\d{2}|[1-9]?\d)\." +
                      @"(25[0-5]|2[0-4]\d|1\d{2}|[1-9]?\d)$";

        return Regex.IsMatch(input, pattern);
    }

    /// <summary>
    ///     Validates whether the supplied string is a supported IPv4 subnet mask.
    /// </summary>
    /// <param name="input">The subnet mask to validate.</param>
    /// <returns><c>true</c> if the subnet mask is valid; otherwise <c>false</c>.</returns>
    public bool IsValidSubnetMask(string input)
    {
        var pattern = @"^(255\.255\.255\.(255|254|252|248|240|224|192|128|0)|" +
                      @"255\.255\.(254|252|248|240|224|192|128|0)\.0|" +
                      @"255\.(252|248|240|224|192|128|0)\.0\.0|" +
                      @"(248|240|224|192|128)\.0\.0\.0)$";

        return Regex.IsMatch(input, pattern);
    }

    /// <summary>
    ///     Validates whether the supplied string represents a valid IPv4 prefix length (0-32).
    /// </summary>
    /// <param name="input">The prefix to validate.</param>
    /// <returns><c>true</c> if the prefix length is valid; otherwise <c>false</c>.</returns>
    public bool IsValidPrefix(string input)
    {
        var pattern = @"^(3[0-2]|[12]?\d)$";
        return Regex.IsMatch(input, pattern);
    }

    /// <summary>
    ///     Converts a dotted decimal IPv4 address to its binary 32-bit representation.
    /// </summary>
    /// <param name="ipv4Address">The IPv4 address to convert.</param>
    /// <returns>The unsigned integer representation of the IPv4 address.</returns>
    public uint GetIpv4Bin(string ipv4Address)
    {
        // Array für die einzelnen Oktette der IPv4-Adresse
        var ipOctets = new byte[4];
        // IPv4-Adresse bei . trennen
        var ipString = ipv4Address.Split('.');
        // Die einzelnen Oktette als byte Werte speichern
        for (var i = 0; i < ipString.Length; i++) ipOctets[i] = byte.Parse(ipString[i]);

        // byte Werte per bitshift in eine 32 Bit uint schreiben.
        var ip = ((uint)ipOctets[0] << 24) | ((uint)ipOctets[1] << 16) | ((uint)ipOctets[2] << 8) | ipOctets[3];

        return ip;
    }

    /// <summary>
    ///     Derives the subnet mask from the provided prefix length.
    /// </summary>
    /// <param name="prefix">The prefix length in string form.</param>
    /// <returns>The subnet mask as 32-bit unsigned integer.</returns>
    public uint GetSubnetmaskFromPrefix(string prefix)
    {
        if (!int.TryParse(prefix, out var subnetmaskBin)) return 0;

        return uint.MaxValue << (32 - subnetmaskBin);
    }

    /// <summary>
    ///     Formats a bit mask into a readable string with grouping for each octet.
    /// </summary>
    /// <param name="bits">The binary mask to format.</param>
    /// <returns>A human readable 32-bit binary string.</returns>
    public string BitToString(uint bits)
    {
        // Führende nullen, die durch die Konvertierung verloren gegangen sind, werden aufgefüllt.
        var binaryMask = Convert.ToString(bits, 2).PadLeft(32, '0');
        // Leerzeichen nach jedem byte einfügen
        binaryMask = binaryMask.Insert(8, " ");
        binaryMask = binaryMask.Insert(17, " ");
        binaryMask = binaryMask.Insert(26, " ");
        return binaryMask;
    }

    /// <summary>
    ///     Calculates the number of bits that need to be borrowed from the host portion to reach the required number of subnets.
    /// </summary>
    /// <param name="numberOfSubnets">The desired number of subnets.</param>
    /// <returns>The amount of bits that must be used for subnetting.</returns>
    public uint GetNeededBits(int numberOfSubnets)
    {
        int i = 0;
        while ((1U << i) < numberOfSubnets)
            i++;
        return (uint)i;
    }

    /// <summary>
    ///     Generates all subnet objects for the provided base network address and subnetting parameters.
    /// </summary>
    /// <param name="networkAdress">The base network address in binary form.</param>
    /// <param name="prefix">The original prefix length.</param>
    /// <param name="neededBits">The number of additional bits dedicated to subnetting.</param>
    /// <returns>A list of subnet models containing calculated addresses and metadata.</returns>
    public List<ISubnetModel> GetNetworkAdresses(uint networkAdress, int prefix, uint neededBits)
    {
        //List<string> subnetAddresses = new();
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
            //subnetAddresses.Add(GetIpAddress(subnetAddress));
        }
        return subnetList;
    }

    /// <summary>
    ///     Converts an unsigned integer IPv4 representation into its dotted decimal form.
    /// </summary>
    /// <param name="ipAddress">The IPv4 address represented as 32-bit unsigned integer.</param>
    /// <returns>The dotted decimal IPv4 address.</returns>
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
    ///     Calculates the first usable host address within the subnet by skipping the network address.
    /// </summary>
    /// <param name="networkAddress">The base network address as unsigned integer.</param>
    /// <returns>The first usable host address for the subnet.</returns>
    private uint GetFirstUsableNetworkAdress(uint networkAddress)
    {
        return networkAddress + 1;
    }

    /// <summary>
    ///     Calculates the last usable host address within the subnet by subtracting one from the broadcast address.
    /// </summary>
    /// <param name="networkAddress">The subnet's network address.</param>
    /// <param name="hostBits">The number of host bits available in the subnet.</param>
    /// <returns>The last usable host address (currently not implemented).</returns>
    public uint GetLastUsableNetworkAddress(uint networkAddress, int hostBits)
    {
        return 0;
    }

    /// <summary>
    ///     Calculates the broadcast address for a subnet based on its network address and host bits.
    /// </summary>
    /// <param name="networkAdress">The subnet's network address.</param>
    /// <param name="hostBits">The number of host bits used in the subnet.</param>
    /// <returns>The computed broadcast address as unsigned integer.</returns>
    public uint GetBroadcastAddress(uint networkAdress, int hostBits)
    {
        uint hostBitsMask = (1u << hostBits) - 1;
        return networkAdress | hostBitsMask;
    }

    /// <summary>
    ///     Calculates the number of usable host addresses by excluding the network and broadcast address.
    /// </summary>
    /// <param name="hostBits">The amount of host bits in the subnet.</param>
    /// <returns>The number of usable host addresses.</returns>
    private int GetUsableHosts(int hostBits)
    {
        return (1 << hostBits) - 2;
    }

    /// <summary>
    ///     Factory helper that creates subnet models based on the values entered in the UI input fields.
    /// </summary>
    /// <param name="networkAddress">The base network address provided by the user.</param>
    /// <param name="subnetMask">The subnet mask entered in dotted decimal notation.</param>
    /// <param name="prefix">An optional prefix that can replace the subnet mask.</param>
    /// <param name="subnets">The number of subnets that should be generated.</param>
    /// <returns>A list of IPv4 subnet models populated with calculated values.</returns>
    /// <exception cref="NotImplementedException">Thrown because the method is not implemented yet.</exception>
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

        throw new NotImplementedException();
    }
}