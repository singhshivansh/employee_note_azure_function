using EmployeeNote.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeNote
{
    public interface IEmployeeService
    {
        Model.EmployeeNote AddNote(Model.EmployeeNote note);
        List<Model.EmployeeNote> GetAllNotes();
    }

    public class EmployeeService : IEmployeeService
    {
        public List<Model.EmployeeNote> _notes = new List<Model.EmployeeNote>();
        public Model.EmployeeNote AddNote(Model.EmployeeNote note)
        {
            note.id = Guid.NewGuid();
            _notes.Add(note);
            return note;
        }
        
        public List<Model.EmployeeNote> GetAllNotes() { return _notes; }
    }
}
