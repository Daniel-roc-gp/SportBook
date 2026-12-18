using System;
using System.Collections.Generic;
using System.Text;

namespace SportBook.Core.DTOs
{
    public class CrearBloqueoCanchaDto
    {
        public long IdCancha { get; set; }
        public long IdHorario { get; set; }
        public DateOnly Fecha { get; set; }
        public string Motivo { get; set; } = string.Empty;
    }
}