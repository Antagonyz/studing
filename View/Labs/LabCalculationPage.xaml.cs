using studing.ViewModels.Labs;

namespace studing.View.Labs;

public partial class LabCalculationPage : ContentPage
{
    private readonly LabCalculationViewModel _vm;

    public LabCalculationPage(LabCalculationViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    private void OnValidateAllClicked(object sender, EventArgs e)
    {
        foreach (var field in _vm.Fields)
        {
            _vm.ValidateFieldCommand.Execute(field);
        }
    }
}