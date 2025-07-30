using System;
using System.Numerics;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using DerSubnetter.Controller;
using DerSubnetter.Model.Models;

namespace DerSubnetter.View;

public partial class MainWindow : Window
{
    private readonly IpV4Controller _ipV4Controller = new();

    public MainWindow()
    {
        InitializeComponent();
        BtnCalculate.Click += BtnCalculateOnClick;
        BtnReset.Click += BtnResetOnClick;
        NetworksListBox.SelectionChanged += ListBoxNetwork_OnSelectionChanged;
        SubnettingType.Tapped += SubnettingTypeOnTapped;
        NetworkPrefix.TextChanged += DisableTextBoxOnTextInput;
        NetworkSubnetmask.TextChanged += DisableTextBoxOnTextInput;
    }

    private void BtnResetOnClick(object? sender, RoutedEventArgs e)
    {
        NetworkAddress.Text = string.Empty;
        NetworkPrefix.Text = string.Empty;
        NetworkSubnetmask.Text =  string.Empty;
        Subnets.Text = string.Empty;
        NetworksListBox.ItemsSource = null;
        DetailsTextBox.IsVisible = true;
        DetailsGrid.IsVisible = false;
        ClearErrorMessages();
        
    }

    private void DisableTextBoxOnTextInput(object? sender, TextChangedEventArgs e)
    {
        if (sender is TextBox textBox)
        {
            if (textBox.Name == "NetworkPrefix")
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    NetworkSubnetmask.IsEnabled = true;
                }
                else
                {
                    NetworkSubnetmask.IsEnabled = false;
                }
            }
            else if (textBox.Name == "NetworkSubnetmask")
            {
                if (string.IsNullOrWhiteSpace(textBox.Text))
                {
                    NetworkPrefix.IsEnabled = true;
                }
                else
                {
                    NetworkPrefix.IsEnabled = false;
                }
            }
        }
    }

    
    private void SubnettingTypeOnTapped(object? sender, TappedEventArgs e)
    {
        if (BtnSubnettingStatic.IsChecked == true && BtnSubnettingDynamic.IsChecked == false)
        {
            SubnettingOptionsStatic.IsVisible = true;
            SubnettingOptionsDynamic.IsVisible = false;
        }
        else if (BtnSubnettingStatic.IsChecked == false && BtnSubnettingDynamic.IsChecked == true)
        {
            SubnettingOptionsStatic.IsVisible = false;
            SubnettingOptionsDynamic.IsVisible = true;
        }
        //SubnettingOptionsStatic.IsVisible = !SubnettingOptionsStatic.IsVisible;
        //SubnettingOptionsDynamic.IsVisible = !SubnettingOptionsDynamic.IsVisible;
    }

    private void BtnCalculateOnClick(object? sender, RoutedEventArgs e)
    {
        uint ip = 0;
        uint mask = 0;
        var prefix = 0;
        var binaryIp = string.Empty;
        var binaryMask = string.Empty;
        var subnets = 0;
        var validNetworkAddress = !string.IsNullOrWhiteSpace(NetworkAddress.Text) &&
                                  _ipV4Controller.IsValidIPv4Network(NetworkAddress.Text);
        var validSubnetmask = !string.IsNullOrWhiteSpace(NetworkSubnetmask.Text) &&
                              _ipV4Controller.IsValidSubnetMask(NetworkSubnetmask.Text);
        var validPrefix = !string.IsNullOrWhiteSpace(NetworkPrefix.Text) &&
                          _ipV4Controller.IsValidPrefix(NetworkPrefix.Text);
        var validSubnets = !string.IsNullOrWhiteSpace(Subnets.Text);
        
        NetworksListBox.SelectedItem = null;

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
            {
                mask = _ipV4Controller.GetIpv4Bin(NetworkSubnetmask.Text!);
                prefix = BitOperations.PopCount(mask);
            }
            else if (validPrefix)
            {
                mask = _ipV4Controller.GetSubnetmaskFromPrefix(NetworkPrefix.Text!);
                prefix = Convert.ToInt16(NetworkPrefix.Text);
            }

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
            if (int.TryParse(Subnets.Text, out subnets)) subnets = (int)_ipV4Controller.GetNeededBits(subnets);
        }

        //DetailsTextBox.Text = $"{ip}\n{binaryIp}\n{mask}\n{binaryMask}\n{subnets}";

        var networks = _ipV4Controller.GetNetworkAdresses(ip, prefix, (uint)subnets);

        NetworksListBox.ItemsSource = networks;
    }

    private void ListBoxNetwork_OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (NetworksListBox.SelectedItem is IpV4SubnetModel ipv4Subnet)
        {
            DetailsTextBox.IsVisible = false;
            DetailsGrid.IsVisible = true;
            
            NetworkNameTextBox.Text = ipv4Subnet.Name;
            NetworkAddressTextBox.Text = ipv4Subnet.NetworkAddress;
            NetworkAddressTextBoxBin.Text = "(" + _ipV4Controller.BitToString(_ipV4Controller.GetIpv4Bin(ipv4Subnet.NetworkAddress)) + ")";
            FirstHostTextBox.Text = ipv4Subnet.FirstHost;
            FirstHostTextBoxBin.Text = "(" + _ipV4Controller.BitToString(_ipV4Controller.GetIpv4Bin(ipv4Subnet.FirstHost)) + ")";
            LastHostTextBox.Text = ipv4Subnet.LastHost;
            LastHostTextBoxBin.Text = "(" + _ipV4Controller.BitToString(_ipV4Controller.GetIpv4Bin(ipv4Subnet.LastHost)) + ")";
            BroadcastTextBox.Text = ipv4Subnet.BroadcastAddress;
            BroadcastTextBoxBin.Text = "(" + _ipV4Controller.BitToString(_ipV4Controller.GetIpv4Bin(ipv4Subnet.BroadcastAddress)) + ")";
            SubnetmaskTextBox.Text = ipv4Subnet.SubnetMask;
            SubnetmaskTextBoxBin.Text = "(" + _ipV4Controller.BitToString(_ipV4Controller.GetIpv4Bin(ipv4Subnet.SubnetMask)) + ")";
            PrefixTextBox.Text = ipv4Subnet.Prefix.ToString();
            UsableHostsTextBox.Text = ipv4Subnet.UsableHostCount.ToString();
        }
    }

    private void ClearErrorMessages()
    {
        ErrorNetworkAddress.IsVisible = false;
        ErrorNetworkSubnetmask.IsVisible = false;
        ErrorNetworkAddress.Text = string.Empty;
        ErrorNetworkSubnetmask.Text = string.Empty;
    }
}