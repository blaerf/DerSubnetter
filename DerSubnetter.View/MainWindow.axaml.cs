using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;
using DerSubnetter.Controller;
using DerSubnetter.Model;
using DerSubnetter.Model.Interfaces;

namespace DerSubnetter.View;

public partial class MainWindow : Window
{
    private readonly IpV4Controller _ipV4Controller = new();

    public MainWindow()
    {
        InitializeComponent();
        BtnCalculate.Click += BtnCalculateOnClick;
        NetworksListBox.SelectionChanged += ListBoxNetworkOnClick;
    }

    private void BtnCalculateOnClick(object? sender, RoutedEventArgs e)
    {
        uint ip = 0;
        uint mask = 0;
        var binaryIp = string.Empty;
        var binaryMask = string.Empty;
        int subnets = 0;
        var validNetworkAddress = !string.IsNullOrWhiteSpace(NetworkAddress.Text) &&
                                  _ipV4Controller.IsValidIPv4Network(NetworkAddress.Text);
        var validSubnetmask = !string.IsNullOrWhiteSpace(NetworkSubnetmask.Text) &&
                              _ipV4Controller.IsValidSubnetMask(NetworkSubnetmask.Text);
        var validPrefix = !string.IsNullOrWhiteSpace(NetworkPrefix.Text) &&
                          _ipV4Controller.IsValidPrefix(NetworkPrefix.Text);
        bool validSubnets = !string.IsNullOrWhiteSpace(Subnets.Text);

        if (validNetworkAddress)
        {
            ClearErrorMessages();
            ip = _ipV4Controller.GetIpv4Bin(NetworkAddress.Text!);
            binaryIp = _ipV4Controller.BitToString(ip);
        }
        else
        {
            ErrorNetworkAddress.Text = "Please enter a valid IP address.";
            ErrorNetworkAddress.IsVisible = true;
        }
        
        if (validSubnetmask || validPrefix)
        {
            ClearErrorMessages();
            if (validSubnetmask)
                mask = _ipV4Controller.GetIpv4Bin(NetworkSubnetmask.Text!);
            else if (validPrefix) mask = _ipV4Controller.GetSubnetmaskFromPrefix(NetworkPrefix.Text!);

            binaryMask = _ipV4Controller.BitToString(mask);
        }
        else
        {
            ErrorNetworkSubnetmask.Text = "Please enter a valid Subnetmask.";
            ErrorNetworkSubnetmask.IsVisible = true;
        }

        if (validSubnets)
        {
            ClearErrorMessages();
            if (int.TryParse(Subnets.Text, out subnets))
            {
                subnets = (int)_ipV4Controller.GetNeededBits(subnets);
            } 

        }

        Details.Text = $"{ip}\n{binaryIp}\n{mask}\n{binaryMask}\n{subnets}";
        
        List<ISubnetModel> networks =_ipV4Controller.GetNetworkAdresses(ip, 24, (uint)subnets);

        NetworksListBox.ItemsSource = networks;
    }

    private void ListBoxNetworkOnClick(object? sender, RoutedEventArgs e)
    {
        
    }

    private void ClearErrorMessages()
    {
        ErrorNetworkAddress.IsVisible = false;
        ErrorNetworkSubnetmask.IsVisible = false;
        ErrorNetworkAddress.Text = string.Empty;
        ErrorNetworkSubnetmask.Text = string.Empty;
    }
}