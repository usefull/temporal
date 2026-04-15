using System.Data;
using System.Threading.Tasks;

namespace ICD_import_razorPages_core.Services
{
    public interface IFileReader
    {
        DataTable read();
    }
}