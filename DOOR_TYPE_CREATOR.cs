using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

using System;
using System.Runtime.InteropServices;

namespace DOOR_TYPE_CREATOR
{
    [TransactionAttribute(TransactionMode.Manual)]
    [RegenerationAttribute(RegenerationOption.Manual)]

    public class DOOR_TYPE_CREATOR : IExternalCommand
    {
        #region Private Fields
        private Document _doc;
        #endregion

        #region Открываемое окно только поверх родительского

        // Импортируем функции WinAPI
        [DllImport("user32.dll")]
        private static extern IntPtr GetActiveWindow();

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr GetWindowLongPtr(IntPtr hWnd, int nIndex);

        private const int GWL_HWNDPARENT = -8;

        public void ShowMyForm(UIApplication uiapp)
        {
            // Получаем дескриптор окна Revit
            IntPtr revitHandle = GetActiveWindow();


            NewSymbolCommand_EventHandler newSymbolCommand_eventHandler
                = new NewSymbolCommand_EventHandler();
            newSymbolCommand_eventHandler.Initialize();

            Config config = new Config(); //перенести создание оъекта в другое месте

            NewDoorTypeForm newDoorTypeForm
                    = new NewDoorTypeForm(_doc, newSymbolCommand_eventHandler, config);

            newDoorTypeForm.Show();


            // Указываем Revit как родительское окно
            IntPtr formHandle = newDoorTypeForm.Handle; 
            SetWindowLongPtr(formHandle, GWL_HWNDPARENT, revitHandle);
        }
        #endregion

        //------------------------- Methods -----------------------------------------------------

        public Result Execute(ExternalCommandData commandData,
            ref string message, ElementSet elements)
        {
            _doc = commandData.Application.ActiveUIDocument.Document;

            try
            {
                ShowMyForm(commandData.Application);
            }
            catch (OperationCanceledException)
            {
                return Result.Succeeded;
            }            
            catch (Exception ex)
            {
                TaskDialog.Show("Ошибка", ex.Message);
            }           

            return Result.Succeeded;
        }
    }
}

