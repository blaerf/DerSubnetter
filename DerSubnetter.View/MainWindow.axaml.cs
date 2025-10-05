using System;
using System.Numerics;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using DerSubnetter.Controller;
using DerSubnetter.Model.Models;

namespace DerSubnetter.View;

/// <summary>
///     Hauptfenster der Anwendung, das die Interaktion zwischen Benutzeroberfläche und IPv4-Controller koordiniert.
/// </summary>
public partial class MainWindow : Window
{
    /// <summary>
    ///     Zuständiger Controller für die Verarbeitung und Validierung von IPv4-spezifischen Eingaben.
    /// </summary>
    private readonly IpV4Controller _ipV4Controller = new();

    /// <summary>
    ///     Initialisiert das Hauptfenster und verbindet alle relevanten Ereignisse mit ihren Handlern.
    /// </summary>
    public MainWindow()
    {
        InitializeComponent();

        // Ereignisbindungen für Benutzeraktionen konfigurieren, um direkte Reaktionen auf Eingaben zu ermöglichen.
        BtnCalculate.Click += BtnCalculateOnClick;
        BtnReset.Click += BtnResetOnClick;
        NetworksListBox.SelectionChanged += ListBoxNetwork_OnSelectionChanged;
        SubnettingType.Tapped += SubnettingTypeOnTapped;
        NetworkPrefix.TextChanged += DisableTextBoxOnTextInput;
        NetworkSubnetmask.TextChanged += DisableTextBoxOnTextInput;
    }

    /// <summary>
    ///     Setzt alle Eingabefelder sowie Anzeigeelemente zurück und entfernt Fehlermeldungen.
    /// </summary>
    private void BtnResetOnClick(object? sender, RoutedEventArgs e)
    {
        NetworkAddress.Text = string.Empty;
        NetworkPrefix.Text = string.Empty;
        NetworkSubnetmask.Text =  string.Empty;
        Subnets.Text = string.Empty;
        NetworksListBox.ItemsSource = null;
        DetailsTextBox.IsVisible = true;
        DetailsGrid.IsVisible = false;

        // Vorherige Validierungsfehler entfernen, damit die Eingaben neu bewertet werden können.
        ClearErrorMessages();

    }

    /// <summary>
    ///     Sperrt jeweils das alternative Eingabefeld, sobald ein gültiger Text eingegeben wurde, damit die
    ///     Netzmaske entweder als Präfix oder als dezimale Maske angegeben wird.
    /// </summary>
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


    /// <summary>
    ///     Blendet die passenden Optionen abhängig vom gewählten Subnetting-Modus ein.
    /// </summary>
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

    /// <summary>
    ///     Prüft die Benutzerangaben, berechnet die gewünschten Subnetze und zeigt diese in der Liste an.
    /// </summary>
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

        // Auf Basis der validierten Werte alle resultierenden Netzwerke bestimmen und anzeigen.
        var networks = _ipV4Controller.GetNetworkAdresses(ip, prefix, (uint)subnets);

        NetworksListBox.ItemsSource = networks;
    }

    /// <summary>
    ///     Zeigt die Details des ausgewählten Subnetzes inklusive Binärdarstellungen an.
    /// </summary>
    private void ListBoxNetwork_OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (NetworksListBox.SelectedItem is IpV4SubnetModel ipv4Subnet)
        {
            DetailsTextBox.IsVisible = false;
            DetailsGrid.IsVisible = true;

            // Ausgewählte Netzwerkinformationen in die Detailansicht übertragen.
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

    /// <summary>
    ///     Versteckt aktive Fehlermeldungen und bereitet die Oberfläche auf erneute Eingaben vor.
    /// </summary>
    private void ClearErrorMessages()
    {
        ErrorNetworkAddress.IsVisible = false;
        ErrorNetworkSubnetmask.IsVisible = false;
        ErrorNetworkAddress.Text = string.Empty;
        ErrorNetworkSubnetmask.Text = string.Empty;
    }
}