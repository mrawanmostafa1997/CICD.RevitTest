using Autodesk.Revit.UI;

namespace CICD.RevitTest
{
    public class App : IExternalApplication
    {
        public Result OnStartup(UIControlledApplication application)
        {
            TaskDialog.Show(
                "CICD Revit Test",
                "Revit Add-in Started!"
            );

            return Result.Succeeded;
        }

        public Result OnShutdown(UIControlledApplication application)
        {
            return Result.Succeeded;
        }
    }
}