using System;
using System.Collections.Generic;
using System.Text;

namespace SportBook.Core.DTOs
{
    public class ReporteClientesFrecuentesDto
    {
        public string Nombre { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public long CantidadReservas { get; set; }

        public DateTime UltimaFechaReserva { get; set; }
    }
}
