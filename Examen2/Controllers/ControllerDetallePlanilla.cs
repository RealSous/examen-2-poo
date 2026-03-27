using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Examen2.Dtos.DetallesPlanilla;
using Examen2.Services.DetallesPlanilla;

namespace Examen2.Controllers
{
    [Route("api/detallesplanilla")]
    [ApiController]
    public class DetallePlanillaController : ControllerBase
    {
        private readonly IDetallePlanillaService _detallePlanillaService;
        
        public DetallePlanillaController(IDetallePlanillaService detallePlanillaService)
        {
            _detallePlanillaService = detallePlanillaService;
        }

        [HttpGet("planilla/{planillaId}")]
        public async Task<ActionResult> GetByPlanillaId(int planillaId)
        {
            var result = await _detallePlanillaService.GetByPlanillaIdAsync(planillaId);

            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetOne(int id)
        {
            var result = await _detallePlanillaService.GetOneByIdAsync(id);

            return StatusCode(result.StatusCode, result);
        }

        [HttpPost]
        public async Task<ActionResult> Create(DetallePlanillaCreateDto dto)
        {
            var result = await _detallePlanillaService.CreateAsync(dto);

            return StatusCode(result.StatusCode, result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, DetallePlanillaCreateDto dto)
        {
            var result = await _detallePlanillaService.UpdateAsync(id, dto);

            return StatusCode(result.StatusCode, result);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _detallePlanillaService.DeleteAsync(id);

            return StatusCode(result.StatusCode, result);
        }

        [HttpGet("empleado/{empleadoId}")]
        public async Task<ActionResult> GetByEmpleadoId(int empleadoId)
        {
            var result = await _detallePlanillaService.GetByEmpleadoIdAsync(empleadoId);

            return StatusCode(result.StatusCode, result);
        }
    }
}
