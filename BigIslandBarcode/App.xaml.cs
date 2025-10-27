using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Application = Microsoft.Maui.Controls.Application;

#nullable enable

namespace BigIslandBarcode
{
	public partial class App : Application
	{
		public App()
		{
			InitializeComponent();
		}

		protected override Window CreateWindow(IActivationState? activationState)
		{
			// Wrap root page in NavigationPage so PushAsync works
			return new Window(new NavigationPage(new MainPage()));
		}
	}
}
