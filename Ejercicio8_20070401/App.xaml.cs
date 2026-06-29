using Microsoft.Extensions.DependencyInjection;

namespace Ejercicio8_20070401
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

                MainPage = new PaginaDosFlyout();
            }
        }
    }
