using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.DAL.Repositories
{
    public interface IProceduresRepository
    {
        Task<DbDataReader> ExecuteStoredProcedureReaderAsync(
        string storedProcedure,
        List<SqlParameter> parameters);
    }
}
