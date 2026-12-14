using System.Globalization;
using System.Windows;
using System.Windows.Markup;

namespace TiendaMantequillaVainilla
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            // Que los precios y fechas de los bindings usen el formato del equipo (coma decimal)
            FrameworkElement.LanguageProperty.OverrideMetadata(
                typeof(FrameworkElement),
                new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.IetfLanguageTag)));

            base.OnStartup(e);
        }
    }
}
