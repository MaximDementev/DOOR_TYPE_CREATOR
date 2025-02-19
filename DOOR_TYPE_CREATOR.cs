using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace DOOR_TYPE_CREATOR
{
    [TransactionAttribute(TransactionMode.Manual)]
    [RegenerationAttribute(RegenerationOption.Manual)]

    public class DOOR_TYPE_CREATOR : IExternalCommand
    {
        #region Private Fields
        private Document _doc;
        private Config _config;
        private NewSymbolCommand_EventHandler _newSymbolCommand_eventHandler;
        private LoadFamilyCommand_EventHandler _loadFamilyCommand_eventHandler;
        private NewDoorTypeForm _newDoorTypeForm;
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

            _newDoorTypeForm = new NewDoorTypeForm
                (_doc, _newSymbolCommand_eventHandler, _loadFamilyCommand_eventHandler, _config);
            if (_newDoorTypeForm.FormCanBeShowed)
            _newDoorTypeForm.Show();


            // Указываем Revit как родительское окно
            IntPtr formHandle = _newDoorTypeForm.Handle; 
            SetWindowLongPtr(formHandle, GWL_HWNDPARENT, revitHandle);
        }

        #endregion

        //------------------------- Methods -----------------------------------------------------

        public Result Execute(ExternalCommandData commandData,
            ref string message, ElementSet elements)
        {
            try
            {
                _doc = commandData.Application.ActiveUIDocument.Document;
                _config = new Config();
                _newSymbolCommand_eventHandler = new NewSymbolCommand_EventHandler();
                _newSymbolCommand_eventHandler.Initialize();

                _loadFamilyCommand_eventHandler = new LoadFamilyCommand_EventHandler();
                _loadFamilyCommand_eventHandler.Initialize();

                _config.LoadFromExcel(Config.ConfigPath);

                ShowMyForm(commandData.Application);
            }          
            catch (Exception ex)
            {
                TaskDialog.Show("Ошибка", ex.Message);
            }           

            return Result.Succeeded;
        }
    }
}

