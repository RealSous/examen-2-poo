using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Examen2.Dtos.Common;
using Examen2.Dtos.Planillas;

namespace Examen2.Services.Planillas
{
    public interface IPlanillaService
    {
        Task<ResponseDTO<List<PlanillaDto>>> GetAllAsync();
        Task<ResponseDTO<PlanillaDto>> GetOneByIdAsync(int id);
        Task<ResponseDTO<PlanillaDto>> CreateAsync(PlanillaCreateDto dto);
        Task<ResponseDTO<PlanillaDto>> UpdateAsync(int id, PlanillaCreateDto dto);
        Task<ResponseDTO<PlanillaDto>> DeleteAsync(int id);
        Task<ResponseDTO<List<PlanillaDto>>> GetByPeriodoAsync(string periodo);
        Task<ResponseDTO<PlanillaDto>> UpdateEstadoAsync(int id, PlanillaEstadoDto dto);
        Task<ResponseDTO<PlanillaDto>> GenerarPlanillaAsync(PlanillaGenerarDto dto);
    }
}
