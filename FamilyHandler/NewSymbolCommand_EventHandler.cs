using System;

using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace DOOR_TYPE_CREATOR
{
    public class NewSymbolCommand_EventHandler : IExternalEventHandler
    {
        #region Private Fields
        private IDoor _specificDoor;
        private ExternalEvent _externalEvent;
        #endregion

        #region Constructor
        public void Initialize()
        {
            _externalEvent = ExternalEvent.Create(this);
        }
        #endregion

        //------------------ Methods ----------------------------------

        public void Raise(IDoor Door)
        {
            _specificDoor = Door;
            _externalEvent.Raise();
        }

        public void Execute(UIApplication app)
        {

            try
            {
                FamilySymbol newType = _specificDoor.GetExistingSymbol()
                    .Duplicate(_specificDoor.GetSymbolName()) as FamilySymbol;
            }
            catch (Exception ex)
            {
                TaskDialog.Show("Ошибка", ex.Message);
            }
        }

        public string GetName()
        {
            return "NewSymbolService";
        }

    }
}
