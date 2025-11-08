# DerSubnetter

Der **Subnetter** ist ein in C# entwickeltes Desktop-Tool zur Berechnung, Analyse und Visualisierung von IPv4‑Subnetzen.  
Das Projekt wurde mit Fokus auf **klare Softwarearchitektur**, **saubere Trennung von Anwendungslogik** und **präzise Netzwerkanalyse** umgesetzt.

Die Anwendung ermöglicht das Berechnen von Netzadressen, Hostbereichen, Broadcast-Adressen und Präfixen auf Basis einer eingegebenen IP-Adresse und Subnetzmaske.

---

## Projektziele

- Intuitives Werkzeug zur Subnetzberechnung und Netzstrukturplanung  
- Umsetzung eines durchgängigen **Model‑View‑Controller‑Persistence‑Schemas (MVCP)**  
- Verständliche Darstellung komplexer Netzoperationen für Ausbildung und Praxis  
- Erweiterbarkeit um IPv6‑Funktionen, Export und Visualisierung  

---

## Architekturüberblick

Das Projekt ist nach dem Prinzip **Model‑View‑Controller‑Persistence (MVCP)** aufgebaut.  
Die Logik ist vollständig vom Benutzerinterface getrennt, wodurch Testbarkeit und Erweiterbarkeit gewährleistet sind.

```
DerSubnetter/
│
├── DerSubnetter.Model/          → Daten- und Fachlogik (IP, Netz, Subnetz)
│   ├── IPAddressModel.cs
│   ├── SubnetModel.cs
│   └── NetworkCalculator.cs
│
├── DerSubnetter.Controller/     → Steuerungsschicht, verbindet Model und View
│   ├── MainController.cs
│   ├── SubnetController.cs
│   └── ValidationController.cs
│
├── DerSubnetter.View/           → Benutzeroberfläche (Avalonia / WPF)
│   ├── MainWindow.axaml
│   ├── MainWindow.axaml.cs
│   └── Controls/
│
├── DerSubnetter.Persistence/    → Datenspeicherung, z. B. JSON‑ oder SQLite‑Profile
│   ├── FileStorage.cs
│   └── SettingsRepository.cs
│
└── DerSubnetter.sln             → Projektsolution
```

---

## Softwarelogik

### Modellschicht (Model)

Enthält die komplette Netzwerkanalyse:

```csharp
public class SubnetModel
{
    public string IPAddress { get; set; }
    public int Prefix { get; set; }

    public string NetworkAddress => CalculateNetworkAddress();
    public string BroadcastAddress => CalculateBroadcastAddress();
    public int HostCount => (int)Math.Pow(2, 32 - Prefix) - 2;

    private string CalculateNetworkAddress() { /* Bitweise AND-Operation */ }
    private string CalculateBroadcastAddress() { /* Bitweise OR-Operation */ }
}
```

Die Berechnung erfolgt ausschließlich über bitweise Operationen auf Integer‑Repräsentationen der IP‑Adresse.  
Dadurch ist die Berechnungslogik framework‑unabhängig und performant.

---

### Controllerschicht

Die Controller sind das Bindeglied zwischen Benutzeroberfläche und Datenmodell.

```csharp
public class SubnetController
{
    private readonly SubnetModel _model;

    public SubnetController(SubnetModel model)
    {
        _model = model;
    }

    public void CalculateSubnet(string input)
    {
        _model.IPAddress = input.Split('/')[0];
        _model.Prefix = int.Parse(input.Split('/')[1]);
    }

    public string GetSummary()
    {
        return $"Netz: {_model.NetworkAddress}\nBroadcast: {_model.BroadcastAddress}\nHosts: {_model.HostCount}";
    }
}
```

---

### Viewschicht

Die grafische Oberfläche (Avalonia / WinUI‑ähnlich) erlaubt die Eingabe von IP‑Adressen und Präfixen.  
Berechnete Werte werden direkt in Textfeldern und Tabellen angezeigt.

Typischer Aufbau (`MainWindow.axaml`):

```xml
<TextBox x:Name="InputBox" Watermark="z. B. 192.168.1.0/24"/>
<Button Content="Berechnen" Click="OnCalculateClick"/>
<TextBlock x:Name="OutputBlock"/>
```

Code‑Behind (`MainWindow.axaml.cs`):

```csharp
private readonly SubnetController _controller = new(new SubnetModel());

private void OnCalculateClick(object sender, RoutedEventArgs e)
{
    _controller.CalculateSubnet(InputBox.Text);
    OutputBlock.Text = _controller.GetSummary();
}
```

---

### Persistenzschicht

Hier werden Benutzereinstellungen oder Berechnungshistorien gespeichert.  
Standardmäßig werden einfache JSON‑Dateien verwendet:

```csharp
File.WriteAllText("settings.json", JsonSerializer.Serialize(settings));
```

Optional kann das System auf SQLite umgestellt werden, um mehrere Profile oder Sitzungen zu verwalten.

---

## Technische Anforderungen

- .NET SDK 8.0 oder neuer  
- IDE: Visual Studio, Rider oder VS Code  
- AvaloniaUI Framework (für Cross‑Platform GUI)  
- Keine externen Netzwerkbibliotheken erforderlich  

---

## Build und Ausführung

```bash
dotnet build
dotnet run --project DerSubnetter.View
```

Alternativ kann das Projekt direkt in der IDE gestartet werden.  
Die Startkonfiguration befindet sich in der Solution-Datei.

---

## Erweiterungsmöglichkeiten

- Unterstützung für IPv6‑Adressen  
- CIDR‑Aggregation (Supernetting)  
- VLSM‑Berechnungen auf Hostbasis  
- Export als CSV, Markdown oder HTML  
- Visuelle Netzdiagramme mit Hierarchieanzeige  

---

## Qualitätsmerkmale

- Klare Trennung von Daten, Steuerung und Darstellung  
- Einfache Erweiterbarkeit durch modulare Klassenstruktur  
- Keine Abhängigkeit von UI‑Frameworks in der Logik  
- Saubere Namenskonventionen und Kommentierung  
- Logik vollständig testbar durch Unit‑Tests  

---

## Beispielausgabe

```
Eingabe: 192.168.10.0/26

Netzadresse:   192.168.10.0
Broadcast:     192.168.10.63
Erster Host:   192.168.10.1
Letzter Host:  192.168.10.62
Anzahl Hosts:  62
```

---

## Bedeutung des Projekts

Dieses Projekt demonstriert:

- Verständnis von **IP‑Adressierung, Subnetting und Binärarithmetik**  
- Anwendung von **Softwarearchitektur‑Prinzipien (Trennung der Schichten)**  
- Umsetzung einer **grafischen Desktop‑Anwendung** in C#  
- Nutzung moderner .NET‑Technologien für praktische Netzwerk‑Tools  

Der Subnetter eignet sich als **didaktisches Beispiel** für logikgetriebene Anwendungen und als **Portfolio‑Projekt** für Bewerbungen im Bereich Software‑ und Netzwerkentwicklung.

---

## Lizenz

MIT License – freie Nutzung und Modifikation unter Angabe des Urhebers.
