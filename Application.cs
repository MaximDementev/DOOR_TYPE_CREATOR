using Autodesk.Revit.UI;
using System.IO;
using System.Reflection;
using System.Windows.Media.Imaging;
using System;

namespace DOOR_TYPE_CREATOR
{
    public class Application : IExternalApplication
    {
        public Result OnStartup(UIControlledApplication application)
        {
            string assemblyLocation = Assembly.GetExecutingAssembly().Location,
                   iconsDirectoryPath = Path.GetDirectoryName(assemblyLocation) + @"\icons\";

            string tabName = "KRGP";

            application.CreateRibbonTab(tabName);

            #region 1. Архитектура
            {
                RibbonPanel panel = application.CreateRibbonPanel(tabName, "Архитектура");

                panel.AddItem(new PushButtonData(nameof(DOOR_TYPE_CREATOR), "Двери", assemblyLocation, typeof(DOOR_TYPE_CREATOR).FullName)
                {
                    LargeImage = new BitmapImage(new Uri(iconsDirectoryPath + "green.png"))
                });
            }
            #endregion


            return Result.Succeeded;
        }

        public Result OnShutdown(UIControlledApplication application)
        {
            return Result.Succeeded;
        }
    }
}
