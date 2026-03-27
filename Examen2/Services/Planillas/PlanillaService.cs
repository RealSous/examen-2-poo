using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Examen2.Constants;
using Examen2.Database;
using Examen2.Dtos.Common;
using Examen2.Dtos.Planillas;
using Examen2.Entities;

namespace Examen2.Services.Planillas
{
    public class PlanillaService : IPlanillaService
    {
        private readonly Examen2DbContext _database;
        public PlanillaService(Examen2DbContext database)
        {
            _database = database;
        }

        // Obtener todas las planillas
        public async Task<ResponseDTO<List<PlanillaDto>>> GetAllAsync()
        {
            var planillas = await _database.Planillas.ToListAsync();

            var planillasDto = new List<PlanillaDto>();
            foreach (var p in planillas)
            {
                planillasDto.Add(new PlanillaDto
                {
                    Id = p.Id,
                    Periodo = p.Periodo,
                    FechaCreacion = p.FechaCreacion,
                    FechaPago = p.FechaPago,
                    Estado = p.Estado
                });
            }

            return new ResponseDTO<List<PlanillaDto>>
            {
                StatusCode = 200,
                Message = HttpMessageResponse.REGISTER_FOUND,
                Status = true,
                Data = planillasDto
            };
        }

        // Buscar planilla por id
        public async Task<ResponseDTO<PlanillaDto>> GetOneByIdAsync(int id)
        {
            var planilla = await _database.Planillas.FirstOrDefaultAsync(p => p.Id == id);

            if (planilla is null)
            {
                return new ResponseDTO<PlanillaDto>
                {
                    StatusCode = 404,
                    Message = HttpMessageResponse.REGISTER_NOT_FOUND,
                    Status = false,
                };
            }

            return new ResponseDTO<PlanillaDto>
            {
                StatusCode = 200,
                Message = HttpMessageResponse.REGISTER_FOUND,
                Status = true,
                Data = new PlanillaDto
                {
                    Id = planilla.Id,
                    Periodo = planilla.Periodo,
                    FechaCreacion = planilla.FechaCreacion,
                    FechaPago = planilla.FechaPago,
                    Estado = planilla.Estado
                }
            };
        }

        // Crear una nueva planilla
        public async Task<ResponseDTO<PlanillaDto>> CreateAsync(PlanillaCreateDto dto)
        {
            var existe = await _database.Planillas.AnyAsync(p => p.Periodo == dto.Periodo);
            if (existe)
            {
                return new ResponseDTO<PlanillaDto>
                {
                    StatusCode = 400,
                    Message = "Ya existe una planilla con este periodo.",
                    Status = false,
                };
            }

            var planilla = new EntityPlanilla
            {
                Periodo = dto.Periodo,
                FechaCreacion = dto.FechaCreacion,
                FechaPago = dto.FechaPago,
                Estado = dto.Estado
            };

            _database.Planillas.Add(planilla);
            await _database.SaveChangesAsync();

            return new ResponseDTO<PlanillaDto>
            {
                StatusCode = 201,
                Message = HttpMessageResponse.REGISTER_CREATED,
                Status = true,
                Data = new PlanillaDto
                {
                    Id = planilla.Id,
                    Periodo = planilla.Periodo,
                    FechaCreacion = planilla.FechaCreacion,
                    FechaPago = planilla.FechaPago,
                    Estado = planilla.Estado
                }
            };
        }

        // Editar una planilla
        public async Task<ResponseDTO<PlanillaDto>> UpdateAsync(int id, PlanillaCreateDto dto)
        {
            var planilla = await _database.Planillas.FirstOrDefaultAsync(p => p.Id == id);

            if (planilla is null)
            {
                return new ResponseDTO<PlanillaDto>
                {
                    StatusCode = 404,
                    Message = HttpMessageResponse.REGISTER_NOT_FOUND,
                    Status = false,
                };
            }

            var existe = await _database.Planillas.AnyAsync(p => p.Periodo == dto.Periodo && p.Id != id);
            if (existe)
            {
                return new ResponseDTO<PlanillaDto>
                {
                    StatusCode = 400,
                    Message = "Ya existe otra planilla con este periodo.",
                    Status = false,
                };
            }

            planilla.Periodo = dto.Periodo;
            planilla.FechaCreacion = dto.FechaCreacion;
            planilla.FechaPago = dto.FechaPago;
            planilla.Estado = dto.Estado;

            _database.Planillas.Update(planilla);
            await _database.SaveChangesAsync();

            return new ResponseDTO<PlanillaDto>
            {
                StatusCode = 200,
                Message = HttpMessageResponse.REGISTER_UPDATED,
                Status = true,
                Data = new PlanillaDto
                {
                    Id = planilla.Id,
                    Periodo = planilla.Periodo,
                    FechaCreacion = planilla.FechaCreacion,
                    FechaPago = planilla.FechaPago,
                    Estado = planilla.Estado
                }
            };
        }

