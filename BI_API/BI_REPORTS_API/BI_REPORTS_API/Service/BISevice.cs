using BI_REPORTS_API.Model;
using BI_REPORTS_API.Reposit;
using Oracle.ManagedDataAccess.Client;

namespace BI_REPORTS_API.Service
{
    public class BISevice : IBI
    {
        private readonly string _connectionString;

        public BISevice(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DbConnection");
        }

        public List<BI> GetBILinks() 
        {
            var biDataList = new List<BI>(); 

            using (var connection = new OracleConnection(_connectionString))
            {
                connection.Open();

                using (var command = new OracleCommand("SELECT NAME, COLOR, BORDERCOLOR, URL, VISIBLE FROM mes_get_power_bi_links", connection))
                {
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var biData = new BI
                            {
                                name = reader["NAME"]?.ToString(),
                                color = reader["COLOR"]?.ToString() ,
                                bordercolor = reader["BORDERCOLOR"]?.ToString() ,
                                url = reader["URL"]?.ToString() ,
                                visible = reader["VISIBLE"]?.ToString() 
                            };
                             
                            biDataList.Add(biData);
                        }
                    }
                }
                connection.Close();
            }

            return biDataList;
        }
        public bool GetPermisionStatusInterface(string user , string password)
        {
            bool resultdata = false ;  
            using(var connection = new OracleConnection(_connectionString))
            {
                connection.Open();
                using(var command = new OracleCommand(
                    " select m.user_name , m.password_value " +
                    "from Administration_password m " +
                    "where m.user_name = '"+user+"' and m.password_value = '"+password+"' " , connection)) 
                {
                    using (var reader = command.ExecuteReader() )
                    {
                        resultdata = reader.Read();
                    }
                }
                connection.Close();
            }
            return resultdata; 

        } 
        public string AddBILinks(string name , string color , string bordercolor , string url , string visible)
        {  
            string status = ""; 
            using (var connection = new OracleConnection(_connectionString))
            {
                connection.Open();
                using (var command = new OracleCommand(" insert into mes_get_power_bi_links" +
                    " values" +
                    " ( '"+name+"' , '"+color+"' , '"+bordercolor+"' , '"+url+"' , '"+visible+"' ) ", connection)) 
                {
                    try
                    {
                        int rows = command.ExecuteNonQuery();
                        status = rows > 0 ? "Success" : "Failed to Insert";
                    } catch(Exception ex) {
                        status = ex.Message;
                    }
                } 
                connection.Close();
            }
            return status;
        } 


    }
}
