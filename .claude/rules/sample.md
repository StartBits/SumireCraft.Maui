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
takes on never reaches a consumer: `Pages/CitiesPopup`, which the chooser fields open, is made
with Syncfusion's open source `SfPopup`, versioned in `samples/Directory.Packages.props`, and the
library depends on no popup. That popup is one for each window, because one made for each
field kept the field alive; its remarks say when. A derived widget is shown on the same page as the
widget it derives from, not on a page of its own. How pages are laid out for the UI tests is the
`ui-tests` skill.

The sample's look stops at its icon and splash screen, in the violet `#8467E0`, which is the
sample's own and need not match the package icon. `Resources/Styles/Colors.xaml` stays as .NET
MAUI's template left it, but for its indentation, which is two spaces like every XAML file here.
The styles the sample gives the widgets go in `Resources/Styles/SmrStyles.xaml`, and those for
`Wrapping/`'s types in `Wrapping/AbcStyles.xaml`, both merged by `App.xaml`; not in `App.xaml`
itself, and not in the template's `Styles.xaml`.

Its `try`/`catch` is written out, as the library ships no aspect or weaver for it (*Scope and
non-goals* in `CLAUDE.md`).

Its bindings are compiled, because app authors copy the sample: a page whose code-behind sets a
view model as its `BindingContext` names that type in `x:DataType` on its root, and a binding to
another element through `x:Reference` carries its own, as in
`{Binding IsToggled, Source={x:Reference BorderSwitch}, x:DataType=Switch}`. Nothing says when one
is missed. The sample's XAML is compiled by the source generator, and with .NET MAUI 10.0.20 a
binding whose path the type does not have falls back to a reflection binding without a warning,
and so does a page without `x:DataType`. So after adding or renaming a binding, build with
`-p:EmitCompilerGeneratedFiles=true` and look in the page's generated file, found under `obj/` by
its name (`Pages_TapPage.xaml.xsg.cs`), since some targets put a runtime identifier's folder in
the path: every `new ...BindingExtension()` should be followed by a
`CreateTypedBindingFrom_...` call, and a `new ...Binding(` is one that fell back.
