using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Examen2.Dtos.Common;
using Examen2.Dtos.Empleados;

namespace Examen2.Services.Empleados
{
    public interface IEmpleadoService
    {
        Task<ResponseDTO<List<EmpleadoDto>>> GetAllAsync();
        Task<ResponseDTO<EmpleadoDto>> GetOneByIdAsync(int id);
        Task<ResponseDTO<EmpleadoDto>> CreateAsync(EmpleadoCreateDto dto);
        Task<ResponseDTO<EmpleadoDto>> UpdateAsync(int id, EmpleadoCreateDto dto);
        Task<ResponseDTO<EmpleadoDto>> DeleteAsync(int id);
        Task<ResponseDTO<List<EmpleadoDto>>> GetActivosAsync();
    }
}
