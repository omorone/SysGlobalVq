using System.Collections.Generic;

namespace WebApplicationPlanta.Models
{
    public class SystemOeePrimaryPlantModel
    {
        
        // Secciones
        public static readonly Dictionary<int, string> Sections = new()
        {
            {1000747, "Grader Calibrado 1" },
            {1003203, "Grader Calibrado 2" },
        };
        // Paros Programados
        public static readonly Dictionary<string, string> ScheduledStoppages = new()
        {
            { "1", "Colación" },
            { "2", "Ejercicio Compensatorio" },
            { "3", "Cambio de Lote" },
            { "4", "Charla de Seguridad" },
            { "5", "Puesta en Marcha" },
            { "6", "Término de Marcha" }
        };
        // mano de obra asociada
        public static readonly Dictionary<string, string> AssociatedWorkforce = new()
        {
            { "1", "Alimentador" },
            { "2", "Apoyo" },
            { "3", "Asistente Proceso" },
            { "4", "Baader 142" },
            { "5", "Clasificadoras" },
            { "6", "Coordinador de Flujo" },
            { "7", "Cortador de Riñon" },
            { "8", "Corte de Agallas" },
            { "9", "Corte de Cabezas" },
            { "10", "Eviscerador" },
            { "11", "Limpieza (cucharas)" },
            { "12", "Moldeador" },
            { "13", "Operador Chiller Morris" },
            { "14", "Planillera" },
            { "15", "Sajador" },
            { "16", "Stunner" },
            { "17", "Supervisor" },
            { "18", "Traslado de Carros"},
            { "19", "Traspaletero"}
        };
        // paros no programados en máquinas
        public static readonly Dictionary<string, string> UnscheduledStoppagesOfMachines = new()
        {
            {"1", "Stunner (LD,LI)"},
            {"2", "Balanza Recepción"},
            {"3", "Baader 142"},
            {"4", "Chiller desangrado"},
            {"5", "Chiller enfriado"},
            {"6", "Unifood"},
            {"7", "Ryco"},
            {"8", "Quality"},
            {"9", "Cintas"},
            {"10", "Deslimer"},
            {"11", "Balanza Calibrado"}
        };
        // paros no programados
        public static readonly Dictionary<string, string> UnscheduledStoppages = new()
        {
            {"1", "Aseo No Programado"},
            {"2", "Ajuste Cambio de Producto"},
            {"3", "Ajuste Cambio de Calibre"},
            {"4", "Ajuste Mecánico"},
            {"5", "Falla de Proceso"},
            {"6", "Falla Técnica"},
            {"7", "Falta MMPP"},
            {"8", "Liberación de línea "},
            {"9", "Falta Personal"},
            {"10", "Pérdida de Velocidad"},
        };

    }
}
