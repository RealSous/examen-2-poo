using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Examen2.Constants;
using Examen2.Database;
using Examen2.Dtos.Common;
using Examen2.Dtos.DetallesPlanilla;
using Examen2.Entities;

namespace Examen2.Services.DetallesPlanilla
{
    public class DetallePlanillaService : IDetallePlanillaService
    {
        private readonly Examen2DbContext _database;

        public DetallePlanillaService(Examen2DbContext database)
        {
            _database = database;
        }

        // Obtener un detalle por id
        public async Task<ResponseDTO<DetallePlanillaDto>> GetOneByIdAsync(int id)
        {
            var detalle = await _database.DetallePlanillas.FirstOrDefaultAsync(d => d.Id == id);

            if (detalle is null)
            {
                return new ResponseDTO<DetallePlanillaDto>
                {
                    StatusCode = 404,
                    Message = HttpMessageResponse.REGISTER_NOT_FOUND,
                    Status = false,
                };
            }

            return new ResponseDTO<DetallePlanillaDto>
            {
                StatusCode = 200,
                Message = HttpMessageResponse.REGISTER_FOUND,
                Status = true,
                Data = new DetallePlanillaDto
                {
                    Id = detalle.Id,
                    PlanillaId = detalle.PlanillaId,
                    EmpleadoId = detalle.EmpleadoId,
                    SalarioBase = detalle.SalarioBase,
                    HorasExtra = detalle.HorasExtra,
                    MontoHorasExtra = detalle.MontoHorasExtra,
                    Bonificaciones = detalle.Bonificaciones,
                    Deducciones = detalle.Deducciones,
                    SalarioNeto = detalle.SalarioNeto,
                    Comentarios = detalle.Comentarios
                }
            };
        }

        // Obtener todos los detalles de una planilla
        public async Task<ResponseDTO<List<DetallePlanillaDto>>> GetByPlanillaIdAsync(int planillaId)
        {
            var detalles = await _database.DetallePlanillas
                .Where(d => d.PlanillaId == planillaId)
                .ToListAsync();

            var detallesDto = new List<DetallePlanillaDto>();
            foreach (var d in detalles)
            {
                detallesDto.Add(new DetallePlanillaDto
                {
                    Id = d.Id,
                    PlanillaId = d.PlanillaId,
                    EmpleadoId = d.EmpleadoId,
                    SalarioBase = d.SalarioBase,
                    HorasExtra = d.HorasExtra,
                    MontoHorasExtra = d.MontoHorasExtra,
                    Bonificaciones = d.Bonificaciones,
                    Deducciones = d.Deducciones,
                    SalarioNeto = d.SalarioNeto,
                    Comentarios = d.Comentarios
                });
            }

            return new ResponseDTO<List<DetallePlanillaDto>>
            {
                StatusCode = 200,
                Message = HttpMessageResponse.REGISTER_FOUND,
                Status = true,
                Data = detallesDto
            };
        }

        // Obtener todos los detalles de un empleado
        public async Task<ResponseDTO<List<DetallePlanillaDto>>> GetByEmpleadoIdAsync(int empleadoId)
        {
            var detalles = await _database.DetallePlanillas
                .Where(d => d.EmpleadoId == empleadoId)
                .ToListAsync();

            var detallesDto = new List<DetallePlanillaDto>();
            foreach (var d in detalles)
            {
                detallesDto.Add(new DetallePlanillaDto
                {
                    Id = d.Id,
                    PlanillaId = d.PlanillaId,
                    EmpleadoId = d.EmpleadoId,
                    SalarioBase = d.SalarioBase,
                    HorasExtra = d.HorasExtra,
                    MontoHorasExtra = d.MontoHorasExtra,
                    Bonificaciones = d.Bonificaciones,
                    Deducciones = d.Deducciones,
                    SalarioNeto = d.SalarioNeto,
                    Comentarios = d.Comentarios
                });
            }

            return new ResponseDTO<List<DetallePlanillaDto>>
            {
                StatusCode = 200,
                Message = HttpMessageResponse.REGISTER_FOUND,
                Status = true,
                Data = detallesDto
            };
        }

