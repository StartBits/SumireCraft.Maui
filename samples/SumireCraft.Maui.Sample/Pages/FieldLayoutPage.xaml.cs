namespace SumireCraft.Maui.Sample.Pages;

public partial class FieldLayoutPage : ContentPage
{
    public FieldLayoutPage()
    {
        InitializeComponent();

        BindingContext = new FieldPageViewModel();
    }
}
