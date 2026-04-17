using BI_REPORTS_API.Model; 

namespace BI_REPORTS_API.Reposit
{

    public interface IBI
    { 
        List<BI> GetBILinks();
        bool GetPermisionStatusInterface(string user , string password);
        string AddBILinks(string name, string color, string bordercolor, string url, string visible); 
    } 

}
