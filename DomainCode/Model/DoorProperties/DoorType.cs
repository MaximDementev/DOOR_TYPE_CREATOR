using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DOOR_TYPE_CREATOR
{
    [TypeConverter(typeof(EnumDescriptionTypeConverter))]
    public enum DoorType
    {
        [Description("Стальная (ГОСТ Р 57327-2016)")]
        STEEL,

        [Description("Деревянная (ГОСТ 475-2016)")]
        WOOD,

        [Description("Алюминиевая (ГОСТ 23747-2015)")]
        ALUM,

        [Description("ПВХ (ГОСТ 30970-2023)")]
        PVC,

        [Description("Стальные противопожарные (ГОСТ Р 57327-2016)")]
        STEEL_FR_GOST,

        [Description("Стальные противопожарные (индивидуального изготовления)")]
        STEEL_FR_INDIVIDUAL,

        [Description("Алюминиевые противопожарные (индивидуального изготовления)")]
        ALUM_FR_INDIVIDUAL
    } 
}
