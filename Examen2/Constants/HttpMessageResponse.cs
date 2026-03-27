using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Examen2.Constants
{
    public static class HttpMessageResponse
    {
        public const string REGISTER_NOT_FOUND = "Registro no encontrado";
        public const string REGISTER_FOUND = "Registro encontrado";
        public const string REGISTER_CREATED = "Registro creado correctamente";
        public const string REGISTER_UPDATED = "Registro actualizado correctamente";
        public const string REGISTER_DELETED = "Registro eliminado correctamente";
        public const string REGISTER_ALREADY_EXISTS = "El registro ya existe";
        public const string ERROR = "Error inesperado";
    }
}