        // Eliminar una planilla
        public async Task<ResponseDTO<PlanillaDto>> DeleteAsync(int id)
        {
            var planilla = await _database.Planillas.FirstOrDefaultAsync(p => p.Id == id);

            if (planilla is null)
            {
                return new ResponseDTO<PlanillaDto>
                {
                    StatusCode = 404,
                    Message = HttpMessageResponse.REGISTER_NOT_FOUND,
                    Status = false,
                };
            }

            if (planilla.Estado == "Pagada")
            {
                return new ResponseDTO<PlanillaDto>
                {
                    StatusCode = 400,
                    Message = "No se puede eliminar una planilla con estado Pagada.",
                    Status = false,
                };
            }

            _database.Planillas.Remove(planilla);
            await _database.SaveChangesAsync();

            return new ResponseDTO<PlanillaDto>
            {
                StatusCode = 200,
                Message = HttpMessageResponse.REGISTER_DELETED,
                Status = true,
            };
        }

        // Buscar planillas por periodo
        public async Task<ResponseDTO<List<PlanillaDto>>> GetByPeriodoAsync(string periodo)
        {
            var planillas = await _database.Planillas
                .Where(p => p.Periodo == periodo)
                .ToListAsync();

            var planillasDto = new List<PlanillaDto>();
            foreach (var p in planillas)
            {
                planillasDto.Add(new PlanillaDto
                {
                    Id = p.Id,
                    Periodo = p.Periodo,
                    FechaCreacion = p.FechaCreacion,
                    FechaPago = p.FechaPago,
                    Estado = p.Estado
                });
            }

            return new ResponseDTO<List<PlanillaDto>>
            {
                StatusCode = 200,
                Message = HttpMessageResponse.REGISTER_FOUND,
                Status = true,
                Data = planillasDto
            };
        }

        // Cambiar el estado de una planilla
        public async Task<ResponseDTO<PlanillaDto>> UpdateEstadoAsync(int id, PlanillaEstadoDto dto)
        {
            var planilla = await _database.Planillas.FirstOrDefaultAsync(p => p.Id == id);

            if (planilla is null)
            {
                return new ResponseDTO<PlanillaDto>
                {
                    StatusCode = 404,
                    Message = HttpMessageResponse.REGISTER_NOT_FOUND,
                    Status = false,
                };
            }

            planilla.Estado = dto.Estado;
            _database.Planillas.Update(planilla);
            await _database.SaveChangesAsync();

            return new ResponseDTO<PlanillaDto>
            {
                StatusCode = 200,
                Message = HttpMessageResponse.REGISTER_UPDATED,
                Status = true,
                Data = new PlanillaDto
                {
                    Id = planilla.Id,
                    Periodo = planilla.Periodo,
                    FechaCreacion = planilla.FechaCreacion,
                    FechaPago = planilla.FechaPago,
                    Estado = planilla.Estado
                }
            };
        }

        // Generar planilla automaticamente para empleados activos
        public async Task<ResponseDTO<PlanillaDto>> GenerarPlanillaAsync(PlanillaGenerarDto dto)
        {
            // Validar si ya existe una planilla para ese periodo
            var existe = await _database.Planillas.AnyAsync(p => p.Periodo == dto.Periodo);
            if (existe)
            {
                return new ResponseDTO<PlanillaDto>
                {
                    StatusCode = 400,
                    Message = "Ya existe una planilla generada para este periodo.",
                    Status = false,
                };
            }

            // Obtener empleados activos
            var empleadosActivos = await _database.Empleados
                .Where(e => e.Activo == true)
                .ToListAsync();

            if (!empleadosActivos.Any())
            {
                return new ResponseDTO<PlanillaDto>
                {
                    StatusCode = 404,
                    Message = "No hay empleados activos para generar la planilla.",
                    Status = false,
                };
            }

            // Crear la planilla
            var planilla = new EntityPlanilla
            {
                Periodo = dto.Periodo,
                FechaCreacion = DateTime.Now,
                FechaPago = dto.FechaPago,
                Estado = "Pendiente"
            };

            _database.Planillas.Add(planilla);
            await _database.SaveChangesAsync(); // Guardamos para obtener el Id de la planilla

            // Crear los detalles para cada empleado
            var detalles = new List<EntityDetallePlanilla>();
            foreach (var empleado in empleadosActivos)
            {
                detalles.Add(new EntityDetallePlanilla
                {
                    PlanillaId = planilla.Id,
                    EmpleadoId = empleado.Id,
                    SalarioBase = empleado.SalarioBase,
                    HorasExtra = 0,
                    MontoHorasExtra = 0,
                    Bonificaciones = 0,
                    Deducciones = 0,
                    SalarioNeto = empleado.SalarioBase, // Inicialmente neto = base
                    Comentarios = "Generado automaticamente"
                });
            }

            _database.DetallePlanillas.AddRange(detalles);
            await _database.SaveChangesAsync();

            return new ResponseDTO<PlanillaDto>
            {
                StatusCode = 201,
                Message = HttpMessageResponse.REGISTER_CREATED,
                Status = true,
                Data = new PlanillaDto
                {
                    Id = planilla.Id,
                    Periodo = planilla.Periodo,
                    FechaCreacion = planilla.FechaCreacion,
                    FechaPago = planilla.FechaPago,
                    Estado = planilla.Estado
                }
            };
        }
    }
}
