using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Examen2.Constants;
using Examen2.Database;
using Examen2.Dtos.Common;
using Examen2.Dtos.Empleados;
using Examen2.Entities;

namespace Examen2.Services.Empleados
{
    public class EmpleadoService : IEmpleadoService
    {
        private readonly Examen2DbContext _database;
        public EmpleadoService(Examen2DbContext database)
        {
            _database = database;
        }

        // Obtener todos los empleados
        public async Task<ResponseDTO<List<EmpleadoDto>>> GetAllAsync()
        {
            var empleados = await _database.Empleados.ToListAsync();

            var empleadosDto = new List<EmpleadoDto>();
            foreach (var emp in empleados)
            {
                empleadosDto.Add(new EmpleadoDto
                {
                    Id = emp.Id,
                    Nombre = emp.Nombre,
                    Apellido = emp.Apellido,
                    Documento = emp.Documento,
                    FechaContratacion = emp.FechaContratacion,
                    Departamento = emp.Departamento,
                    PuestoTrabajo = emp.PuestoTrabajo,
                    SalarioBase = emp.SalarioBase,
                    Activo = emp.Activo
                });
            }

            return new ResponseDTO<List<EmpleadoDto>>
            {
                StatusCode = 200,
                Message = HttpMessageResponse.REGISTER_FOUND,
                Status = true,
                Data = empleadosDto
            };
        }

        // Buscar un empleado por id
        public async Task<ResponseDTO<EmpleadoDto>> GetOneByIdAsync(int id)
        {
            var empleado = await _database.Empleados.FirstOrDefaultAsync(e => e.Id == id);

            if (empleado is null)
            {
                return new ResponseDTO<EmpleadoDto>
                {
                    StatusCode = 404,
                    Message = HttpMessageResponse.REGISTER_NOT_FOUND,
                    Status = false,
                };
            }

            return new ResponseDTO<EmpleadoDto>
            {
                StatusCode = 200,
                Message = HttpMessageResponse.REGISTER_FOUND,
                Status = true,
                Data = new EmpleadoDto
                {
                    Id = empleado.Id,
                    Nombre = empleado.Nombre,
                    Apellido = empleado.Apellido,
                    Documento = empleado.Documento,
                    FechaContratacion = empleado.FechaContratacion,
                    Departamento = empleado.Departamento,
                    PuestoTrabajo = empleado.PuestoTrabajo,
                    SalarioBase = empleado.SalarioBase,
                    Activo = empleado.Activo
                }
            };
        }

        // Crear un nuevo empleado
        public async Task<ResponseDTO<EmpleadoDto>> CreateAsync(EmpleadoCreateDto dto)
        {
            // Verificamos que no exista un empleado con el mismo documento
            var existe = await _database.Empleados.AnyAsync(e => e.Documento == dto.Documento);

            if (existe)
            {
                return new ResponseDTO<EmpleadoDto>
                {
                    StatusCode = 400,
                    Message = HttpMessageResponse.REGISTER_ALREADY_EXISTS,
                    Status = false,
                };
            }

            var empleado = new EmpleadoEntity
            {
                Nombre = dto.Nombre,
                Apellido = dto.Apellido,
                Documento = dto.Documento,
                FechaContratacion = dto.FechaContratacion,
                Departamento = dto.Departamento,
                PuestoTrabajo = dto.PuestoTrabajo,
                SalarioBase = dto.SalarioBase,
                Activo = dto.Activo
            };

            _database.Empleados.Add(empleado);
            await _database.SaveChangesAsync();

            return new ResponseDTO<EmpleadoDto>
            {
                StatusCode = 201,
                Message = HttpMessageResponse.REGISTER_CREATED,
                Status = true,
                Data = new EmpleadoDto
                {
                    Id = empleado.Id,
                    Nombre = empleado.Nombre,
                    Apellido = empleado.Apellido,
                    Documento = empleado.Documento,
                    FechaContratacion = empleado.FechaContratacion,
                    Departamento = empleado.Departamento,
                    PuestoTrabajo = empleado.PuestoTrabajo,
                    SalarioBase = empleado.SalarioBase,
                    Activo = empleado.Activo
                }
            };
        }

