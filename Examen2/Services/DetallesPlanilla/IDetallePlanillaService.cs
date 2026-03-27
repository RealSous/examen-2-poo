using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Examen2.Dtos.Common;
using Examen2.Dtos.DetallesPlanilla;

namespace Examen2.Services.DetallesPlanilla
{
    public interface IDetallePlanillaService
    {
        Task<ResponseDTO<List<DetallePlanillaDto>>> GetByPlanillaIdAsync(int planillaId);
        Task<ResponseDTO<List<DetallePlanillaDto>>> GetByEmpleadoIdAsync(int empleadoId);
        Task<ResponseDTO<DetallePlanillaDto>> GetOneByIdAsync(int id);
        Task<ResponseDTO<DetallePlanillaDto>> CreateAsync(DetallePlanillaCreateDto dto);
        Task<ResponseDTO<DetallePlanillaDto>> UpdateAsync(int id, DetallePlanillaCreateDto dto);
        Task<ResponseDTO<DetallePlanillaDto>> DeleteAsync(int id);
    }
}
