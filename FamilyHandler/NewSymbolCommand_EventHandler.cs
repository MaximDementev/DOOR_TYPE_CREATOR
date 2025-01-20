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
        private IDoor _specificDoor;
        private ExternalEvent _externalEvent;
        private List<FamilySymbol> _existSymbols = new List<FamilySymbol>();
        private FamilySymbol _existSymbol;
        private FamilySymbol _newType;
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

        public void Raise(IDoor Door)
        {
            _specificDoor = Door;
            _externalEvent.Raise();
        }

        public void Execute(UIApplication app)
        {
            doc = app.ActiveUIDocument.Document;
            _symbolParamsAndValuesDict = FamilyParamHandler
                .GetSymbolParamsAndValues(_specificDoor);
            _newSymbolName = _specificDoor.GetSymbolName();

            try
            {
                List<ElementId> existSymbolsId = _specificDoor.GetFamily().GetFamilySymbolIds().ToList();                
                existSymbolsId.ForEach(f => 
                {
                    _existSymbols.Add(doc.GetElement(f) as FamilySymbol);
                });
                _existSymbol = _existSymbols.FirstOrDefault();

                bool newSymbolNameIsUniq = true;               
                foreach (FamilySymbol familySymbol in _existSymbols) 
                { 
                    if (familySymbol.Name == _newSymbolName) 
                    { 
                        newSymbolNameIsUniq = false; 
                        break; 
                    } 
                }
                if (!newSymbolNameIsUniq) throw new Exception($"Тип двери с именем \"{_newSymbolName}\" уже существует");


                using (Transaction transaction = new Transaction(doc))
                {
                    transaction.Start($"Создание нового типа двери \"{_newSymbolName}\"");

                    _newType = _existSymbol.Duplicate(_newSymbolName) as FamilySymbol;

                    foreach (var paramAndValue in _symbolParamsAndValuesDict)
                    {
                        string paramName = paramAndValue.Key;
                        string paramValue = paramAndValue.Value;
                        SetValueToParam(paramName, paramValue);
                    }

                    transaction.Commit();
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

        //---------------------------------------------------------------------------

        private void SetValueToParam (string ParameterName, string Value)
        {
            Parameter parameter = GetParamByName(ParameterName);
            string dataType = parameter.Definition.ParameterType.ToString();
            switch (dataType)
            {
                case "Text":
                    {
                        parameter.Set(Value);
                        break;
                    }
                case "Integer":
                    {
                        parameter.Set(Int32.Parse(Value));
                        break;
                    }
                case "Number":
                    {
                        parameter.Set(Int32.Parse(Value));
                        break;
                    }
                case "Length":
                    {
                        parameter.Set(Int32.Parse(Value) / 304.8);
                        break;
                    }
                case "BarDiameter":
                    {
                        char[] chars = new char[2];
                        chars[0] = ' ';
                        chars[1] = 'm';

                        Value = Value.Trim(chars);
                        parameter.Set(Int32.Parse(Value) / 304.8);
                        break;
                    }
            }
        }

        private Parameter GetParamByName(string ParameterName)
        {
            Parameter parameterType = _newType.LookupParameter(ParameterName);
            return parameterType;
        }
    }
}

