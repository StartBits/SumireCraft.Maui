---
paths:
  - "tests/SumireCraft.Maui.UnitTests/**/*.cs"
---

# Unit tests that load XAML

A test class whose tests call `LoadFromXaml` belongs to `XamlLoadingCollection`
(`[Collection(XamlLoadingCollection.Name)]`), or to a collection that runs on its own, such as
`ApplicationCollection`. .NET MAUI's `XamlLoader` writes to a dictionary without a lock, and xUnit
runs test classes in parallel, so two classes loading XAML at once fail now and then -- often enough
to see, rarely enough to pass a first run. `SmrDateTimeInputTests` once went in without the
attribute and failed in parallel runs until it was added.

A class can be in one collection only. One that already belongs to another collection for another
reason, and loads XAML too, stays where it is, and that collection's definition is made to run on
its own: `DisableParallelization = true`, as `ApplicationCollection` has.
