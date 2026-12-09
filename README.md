# DPrint Spooler Manager

A lightweight Windows utility for monitoring and managing the Windows Print Spooler service and print queues.

## Features

- View the Windows Print Spooler service status.
- Start, stop, and restart the Print Spooler service.
- Monitor print jobs with automatic refresh (30-second interval).
- Manually refresh the print queue.
- View printer, document, user, status, page count, and submission time.
- Remove the selected print job.
- Clear all print jobs from all printers.
- View the activity log in a separate window.
- Switch between Dark and Light themes.
- Sort print queue columns with visible sort-direction indicators.
- Resize print queue columns.
- Use consistent, theme-aware custom dialogs for confirmations and operation messages.
- View application version, author credits, acknowledgements, and license in the About window.

## Requirements

### To run

- Windows 10 or later.
- Windows x64 architecture.
- Administrator privileges for service control and print-job deletion.

The portable release is self-contained and does not require a separate .NET Runtime installation.

### To build from source

- .NET 10 SDK.
- Windows environment.

## Build and run

Clone the repository, open a terminal in the project directory, then run:

```powershell
dotnet restore
dotnet build
dotnet run
```

The application requests Administrator permission at startup because some operations require elevation.

## Important notes

- The application uses Windows Management Instrumentation (WMI) to inspect and manage print jobs.
- Print-job state is read from the WMI `StatusMask` bit field, with `JobStatus` used as the text fallback.
- The application uses `ServiceController` to control the Windows Print Spooler service.
- Clearing or deleting print jobs is destructive: pending jobs may be permanently removed. Review the selected action and confirmation prompt before proceeding.
- The custom WPF column-header template includes sort indicators and resize grippers.
- Confirmation and operation dialogs use a reusable WPF window styled to match the active application theme.

## Project structure

```text
.
├── Models/
│   └── PrintJob.cs
├── Services/
│   ├── PrintQueueService.cs
│   └── SpoolerService.cs
├── AboutWindow.xaml
├── AboutWindow.xaml.cs
├── CustomDialogWindow.xaml
├── CustomDialogWindow.xaml.cs
├── App.xaml
├── App.xaml.cs
├── LogWindow.xaml
├── LogWindow.xaml.cs
├── MainWindow.xaml
├── MainWindow.xaml.cs
├── DPrintSpoolerManager.csproj
├── DPrintSpoolerManager.ico
├── LICENSE
├── NOTICE
├── TRADEMARKS.md
├── CHANGELOG.md
└── README.md
```

The project and C# namespace use the `DPrintSpoolerManager` identity. The user-facing product and executable name are **DPrint Spooler Manager**.

## Disclaimer

DPrint Spooler Manager is an independent project and is not affiliated with, endorsed by, or supported by Microsoft or any printer manufacturer. Windows is a trademark of Microsoft Corporation.

## License

This project is licensed under the **Apache License 2.0**. See the [`LICENSE`](LICENSE) file for the complete license text.

Unless a file or component states otherwise, the project source code is distributed under Apache-2.0. Third-party dependencies and assets remain subject to their respective licenses and terms. The DPrint name and branding are not granted as trademarks by this software license.

## Credits

Published under the **DProject** identity.

Developed by **Sebastian**, with assistance from **OpenAI ChatGPT** during learning, design, and development. DPrint is an independent project; this acknowledgement does not imply endorsement by OpenAI.

Copyright © 2026 Sebastian.

## Download

**Current published version: v1.0.2**

[Download DPrint Spooler Manager for Windows x64](https://github.com/sebastian-dproject/dprint-spooler-manager/releases/tag/v1.0.2)

Download the ZIP package, extract it, and run `DPrint Spooler Manager.exe`.

No installer or separate .NET Runtime installation required.

For previous versions and source code, visit [GitHub Releases](https://github.com/sebastian-dproject/dprint-spooler-manager/releases).
