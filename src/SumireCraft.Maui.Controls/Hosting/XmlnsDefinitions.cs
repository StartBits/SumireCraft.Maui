// The URIs an application writes for the widgets in XAML, instead of the clr-namespace form. They
// are identifiers, not pages anyone needs to reach, and once published one cannot change or go
// without breaking every page that uses it. The documentation site's is the one the README shows,
// from 1.2; GitHub's, which 1.0 and 1.1 showed, stays for the pages written with it. Every public
// type in this assembly is in the one namespace, so each URI's one mapping reaches them all.
//
// Only the site's URI suggests a prefix: with smr on both, Visual Studio offered GitHub's URI as
// well as the site's. A page written with GitHub's keeps working without one. So should an
// undeclared smr: under .NET MAUI's implicit xmlns: its XamlLoader and source generator map each
// XmlnsPrefix's prefix to its URI, and the site's reaches the same types (read in .NET MAUI
// 10.0.20's source, not run). No trailing slash is accepted: the URIs Visual Studio offers have
// none.
//
// XmlnsPrefix is written in full because Microsoft.Maui.Graphics, imported implicitly too, has an
// attribute of the same name.
[assembly: XmlnsDefinition("https://sumirecraft.startbits.com", "SumireCraft.Maui.Controls")]
[assembly: Microsoft.Maui.Controls.XmlnsPrefix("https://sumirecraft.startbits.com", "smr")]
[assembly: XmlnsDefinition("https://github.com/startbits/SumireCraft.Maui", "SumireCraft.Maui.Controls")]
