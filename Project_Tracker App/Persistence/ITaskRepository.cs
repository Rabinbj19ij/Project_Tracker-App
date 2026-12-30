using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Tracker_App
{

	// This interface defines the methods used to save and load tasks.
	public interface ITaskRepository
	{
		// Saves all tasks to a file.
		void Save(List<TaskItem> tasks);

		// Loads tasks from a file.
		List<TaskItem> Load();

		// Keeps a copy of a damaged file and returns its path.
		string BackUpDamagedFile();
	}
}
