using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Tracker_App
{
     // Every task must have an ID
    public interface IIdentifiable
    {
            
        int Id { get; set; }
    }

   
}
