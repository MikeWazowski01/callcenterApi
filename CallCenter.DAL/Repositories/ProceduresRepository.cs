using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.DAL.Repositories
{
    public class ProceduresRepository:IProceduresRepository
    {
        private readonly DbContext _context;

        public ProceduresRepository(DbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<DbDataReader> ExecuteStoredProcedureReaderAsync(
        string storedProcedure,
        List<SqlParameter> parameters)
        {
            var command = _context.Database.GetDbConnection().CreateCommand();
            command.CommandText = storedProcedure;
            command.CommandType = CommandType.StoredProcedure;

            if (parameters != null && parameters.Any())
                command.Parameters.AddRange(parameters.ToArray());

            await _context.Database.OpenConnectionAsync();

            // Ejecutamos pero NO usamos 'using' porque queremos leer afuera
            var reader = await command.ExecuteReaderAsync(CommandBehavior.CloseConnection);

            // El reader queda abierto, la conexión se cerrará al cerrar el reader
            return reader;
        }
    }
}
