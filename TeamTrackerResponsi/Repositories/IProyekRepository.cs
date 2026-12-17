using System.Collections.Generic;
using TeamTrackerResponsi.Models;

namespace TeamTrackerResponsi.Repositories
{
    public interface IProyekRepository
    {
        List<Proyek> GetAll();
        (decimal budget, decimal totalGajiLain, bool cukup) CekBudget(int idProyek, decimal gajiBaru, int? excludeDevId = null);
    }
}
