using CallCenter.BLL.DTOs;
using CallCenter.BLL.Interfaces;
using CallCenter.Common.Exceptions;
using CallCenter.ToolsEF.UnitOfWork;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace CallCenter.BLL.Services
{
    public class PersonaService:IPersonaService
    {
        private readonly IUnitOfWork _uw;

        public PersonaService(IUnitOfWork uw)
        {
            _uw = uw;
        }

        public async Task<List<PersonaDTOs>> GetPersona(int idIncidencia)
        {
            try
            {
                var param = new[]
                {
                     new SqlParameter("@IdPersona", idIncidencia),
                };

                var persona = await _uw.Persona.ExecuteStoredProcedureAsync("EXEC uspGetPersona @IdPersona", param);

                var lista = persona.Select(persona =>
                {

                    return new PersonaDTOs
                    {
                        IdPersona = persona.IdPersona,
                        Nombre = persona.Nombre,
                        ApellidoPaterno = persona.ApellidoPaterno,
                        ApellidoMaterno = persona.ApellidoMaterno,
                        Telefono = persona.Telefono,
                        Curp = persona.Curp,
                        INE = persona.INE,
                        Direccion = persona.Direccion,
                        Grupo = persona.Grupo,
                        FechaNacimiento = persona.FechaNacimiento,
                        IdSucursal = persona.IdSucursal
                    };

                }).ToList();


                return lista;

            }
            catch (Exception ex)
            {
                throw new ExceptionError("Tuvimos un problema al cargar los datos de las personas " + ex.Message, null, HttpStatusCode.Found);

            }
        }
    }
}
