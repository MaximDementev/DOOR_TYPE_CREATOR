using System;
using System.Collections.Generic;
using System.IO;

using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace DOOR_TYPE_CREATOR
{
    public class LoadFamilyCommand_EventHandler : IExternalEventHandler
    {
        #region Private Fields        
        private ExternalEvent _externalEvent;
        private Document _doc;
        List<string> _doorsToLoadList = new List<string>();
        #endregion

        #region Constructor
        public void Initialize()
        {
            _externalEvent = ExternalEvent.Create(this);
        }
        public void Raise(Document document, List<string> doorsToLoadList)
        {
            _doc = document;
            _doorsToLoadList = doorsToLoadList;
            _externalEvent.Raise();
        }
        #endregion

        //------------------ Methods ----------------------------------

        public void Execute(UIApplication app)
        {
            if(_doorsToLoadList.Count == 0) return;

            using (Transaction trans = new Transaction(_doc, $"Загрузка семейств дверей"))
            {
                trans.Start();
                try
                {

                    foreach (string familyPath in _doorsToLoadList)
                    {
                        string familyName = Path.GetFileNameWithoutExtension(familyPath);
                        string familyDirectory = Path.GetDirectoryName(familyPath);

                        if (!File.Exists(familyPath))
                            throw new Exception($"Не удалось найти файл семейство {familyName} по адресу {familyDirectory}");

                        Family family;
                        if (!_doc.LoadFamily(familyPath, out family))
                            throw new Exception($"Не удалось загрузить семейство {familyName}");

                    
                    }
                }
                catch (Exception ex)
                {
                    trans.RollBack();
                    throw new Exception($"Ошибка при загрузке семейств: {ex.Message}");
                }

                _doc.Regenerate();
                trans.Commit();
            }
        }


        public string GetName()
        {
            return $"Загрузка семейства дверей";
        }
    }
}

