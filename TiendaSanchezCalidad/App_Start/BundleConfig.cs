using System.Web;
using System.Web.Optimization;

namespace TiendaSanchezCalidad
{
    public class BundleConfig
    {
        // Para obtener más información sobre las uniones, visite https://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            // SOLUCIÓN: Deshabilitar transformaciones para evitar que WebGrease intente minificar
            // archivos que contienen sintaxis ES6+ (const, arrow functions, etc.)
            // Esto permite que los archivos se sirvan sin procesamiento adicional
            bundles.Clear();
            bundles.ResetAll();

            // jQuery primero (requerido por Bootstrap)
            var jqueryBundle = new ScriptBundle("~/bundles/jquery").Include(
                        "~/Scripts/jquery-{version}.js");
            jqueryBundle.Transforms.Clear();
            bundles.Add(jqueryBundle);

            // Bootstrap segundo (antes de scripts personalizados)
            // IMPORTANTE: bootstrap.bundle.js usa sintaxis ES6 que WebGrease no puede procesar
            var bootstrapBundle = new ScriptBundle("~/bundles/bootstrap").Include(
                      "~/Scripts/bootstrap.bundle.js");
            bootstrapBundle.Transforms.Clear(); // Evita NullReferenceException en WebGrease
            bundles.Add(bootstrapBundle);

            // Scripts complementarios al final (dependen de jQuery y Bootstrap)
            var complementosBundle = new ScriptBundle("~/bundles/complementos").Include(
                        "~/Scripts/fontawesome/all.min.js",
                        "~/Scripts/scripts.js",
                        "~/Scripts/chart.umd.js",
                        "~/Scripts/app.js");
            complementosBundle.Transforms.Clear();
            bundles.Add(complementosBundle);

            // CSS
            var cssBundle = new StyleBundle("~/Content/css").Include(
                      "~/Content/site.css",
                      "~/Content/custom-styles.css");
            cssBundle.Transforms.Clear();
            bundles.Add(cssBundle);

            // Deshabilitar completamente la optimización para evitar problemas con ES6
            BundleTable.EnableOptimizations = false;
        }
    }
}
