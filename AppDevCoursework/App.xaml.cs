namespace AppDevCoursework
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new MainPage())
            {
                Title = "Gradewell",
                Width = 1280,
                Height = 800,
                MinimumWidth = 900,
                MinimumHeight = 620
            };
        }
    }
}
