using System.Text.RegularExpressions;

namespace DerSubnetter.Controller;

public class IpV4Controller
{
    public bool IsValidIPv4Network(string input)
    {
        string pattern = @"^(25[0-5]|2[0-4]\d|1\d{2}|[1-9]?\d)\." +
                         @"(25[0-5]|2[0-4]\d|1\d{2}|[1-9]?\d)\." +
                         @"(25[0-5]|2[0-4]\d|1\d{2}|[1-9]?\d)\." +
                         @"(25[0-5]|2[0-4]\d|1\d{2}|[1-9]?\d)$";

        return Regex.IsMatch(input, pattern);
    }
    
    public bool IsValidSubnetMask(string input)
    {
        string pattern = @"^(255\.255\.255\.(255|254|252|248|240|224|192|128|0)|" +
                         @"255\.255\.(254|252|248|240|224|192|128|0)\.0|" +
                         @"255\.(252|248|240|224|192|128|0)\.0\.0|" +
                         @"(248|240|224|192|128)\.0\.0\.0)$";

        return Regex.IsMatch(input, pattern);
    }

    public bool IsValidPrefix(string input)
    {
        string pattern = @"^/(3[0-2]|[12]?\d)$";
        return Regex.IsMatch(input, pattern);
    }

    public uint GetIpv4Bin(string ipv4Address)
    {
        // Array für die einzelnen Oktette der IPv4-Adresse
        byte[] ipOctets = new byte[4];
        // IPv4-Adresse bei . trennen
        string[] ipString = ipv4Address.Split('.');
        // Die einzelnen Oktette als byte Werte speichern
        for (int i = 0; i < ipString.Length; i++)
        {
            ipOctets[i] = byte.Parse(ipString[i]);
        }

        // byte Werte per bitshift in eine 32 Bit uint schreiben.
        uint ip = (uint)ipOctets[0] << 24 | (uint)ipOctets[1] << 16 | (uint)ipOctets[2] << 8 | ipOctets[3];
        
        return ip;
    }

}