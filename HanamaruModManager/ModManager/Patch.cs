using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HanamaruModManager.ModManager
{
    public class Patch
    {
        public string ID = string.Empty;
        public string Author = string.Empty;
        public string Name = string.Empty;
        public string Description = string.Empty;
        public bool Enabled;

        public override string ToString()
        {
            return Name;
        }
    }
}