        // Editar un empleado
        public async Task<ResponseDTO<EmpleadoDto>> UpdateAsync(int id, EmpleadoCreateDto dto)
        {
            var empleado = await _database.Empleados.FirstOrDefaultAsync(e => e.Id == id);

            if (empleado is null)
            {
                return new ResponseDTO<EmpleadoDto>
                {
                    StatusCode = 404,
                    Message = HttpMessageResponse.REGISTER_NOT_FOUND,
                    Status = false,
                };
            }

            var existe = await _database.Empleados.AnyAsync(e => e.Documento == dto.Documento && e.Id != id);
            if (existe)
            {
                return new ResponseDTO<EmpleadoDto>
                {
                    StatusCode = 400,
                    Message = "Ya existe otro empleado con este documento.",
                    Status = false,
                };
            }

            empleado.Nombre = dto.Nombre;
            empleado.Apellido = dto.Apellido;
            empleado.Documento = dto.Documento;
            empleado.FechaContratacion = dto.FechaContratacion;
            empleado.Departamento = dto.Departamento;
            empleado.PuestoTrabajo = dto.PuestoTrabajo;
            empleado.SalarioBase = dto.SalarioBase;
            empleado.Activo = dto.Activo;

            _database.Empleados.Update(empleado);
            await _database.SaveChangesAsync();

            return new ResponseDTO<EmpleadoDto>
            {
                StatusCode = 200,
                Message = HttpMessageResponse.REGISTER_UPDATED,
                Status = true,
                Data = new EmpleadoDto
                {
                    Id = empleado.Id,
                    Nombre = empleado.Nombre,
                    Apellido = empleado.Apellido,
                    Documento = empleado.Documento,
                    FechaContratacion = empleado.FechaContratacion,
                    Departamento = empleado.Departamento,
                    PuestoTrabajo = empleado.PuestoTrabajo,
                    SalarioBase = empleado.SalarioBase,
                    Activo = empleado.Activo
                }
            };
        }

        // Eliminar un empleado (baja logica)
        public async Task<ResponseDTO<EmpleadoDto>> DeleteAsync(int id)
        {
            var empleado = await _database.Empleados.FirstOrDefaultAsync(e => e.Id == id);

            if (empleado is null)
            {
                return new ResponseDTO<EmpleadoDto>
                {
                    StatusCode = 404,
                    Message = HttpMessageResponse.REGISTER_NOT_FOUND,
                    Status = false,
                };
            }

            // En vez de eliminar, cambiamos el estado a inactivo
            empleado.Activo = false;
            _database.Empleados.Update(empleado);
            await _database.SaveChangesAsync();

            return new ResponseDTO<EmpleadoDto>
            {
                StatusCode = 200,
                Message = HttpMessageResponse.REGISTER_DELETED,
                Status = true,
            };
        }

        // Obtener solo empleados activos
        public async Task<ResponseDTO<List<EmpleadoDto>>> GetActivosAsync()
        {
            var empleados = await _database.Empleados.Where(e => e.Activo == true).ToListAsync();

            var empleadosDto = new List<EmpleadoDto>();
            foreach (var emp in empleados)
            {
                empleadosDto.Add(new EmpleadoDto
                {
                    Id = emp.Id,
                    Nombre = emp.Nombre,
                    Apellido = emp.Apellido,
                    Documento = emp.Documento,
                    FechaContratacion = emp.FechaContratacion,
                    Departamento = emp.Departamento,
                    PuestoTrabajo = emp.PuestoTrabajo,
                    SalarioBase = emp.SalarioBase,
                    Activo = emp.Activo
                });
            }

            return new ResponseDTO<List<EmpleadoDto>>
            {
                StatusCode = 200,
                Message = HttpMessageResponse.REGISTER_FOUND,
                Status = true,
                Data = empleadosDto
            };
        }
    }
}
