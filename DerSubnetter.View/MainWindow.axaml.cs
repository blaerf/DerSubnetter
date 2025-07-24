using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using DerSubnetter.Controller;

namespace DerSubnetter.View;

public partial class MainWindow : Window
{
    private readonly IpV4Controller _ipV4Controller = new();
    public MainWindow()
    {
        InitializeComponent();
        BtnCalculate.Click += BtnCalculateOnClick;
    }

    private void BtnCalculateOnClick(object? sender, RoutedEventArgs e)
    {
        uint ip = 0;
        uint mask = 0;
        string binaryIp = string.Empty;
        string binaryMask = string.Empty;
        bool validNetworkAddress = !string.IsNullOrWhiteSpace(NetworkAddress.Text) &&
                                   _ipV4Controller.IsValidIPv4Network(NetworkAddress.Text);
        bool validSubnetmask = !string.IsNullOrWhiteSpace(NetworkSubnetmask.Text) &&
                               _ipV4Controller.IsValidSubnetMask(NetworkSubnetmask.Text);
        bool validPrefix = !string.IsNullOrWhiteSpace(NetworkPrefix.Text) &&
                           _ipV4Controller.IsValidPrefix(NetworkPrefix.Text);
        
        if (validNetworkAddress)
        {
            ClearErrorMessages();
            // Binäre Adresse speichern und führende nullen einfügen die bei Konvertierung verloren gehen.
            ip = _ipV4Controller.GetIpv4Bin(NetworkAddress.Text!);
            binaryIp = Convert.ToString(ip, 2).PadLeft(32, '0');
            // Leerzeichen nach jedem byte einfügen
            binaryIp = binaryIp.Insert(8, " ");
            binaryIp = binaryIp.Insert(17, " ");
            binaryIp = binaryIp.Insert(26, " ");
        }
        else
        {
            ErrorNetworkAddress.Text = "Please enter a valid IP address.";
            ErrorNetworkAddress.IsVisible = true;
        }


        if (validSubnetmask || validPrefix)
        {
            ClearErrorMessages();
            // Binäre Adresse speichern und führende nullen einfügen die bei Konvertierung verloren gehen.
            mask = _ipV4Controller.GetIpv4Bin(NetworkSubnetmask.Text!);
            binaryMask = Convert.ToString(mask, 2).PadLeft(32, '0');
            // Leerzeichen nach jedem byte einfügen
            binaryMask = binaryMask.Insert(8, " ");
            binaryMask = binaryMask.Insert(17, " ");
            binaryMask = binaryMask.Insert(26, " ");
        }
        else
        {
            ErrorNetworkSubnetmask.Text = "Please enter a valid Subnetmask.";
            ErrorNetworkSubnetmask.IsVisible = true;
        }
        
        Details.Text = $"{ip}\n{binaryIp}\n{mask}\n{binaryMask}";
        
        
        
        
        
        
    }

    private void ClearErrorMessages()
    {
        ErrorNetworkAddress.IsVisible = false;
        ErrorNetworkSubnetmask.IsVisible = false;
        ErrorNetworkAddress.Text = string.Empty;
        ErrorNetworkSubnetmask.Text = string.Empty;
    }
}