---
paths:
  - "src/**/*.cs"
  - "src/Directory.Build.targets"
  - "samples/**/*.cs"
---

# Writing the libraries

What the conventions in `CLAUDE.md` do not catch, and was learned the hard way here. The sample's
`Wrapping/` types declare bindable properties too, and are copied by app authors, so the first two
hold there as well.

- **A behavior in a `Style` is one instance**, attached to every view the style is applied to, and
  it never appears in a view's `Behaviors`. A behavior that keeps state keeps it per view, the way
  `SmrTapBehavior` does with a `ConditionalWeakTable<View, ...>`.
- **Give a `BindableProperty` a reference-type default through `defaultValueCreator`**, not a static
  field. Static initializers run in declaration order, so a field declared below the property is
  still null when the property is created. A `Brush` is an `Element`, so one instance should not be
  shared as every control's default anyway.
- **The libraries are `IsAotCompatible`**, and `src/Directory.Build.targets` turns the trim
  analyzer back on after `Microsoft.Maui.Controls` switches it off. Without that,
  `Type.GetType(string)` and the like build without a word. Code that needs reflection is annotated
  (`[DynamicallyAccessedMembers]`, `[RequiresUnreferencedCode]`), never suppressed. Seeing what
  trimming does at run time is in the `consumer-build` skill.
