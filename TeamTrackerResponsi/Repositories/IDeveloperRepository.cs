using System.Data;
using TeamTrackerResponsi.Models;

namespace TeamTrackerResponsi.Repositories
{
    public interface IDeveloperRepository
    {
        DataTable GetAllWithMetrics();
        bool Insert(Developer developer);
        bool Update(Developer developer);
        bool Delete(int idDev);
    }
}
