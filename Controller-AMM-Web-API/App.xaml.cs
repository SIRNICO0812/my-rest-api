namespace Controller_AMM_Web_API
{
	public partial class App : Application
	{
		public App()
		{
			InitializeComponent();
		}

		protected override Window CreateWindow(IActivationState? activationState)
		{
			return new Window(new MainPage()) { Title = "Controller-AMM-Web-API" };
		}
	}
}
