using UniCore.App.ViewModels.Dashboard;

namespace UniCore.App.Views.Dashboard;

public partial class DashboardView : ContentView
{
    public DashboardView(DashboardViewModel viewModel)
    {
        InitializeComponent();

        BindingContext = viewModel;
    }
}
