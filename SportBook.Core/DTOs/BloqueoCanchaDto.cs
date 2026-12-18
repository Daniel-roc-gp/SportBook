using System;
using System.Collections.Generic;
using System.Text;

namespace SportBook.Core.DTOs
{
    public class BloqueoCanchaDto
    {
        public long IdBloqueo { get; set; }
        public long IdCancha { get; set; }
        public string NombreCancha { get; set; } = string.Empty;
        public long IdHorario { get; set; }
        public string HoraInicio { get; set; } = string.Empty;
        public string HoraFin { get; set; } = string.Empty;
        public DateOnly Fecha { get; set; }
        public string Motivo { get; set; } = string.Empty;
    }
}
