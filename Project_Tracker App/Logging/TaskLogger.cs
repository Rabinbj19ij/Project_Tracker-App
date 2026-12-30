using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Tracker_App
{
    // Interface for recording task activities
    public interface TaskLogger
    {
        void Log(string message);
    }
}
