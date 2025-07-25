using System.Text.RegularExpressions;

namespace DerSubnetter.Controller;

public class IpV4Controller
{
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

    public uint GetSubnetmaskFromPrefix(string subnetmask)
    {
        if (!int.TryParse(subnetmask, out var subnetmaskBin)) return 0;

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

    public int GetNeededBits(int numberOfSubnets)
    {
        int neededBits = 0;
        for (int i = 0; i < numberOfSubnets; i++)
        {
            if (Math.Pow(2,i) >= numberOfSubnets)
            {
                neededBits = i;
                break;
            }
        }
        return neededBits;
    }

    public uint TestMethod(int numberOfSubnets)
    {
        uint result = 0;
        for (int i = 0; (1 << i) <= numberOfSubnets; i++)
        {
            result = (uint)i;
        }
        return result;
    }
}