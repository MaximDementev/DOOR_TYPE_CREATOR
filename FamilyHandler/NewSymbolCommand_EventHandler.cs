using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Events;

namespace DOOR_TYPE_CREATOR
{
    public class NewSymbolCommand_EventHandler : IExternalEventHandler
    {
        #region Private Fields
        private Document doc;
        private UIDocument uidoc;

        private System.Windows.Forms.Form _form;
        private IDoor _specificDoor;
        private ExternalEvent _externalEvent;
        private FamilySymbol _existSymbol;
        private FamilySymbol _newSymbol;

        private Dictionary<string, string> _symbolParamsAndValuesDict;
        private string _newSymbolName;
        #endregion

        #region Constructor
        public void Initialize()
        {
            _externalEvent = ExternalEvent.Create(this);
        }
        #endregion

        //------------------ Methods ----------------------------------

        public void Raise(IDoor Door, System.Windows.Forms.Form form)
        {
            _specificDoor = Door;
            _form = form;
            _externalEvent.Raise();
        }

        public void Execute(UIApplication app)
        {
            doc = app.ActiveUIDocument.Document;
            uidoc = app.ActiveUIDocument as UIDocument;
            _symbolParamsAndValuesDict = FamilyParamHandler
                .GetParamsNamesAndValuesDict(_specificDoor);
            _newSymbolName = _specificDoor.GetSymbolName();
            List<FamilySymbol> existSymbols = new List<FamilySymbol>();

            try
            {

                List<ElementId> existSymbolsId = _specificDoor.GetFamily().GetFamilySymbolIds().ToList();
                existSymbolsId.ForEach(f =>
                {
                    existSymbols.Add(doc.GetElement(f) as FamilySymbol);
                });
                _existSymbol = existSymbols.FirstOrDefault();

                bool newSymbolNameIsUniq = true;
                foreach (FamilySymbol familySymbol in existSymbols)
                {
                    if (familySymbol.Name == _newSymbolName)
                    {
                        newSymbolNameIsUniq = false;
                        _newSymbol = familySymbol;
                        break;
                    }
                }

                _form.Close();


                if (newSymbolNameIsUniq)
                {
                    using (Transaction transaction = new Transaction(doc))
                    {
                        transaction.Start($"Создание нового типа двери \"{_newSymbolName}\"");

                        _newSymbol = _existSymbol.Duplicate(_newSymbolName) as FamilySymbol;

                        if (!_newSymbol.IsActive)
                        {
                            _newSymbol.Activate();
                            doc.Regenerate();
                        }

                        string errors = null;

                        foreach (var paramAndValue in _symbolParamsAndValuesDict)
                        {
                            string paramName = paramAndValue.Key;
                            string paramValue = paramAndValue.Value;

                            FamilySymbolParameterHandler.SetValueToParam(_newSymbol, paramName, paramValue);
                        }

                        if (errors != null) TaskDialog.Show("Незаполненные параметры", errors);

                        TaskDialog.Show("Внимание", $"Тип двери с именем \"{_newSymbolName}\" создан\n" +
                            $"Переходим в режим установки двери");

                        transaction.Commit();
                    }
                }
                else
                    TaskDialog.Show("Внимание", $"Тип двери с именем \"{_newSymbolName}\" уже существует\n" +
                        $"Переходим в режим установки двери");
                //-----------------------------------------------------------------------------------------------------------

                using (Transaction transaction = new Transaction(doc))
                {
                    transaction.Start($"Установка нового экземпляра двери \"{_newSymbolName}\"");

                    if (!_newSymbol.IsActive)
                    {
                        _newSymbol.Activate();
                        doc.Regenerate();
                    }

                    transaction.Commit();
                }

                uidoc.PromptForFamilyInstancePlacement(_newSymbol);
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

