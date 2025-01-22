using Autodesk.Revit.UI;

using System.IO;
using System.Reflection;
using System.Windows.Media.Imaging;
using System;
using System.Linq;

namespace DOOR_TYPE_CREATOR
{
    public class Application : IExternalApplication
    {
        public Result OnStartup(UIControlledApplication application)
        {
            string assemblyLocation = Assembly.GetExecutingAssembly().Location,
                   iconsDirectoryPath = Path.GetDirectoryName(assemblyLocation) + @"\icons\";

            string tabName = "KRGP";
            string panelName = "Архитектура";
            string ribbonName = "Двери";


            try
            {
                application.CreateRibbonTab(tabName);
            }
            catch { }

            #region 1. Архитектура
            {
                RibbonPanel panel = application.GetRibbonPanels(tabName).Where(p => p.Name == panelName).FirstOrDefault();
                if (panel == null)
                {
                    panel = application.CreateRibbonPanel(tabName, panelName);
                }

                panel.AddItem(new PushButtonData(nameof(DOOR_TYPE_CREATOR), ribbonName, assemblyLocation, typeof(DOOR_TYPE_CREATOR).FullName)
                {
                    LargeImage = new BitmapImage(new Uri(iconsDirectoryPath + "DOOR_TYPE_CREATOR.png"))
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
