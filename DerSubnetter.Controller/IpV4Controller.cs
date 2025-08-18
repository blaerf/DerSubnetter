using System.Security.Cryptography.X509Certificates;
using System.Text.RegularExpressions;
using DerSubnetter.Model.Interfaces;
using DerSubnetter.Model.Models;

namespace DerSubnetter.Controller;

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

    public string StrNetworkAddress
    {
        get { return _strNetworkAddress; }
        set
        {
            if(!IsValidIPv4Network(value))
                throw new ArgumentException("Ungültige Netzwerk-Adresse.");
            _strNetworkAddress = value;
        }
    }

    public string StrSubnetMask
    {
        get { return _strSubnetMask; }
        set
        {
            if(!IsValidSubnetMask(value))
                throw new ArgumentException("Ungültige Subnetzmaske.");
            _strSubnetMask = value;
        }
    }
    
    public string StrPrefix
    {
        get { return _strPrefix; }
        set
        {
            if(!IsValidPrefix(value))
                throw new ArgumentException("Ungültiger Präfix.");
            _strPrefix = value;
        }
    }

    public string StrNumberOfSubnets
    {
        get { return _strNumberOfSubnets; }
        set
        {
            if(!int.TryParse(value, out _numberOfSubnets)) 
                throw new ArgumentException("Ungültige Anzahl an Teilnetzen");
            _strNumberOfSubnets = value;
        }
    }

    public IpV4Controller()
    {
        
    }
    
    public IpV4Controller(string networkAdress, string subnetMask, string numberOfSubnets, string prefix)
    {
        StrNetworkAddress = networkAdress;
        StrSubnetMask = subnetMask;
        StrPrefix = prefix;
        StrNumberOfSubnets = numberOfSubnets;
    }
    

    public bool IsValidIPv4Network(string input)
    {
        var pattern = @"^(25[0-5]|2[0-4]\d|1\d{2}|[1-9]?\d)\." +
                      @"(25[0-5]|2[0-4]\d|1\d{2}|[1-9]?\d)\." +
                      @"(25[0-5]|2[0-4]\d|1\d{2}|[1-9]?\d)\." +
                      @"(25[0-5]|2[0-4]\d|1\d{2}|[1-9]?\d)$";

        return Regex.IsMatch(input, pattern);
    }

    public bool IsValidSubnetMask(string input)
    {
        var pattern = @"^(255\.255\.255\.(255|254|252|248|240|224|192|128|0)|" +
                      @"255\.255\.(254|252|248|240|224|192|128|0)\.0|" +
                      @"255\.(252|248|240|224|192|128|0)\.0\.0|" +
                      @"(248|240|224|192|128)\.0\.0\.0)$";

        return Regex.IsMatch(input, pattern);
    }

    public bool IsValidPrefix(string input)
    {
        var pattern = @"^(3[0-2]|[12]?\d)$";
        return Regex.IsMatch(input, pattern);
    }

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

    public uint GetSubnetmaskFromPrefix(string prefix)
    {
        if (!int.TryParse(prefix, out var subnetmaskBin)) return 0;

        return uint.MaxValue << (32 - subnetmaskBin);
    }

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
    
    public uint GetNeededBits(int numberOfSubnets)
    {
        int i = 0;
        while ((1U << i) < numberOfSubnets)
            i++;
        return (uint)i;
    }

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
                Name = (i+1).ToString(),
                NetworkAddress = GetIpAddress(subnetAddress),
                FirstHost = GetIpAddress(GetFirstUsableNetworkAdress(subnetAddress)),
                UsableHostCount = GetUsableHosts(shift),
                BroadcastAddress = GetIpAddress(GetBroadcastAddress(subnetAddress, shift)),
                LastHost = GetIpAddress(GetBroadcastAddress(subnetAddress, shift)-1),
                SubnetMask = GetIpAddress(GetSubnetmaskFromPrefix((prefix+neededBits).ToString())),
                Prefix = prefix+(int)neededBits
            });
            //subnetAddresses.Add(GetIpAddress(subnetAddress));
        }
        return subnetList;
    }

    private string GetIpAddress(uint ipAddress)
    {
        var ipOctets = new uint[4];

        ipOctets[0] = (ipAddress >> 24) & 0xFF;
        ipOctets[1] = (ipAddress >> 16) & 0xFF;
        ipOctets[2] = (ipAddress >> 8) & 0xFF;
        ipOctets[3] = ipAddress & 0xFF;
        
        string ipString = $"{ ipOctets[0]}.{ipOctets[1]}.{ipOctets[2]}.{ipOctets[3]}";
        return ipString;
    }

    private uint GetFirstUsableNetworkAdress(uint networkAddress)
    {
        return networkAddress +1;
    }

    public uint GetLastUsableNetworkAddress(uint networkAddress, int hostBits)
    {
        return 0;
    }

    public uint GetBroadcastAddress(uint networkAdress, int hostBits)
    {
        uint hostBitsMask = (1u << hostBits) - 1;
        return networkAdress | hostBitsMask;
    }

    private int GetUsableHosts(int hostBits)
    {
        
        return (1 << hostBits)-2;
    }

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