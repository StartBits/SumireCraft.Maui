using SumireCraft.Maui.Controls;

namespace SumireCraft.Maui.UnitTests.Fields;

// A field whose labels the tests can reach, the way a derived type of the application's own reaches
// them: through the protected properties, whether or not the field shows them.
internal sealed class ExposedFieldLayout : SmrFieldLayout
{
    public new Label TitleLabel => base.TitleLabel;

    public new Label ErrorLabel => base.ErrorLabel;

    public bool Shows(Label label) => Children.Contains(label);
}
