# Changelog

All notable changes to DPrint Spooler Manager are documented in this file.

## [1.0.2] - 2026-12-09

### Added
- Reusable WPF confirmation, information, warning, and error dialogs.
- Theme-aware custom dialogs with matching title bar, border, buttons, and interaction states.

### Fixed
- Read numeric print-job state from WMI `StatusMask` instead of attempting to parse the string `JobStatus`.
- Correct the `Offline` and `Paper Out` status-mask values.
- Use `JobStatus` as the text fallback when no recognized `StatusMask` flag is present.
- Bind sort indicators to the column header's `SortDirection` property.
- Restore WPF column resize grippers in the custom column-header template.
- Improve DataGrid column-header hover and pressed feedback in Dark Mode and Light Mode.

## [1.0.1] - 2026-11-10

### Added
- About window with author, acknowledgement, version, and license information.
- Windows executable metadata for product, company, authorship, and copyright.
- DProject publisher identity in application metadata and project documentation.

## [1.0.0] - Baseline

### Added
- WPF application for Windows Print Spooler and print queue management.
- Start, stop, and restart the Print Spooler service.
- Monitor print jobs with automatic refresh.
- Remove a selected print job or clear all print jobs across all printers.
- Separate Activity Log window.
- Dark Modern and Light themes.
- Manual refresh and automatic refresh toggle.
- Queue table sorting and native scrollbars.

### Known Issues
- The queue table's sort-direction indicator is not visibly rendered in the current baseline. Sorting itself remains available.

## [Unreleased]

- Future changes and improvements.
