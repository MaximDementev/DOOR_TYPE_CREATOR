using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;

namespace DOOR_TYPE_CREATOR
{
    [TransactionAttribute(TransactionMode.Manual)]
    [RegenerationAttribute(RegenerationOption.Manual)]

    public class DOOR_TYPE_CREATOR : IExternalCommand
    {
        #region Private Fields
        private Document _doc;
        #endregion

        //------------------------- Methods -----------------------------------------------------

        public Result Execute(ExternalCommandData commandData, 
            ref string message, ElementSet elements)
        {
            _doc = commandData.Application.ActiveUIDocument.Document;

            NewSymbolCommand_EventHandler newSymbolCommand_eventHandler 
                = new NewSymbolCommand_EventHandler();
            newSymbolCommand_eventHandler.Initialize();

            try
            {
                NewDoorTypeForm newDoorTypeForm
                    = new NewDoorTypeForm(_doc, newSymbolCommand_eventHandler);
                newDoorTypeForm.Show();
            }
            catch (Exception ex) 
            {
                TaskDialog.Show("Ошибка", ex.Message);
            }
            

            return Result.Succeeded;
        }
    }
}

