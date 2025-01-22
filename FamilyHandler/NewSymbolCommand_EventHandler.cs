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
                        break; 
                    } 
                }
                if (!newSymbolNameIsUniq) throw new Exception
                        ($"Тип двери с именем \"{_newSymbolName}\" уже существует");


                using (Transaction transaction = new Transaction(doc))
                {
                    transaction.Start($"Создание нового типа двери \"{_newSymbolName}\"");

                    _newType = _existSymbol.Duplicate(_newSymbolName) as FamilySymbol;

                    string errors = null;

                    foreach (var paramAndValue in _symbolParamsAndValuesDict)
                    {
                        string paramName = paramAndValue.Key;
                        string paramValue = paramAndValue.Value;
                        try
                        {
                            SetValueToParam(paramName, paramValue);
                        }
                        catch
                        { errors += $"Параметр \"{paramName}\", значение \"{paramValue}\"\n"; }
                    }

                    if (errors != null) TaskDialog.Show("Незаполненные параметры", errors);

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
                case "YesNo":
                    {
                        if(Value=="False")
                        parameter.Set(0);
                        else parameter.Set(1);
                        
                        break;
                    }
                //case "FamilyType":
                //    {
                //        parameter.Set(0);

                //        break;
                //    }
                default :
                    TaskDialog.Show("Ошибка", $"Тип данных: {dataType}");
                    break;
            }
        }

        private Parameter GetParamByName(string ParameterName)
        {
            Parameter parameterType = _newType.LookupParameter(ParameterName);
            return parameterType;
        }
    }
}

