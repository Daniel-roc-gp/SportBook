using System;
using System.Collections.Generic;
using System.Text;

namespace SportBook.Core.Entities
{
    public class BloqueoCancha : BaseEntity
    {
        public long IdBloqueo { get; set; }
        public long IdCancha { get; set; }
        public long IdHorario { get; set; }
        public DateOnly Fecha { get; set; }
        public string Motivo { get; set; } = null!;
    }
}
