# QR Code Generator with Logo

> ✨ Create polished QR codes with a built-in or custom logo, adjustable fading shadows, and high-resolution PNG export.

A lightweight Windows desktop application for generating QR codes that stand out. Embed a predefined cryptocurrency logo or your own image, tune the logo shadow shape, colour, and opacity, then export a crisp high-quality image.

![QR Code Generator with Logo](https://raw.githubusercontent.com/ArdeshirV/QrCodeGeneratorWithLogo/main/QrCodeGeneratorWithLogo/img/OuP.jpg)

## 🚀 Features

- **Predefined logos** — choose from a large collection of built-in currency and crypto logos.
- **Custom logo support** — use your own `.jpg`, `.jpeg`, `.png`, `.bmp`, or `.jfif` image.
- **Fading shadow control** — pick a circle or square shadow, choose its colour, and adjust the blend percentage.
- **High-quality output** — save a large, crisp PNG with the logo cleanly integrated into the QR code.
- **Live preview** — the QR preview updates as you type or change logo settings.
- **Read QR from image** — use the **Browse…** button below the preview to decode QR codes from an image file and load the result into the text box.
- **Context menu** — right-click either text box for Cut, Copy, Paste, and Select All actions.
- **Settings persistence** — remembers your window position, input text, and appearance choices.
- **Cross-platform compatibility** — runs on Windows and works with Linux via [Mono](https://www.mono-project.com/).

## 📥 Download

Get the latest release from the [Releases page](https://github.com/ArdeshirV/QrCodeGeneratorWithLogo/releases).

Each release package contains:

| File | Purpose |
| --- | --- |
| `QrCodeGeneratorWithLogo.exe` | Application executable |
| `QrCodeGeneratorWithLogo.exe.config` | Default application settings |
| `ArdeshirV.Forms.dll` | Shared form controls and resources |
| `ArdeshirV.Tools.QrCode.dll` | QR encoding library |
| `zxing.dll` | QR image decoding library |

Extract the archive and run `QrCodeGeneratorWithLogo.exe`.

## 🖱️ Usage

1. Type or paste the text or URL you want to encode.
2. To read a QR code from an image, click **Browse…** below the preview and select an image file. The decoded text is loaded into the input box.
3. Choose a **default** logo or select **Custom** to browse for your own image.
4. Enable or disable the logo shadow and adjust its shape, colour, and opacity.
5. Click **Save As Image…** to export the final QR code as a PNG file.

## 🎨 Logo & Shadow Options

| Option | Description |
| --- | --- |
| `Enable logo inside QR code` | Toggles logo rendering |
| `Default` | Selects a built-in logo from the dropdown |
| `Custom` | Uses an image file from your computer |
| `Enable shadow` | Toggles the fading background behind the logo |
| `Shadow Shape` | `Circle` or `Square` |
| `Color` | Shadow colour picker |
| `Shadow Blend` | Shadow transparency from 0% to 100% |

## 🛠️ Build from Source

### Requirements

- Windows with .NET Framework 4.0+ **or** Linux with Mono 6.x
- `ArdeshirV.Forms.dll` and `ArdeshirV.Tools.QrCode.dll`

### Build with Mono

```bash
xbuild QrCodeGeneratorWithLogo/QrCodeGeneratorWithLogo.csproj /p:Configuration=Release
```

### Build with Visual Studio / MSBuild

Open `QrCodeGeneratorWithLogo.sln` in Visual Studio, select **Release**, and build.

## 📁 Project Structure

```text
QrCodeGeneratorWithLogo/
├── FormMain.cs              # Main window logic, context menu, and QR image decoding
├── FormMain.Designer.cs     # WinForms designer layout
├── QrCodeData.cs            # QR encoding, logo rendering, caching, and export
├── Program.cs               # Application entry point
├── Properties/              # Assembly metadata, resources, and settings
├── lib/                     # Bundled ZXing.Net decoder
└── img/                     # Screenshots and logo assets
```

## 🤝 Credits

- **Developer:** [ArdeshirV](https://github.com/ArdeshirV)
- **QR Code Icon:** Muhammad Haq — Creative Commons Attribution-NonCommercial 3.0 Unported, shared by [freeicons.io](https://freeicons.io/user-interface-icons-7/qr-code-icon-37247)
- **QR Encoding:** [ArdeshirV.Tools.QrCode](https://github.com/ArdeshirV)

## 💛 Support the Project

If this project is useful to you, donations are greatly appreciated.

### Bitcoin

![Bitcoin donation QR](https://raw.githubusercontent.com/ArdeshirV/resources/master/Wallets/Donation/QR/Bitcoin%201GtjrxH6t8om8KwHAHKpcG5SAwVSsm4PEi.png)

`1GtjrxH6t8om8KwHAHKpcG5SAwVSsm4PEi`

### Ethereum

![Ethereum donation QR](https://raw.githubusercontent.com/ArdeshirV/resources/refs/heads/master/Wallets/Donation/QR/Ethereum%200x6E6465394D14975956cd1BD37ab4E35F2C60300E.png)

`0x6E6465394D14975956cd1BD37ab4E35F2C60300E`

## 📄 License

Copyright © 2021 [ArdeshirV](mailto:ArdeshirV@protonmail.com). Licensed under **GPLv3+**.
