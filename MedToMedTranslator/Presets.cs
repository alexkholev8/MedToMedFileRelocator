using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedToMedTranslator    //MedToMedFileRelocator
{
    public class Presets
    {
        public static string SourceDocDirectory { get; set; }
        public static string TargetDocDirectory { get; set; }
        public static string TargetServer { get; set; }
        public static string TargetCatalog { get; set; }
        public static bool SplitLibrary { get; set; }

        public Presets()
        {
            SplitLibrary = true;
        }
    }
}
