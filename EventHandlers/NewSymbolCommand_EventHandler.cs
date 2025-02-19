using System;
using System.Collections.Generic;
using System.Linq;

using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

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

        public void Raise(IDoor Door, System.Windows.Forms.Form form)
        {
            _specificDoor = Door;
            _form = form;
            _externalEvent.Raise();
        }
        #endregion

        //------------------ Methods ----------------------------------


        public void Execute(UIApplication app)
        {
            doc = app.ActiveUIDocument.Document;
            uidoc = app.ActiveUIDocument as UIDocument;
            _symbolParamsAndValuesDict = FamilyParams
                .GetParamsNamesAndValuesDict(_specificDoor);
            _newSymbolName = _specificDoor.GetSymbolName();
            List<FamilySymbol> existSymbols = new List<FamilySymbol>();
            string symbolIsMakedMessage = "";

            try
            {
                bool newSymbolNameIsUniq = CheckNewSymbolIsUnique(existSymbols);
                _existSymbol = existSymbols.FirstOrDefault();

                _form.Close();

                if (newSymbolNameIsUniq)
                { 
                    MakeNewSymbol(symbolIsMakedMessage);
                    symbolIsMakedMessage = $"Создан новый тип двери с именем \n\"{_newSymbolName}\"\n";
                }
                else
                    symbolIsMakedMessage = $"Тип двери с именем \n\"{_newSymbolName}\"\n уже существует\n";

                //-----------------------------------------------------------------------------------------------------------
                if (NewDialogWindow(symbolIsMakedMessage) == TaskDialogResult.Yes)
                {
                    try
                    {
                        uidoc.PromptForFamilyInstancePlacement(_newSymbol);
                    }
                    catch (Exception ex)
                    {
                        throw new Exception ($"Ошибка размещения\n{ex.Message}");
                    }

                }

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

        //------------------- private methods ------------------------------

        private void MakeNewSymbol(string symbolIsMakedMessage)
        {
            using (Transaction transaction = new Transaction(doc))
            {
                transaction.Start($"Создание нового типа двери \"{_newSymbolName}\"");

                _newSymbol = _existSymbol.Duplicate(_newSymbolName) as FamilySymbol;

                SymbolActivation(_newSymbol);

                string errors = null;
                foreach (var paramAndValue in _symbolParamsAndValuesDict)
                {
                    string paramName = paramAndValue.Key;
                    string paramValue = paramAndValue.Value;

                    try
                    {
                        FamilySymbolParameterHandler.SetValueToParam(_newSymbol, paramName, paramValue);
                    }
                    catch (Exception ex)
                    {
                        errors += $"Ошибка при установке параметра {paramName}: {ex.Message}\n";
                    }
                }
                if (errors != null)
                {
                    throw new Exception ($"Незаполненные параметры\n{ errors }");
                }

                SymbolActivation(_newSymbol);


                symbolIsMakedMessage = $"Тип двери с именем \n\"{_newSymbolName}\"\n создан\n";

                transaction.Commit();
            }
        }

        private void SymbolActivation(FamilySymbol familySymbol)
        {
            if (!familySymbol.IsActive)
            {
                familySymbol.Activate();
                familySymbol.Document.Regenerate();
            }
        }

        private TaskDialogResult NewDialogWindow(string symbolIsMakedMessage)
        {
            TaskDialog Dialog = new TaskDialog("Внимание");
            Dialog.MainInstruction = symbolIsMakedMessage;
            if (doc.ActiveView is ViewPlan || doc.ActiveView is View3D || doc.ActiveView is ViewSection)
            {
                Dialog.MainInstruction += "\nПерейти в режим установки двери?";
                Dialog.CommonButtons = TaskDialogCommonButtons.Yes | TaskDialogCommonButtons.No;
                Dialog.DefaultButton = TaskDialogResult.No;
            }

            return Dialog.Show();
        }

        private bool CheckNewSymbolIsUnique(List<FamilySymbol> existSymbols)
        {
            bool newSymbolNameIsUniq = true;
            List<ElementId> existSymbolsId = _specificDoor.GetFamily().GetFamilySymbolIds().ToList();
            foreach (ElementId elementId in existSymbolsId)
            {
                FamilySymbol familySymbol = doc.GetElement(elementId) as FamilySymbol;
                existSymbols.Add(familySymbol);
                if (familySymbol.Name == _newSymbolName)
                {
                    newSymbolNameIsUniq = false;
                    _newSymbol = familySymbol;
                    break;
                }
            }
            return newSymbolNameIsUniq;
        }
    }
}

