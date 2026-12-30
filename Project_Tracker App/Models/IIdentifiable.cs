using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Tracker_App
{
    // This interface ensures that every task has an ID.
    public interface IIdentifiable
    {
        // Other classes can read the task ID but cannot change it through this interface.
        int Id { get; }
    }

   
}
