using studing.ViewModels;

namespace studing.View
{
	public partial class MenuPage1 : ContentPage
	{
		public MenuPage1(StudentViewModel vm)
		{
			InitializeComponent();
			BindingContext = vm;
		}
	}
}