        // Crear un nuevo detalle
        public async Task<ResponseDTO<DetallePlanillaDto>> CreateAsync(DetallePlanillaCreateDto dto)
        {
            if (dto.SalarioBase < 0 || dto.HorasExtra < 0 || dto.MontoHorasExtra < 0 || dto.Bonificaciones < 0 || dto.Deducciones < 0)
            {
                return new ResponseDTO<DetallePlanillaDto>
                {
                    StatusCode = 400,
                    Message = "Los montos de salario, horas extra, bonificaciones y deducciones deben ser positivos.",
                    Status = false,
                };
            }

            // Calcular automaticamente el salario neto
            dto.SalarioNeto = dto.SalarioBase + dto.MontoHorasExtra + dto.Bonificaciones - dto.Deducciones;

            var detalle = new EntityDetallePlanilla
            {
                PlanillaId = dto.PlanillaId,
                EmpleadoId = dto.EmpleadoId,
                SalarioBase = dto.SalarioBase,
                HorasExtra = dto.HorasExtra,
                MontoHorasExtra = dto.MontoHorasExtra,
                Bonificaciones = dto.Bonificaciones,
                Deducciones = dto.Deducciones,
                SalarioNeto = dto.SalarioNeto,
                Comentarios = dto.Comentarios
            };

            _database.DetallePlanillas.Add(detalle);
            await _database.SaveChangesAsync();

            return new ResponseDTO<DetallePlanillaDto>
            {
                StatusCode = 201,
                Message = HttpMessageResponse.REGISTER_CREATED,
                Status = true,
                Data = new DetallePlanillaDto
                {
                    Id = detalle.Id,
                    PlanillaId = detalle.PlanillaId,
                    EmpleadoId = detalle.EmpleadoId,
                    SalarioBase = detalle.SalarioBase,
                    HorasExtra = detalle.HorasExtra,
                    MontoHorasExtra = detalle.MontoHorasExtra,
                    Bonificaciones = detalle.Bonificaciones,
                    Deducciones = detalle.Deducciones,
                    SalarioNeto = detalle.SalarioNeto,
                    Comentarios = detalle.Comentarios
                }
            };
        }

        // Editar un detalle
        public async Task<ResponseDTO<DetallePlanillaDto>> UpdateAsync(int id, DetallePlanillaCreateDto dto)
        {
            var detalle = await _database.DetallePlanillas.FirstOrDefaultAsync(d => d.Id == id);

            if (detalle is null)
            {
                return new ResponseDTO<DetallePlanillaDto>
                {
                    StatusCode = 404,
                    Message = HttpMessageResponse.REGISTER_NOT_FOUND,
                    Status = false,
                };
            }

            if (dto.SalarioBase < 0 || dto.HorasExtra < 0 || dto.MontoHorasExtra < 0 || dto.Bonificaciones < 0 || dto.Deducciones < 0)
            {
                return new ResponseDTO<DetallePlanillaDto>
                {
                    StatusCode = 400,
                    Message = "Los montos de salario, horas extra, bonificaciones y deducciones deben ser positivos.",
                    Status = false,
                };
            }

            // Calcular automaticamente el salario neto
            dto.SalarioNeto = dto.SalarioBase + dto.MontoHorasExtra + dto.Bonificaciones - dto.Deducciones;

            detalle.PlanillaId = dto.PlanillaId;
            detalle.EmpleadoId = dto.EmpleadoId;
            detalle.SalarioBase = dto.SalarioBase;
            detalle.HorasExtra = dto.HorasExtra;
            detalle.MontoHorasExtra = dto.MontoHorasExtra;
            detalle.Bonificaciones = dto.Bonificaciones;
            detalle.Deducciones = dto.Deducciones;
            detalle.SalarioNeto = dto.SalarioNeto;
            detalle.Comentarios = dto.Comentarios;

            _database.DetallePlanillas.Update(detalle);
            await _database.SaveChangesAsync();

            return new ResponseDTO<DetallePlanillaDto>
            {
                StatusCode = 200,
                Message = HttpMessageResponse.REGISTER_UPDATED,
                Status = true,
                Data = new DetallePlanillaDto
                {
                    Id = detalle.Id,
                    PlanillaId = detalle.PlanillaId,
                    EmpleadoId = detalle.EmpleadoId,
                    SalarioBase = detalle.SalarioBase,
                    HorasExtra = detalle.HorasExtra,
                    MontoHorasExtra = detalle.MontoHorasExtra,
                    Bonificaciones = detalle.Bonificaciones,
                    Deducciones = detalle.Deducciones,
                    SalarioNeto = detalle.SalarioNeto,
                    Comentarios = detalle.Comentarios
                }
            };
        }

        // Eliminar un detalle (fisico, ya que no tiene Activo)
        public async Task<ResponseDTO<DetallePlanillaDto>> DeleteAsync(int id)
        {
            var detalle = await _database.DetallePlanillas.FirstOrDefaultAsync(d => d.Id == id);

            if (detalle is null)
            {
                return new ResponseDTO<DetallePlanillaDto>
                {
                    StatusCode = 404,
                    Message = HttpMessageResponse.REGISTER_NOT_FOUND,
                    Status = false,
                };
            }

            _database.DetallePlanillas.Remove(detalle);
            await _database.SaveChangesAsync();

            return new ResponseDTO<DetallePlanillaDto>
            {
                StatusCode = 200,
                Message = HttpMessageResponse.REGISTER_DELETED,
                Status = true,
            };
        }
    }
}
