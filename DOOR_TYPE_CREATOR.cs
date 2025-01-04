using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using static Autodesk.Internal.Windows.SwfMediaPlayer;

namespace DOOR_TYPE_CREATOR
{
    [TransactionAttribute(TransactionMode.Manual)]
    [RegenerationAttribute(RegenerationOption.Manual)]

    public class DOOR_TYPE_CREATOR : IExternalCommand
    {
        public static ExternalCommandData currentCommandData { get; private set; }
        public static Autodesk.Revit.DB.Document doc { get; set; }

        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            currentCommandData = commandData;
            doc = commandData.Application.ActiveUIDocument.Document;
            NewDoorTypeForm.Instance.Show();

            return Result.Succeeded;
        }

    }
}

