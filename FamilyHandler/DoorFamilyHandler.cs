using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DOOR_TYPE_CREATOR
{
    internal class DoorFamilyHandler : IFamilyHandler
    {
        #region Конструктор Singletone
        public static DoorFamilyHandler Instance { get; private set; }
            = new DoorFamilyHandler();
        private DoorFamilyHandler() { }
        #endregion

        //--------------------- public methods --------------------- 

        public void NewType(IFamily family)
        { 
            Family _family = new FilteredElementCollector(family.GetDocument())
                   .OfClass(typeof(Family))
                   .FirstOrDefault(f => f.Name.Equals(family.GetFamilyName())) as Family;

            if (_family == null)
                throw new Exception($"Не удалось найти семейство {family.GetFamilyName()}.");
            
            List<FamilySymbol> familySymbols = new List<FamilySymbol>();
            ISet<ElementId> symbolIds = _family.GetFamilySymbolIds();

            foreach (ElementId symbolId in symbolIds)
            {
                FamilySymbol symbol = family.GetDocument().GetElement(symbolId) as FamilySymbol;
                if (symbol != null)
                    familySymbols.Add(symbol);
            }

            if (familySymbols.Count == 0)
                throw new Exception($"В семействе {family.GetFamilyName()} нет доступных типов");
            
            FamilySymbol doorType = familySymbols.First();

            string newTypeName = GetTypeName(family);

            ElementType newType = doorType.Duplicate(newTypeName);
        }

        public string GetTypeName(IFamily family)
        {
            string typeName = 
                DateTime.Now.ToString("yyyy.MM.dd_HH.mm.ss"); 
            //TODO реализовать конструктор имени типа

            return typeName;
        }

        public void SetParametersValues (IFamily family)
        {
           throw new NotImplementedException("");
        }

        //--------------------- private methods --------------------- 
    }
}
