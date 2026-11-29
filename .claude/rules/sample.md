---
paths:
  - "samples/**"
---

# The sample

The sample also holds what the library deliberately does not ship but is worth showing how to
write: `Exceptions/AlertExceptionHandler` (an alert is the application's own wording, buttons and
languages), `Pages/ExceptionPageViewModel` (commands that catch and report), and `Wrapping/` (an
application's own types derived from the widgets). `Pages/ShowcasePage` is where the pictures in
`README.md` are taken; no UI test drives it. Nothing in the sample is packed, so a dependency it
takes on never reaches a consumer. A derived widget is shown on the same page as the widget it
derives from, not on a page of its own. How pages are laid out for the UI tests is the `ui-tests`
skill.

The sample's look stops at its icon and splash screen, in the violet `#8467E0` the package icon
shares. `Resources/Styles/Colors.xaml` stays as .NET MAUI's template left it, but for its
indentation, which is two spaces like every XAML file here. The styles the sample gives the widgets
go in `Resources/Styles/SmrStyles.xaml`, and those for `Wrapping/`'s types in
`Wrapping/AbcStyles.xaml`, both merged by `App.xaml`; not in `App.xaml` itself, and not in the
template's `Styles.xaml`.

Its `try`/`catch` is written out, as the library ships no aspect or weaver for it (*Scope and
non-goals* in `CLAUDE.md`).
