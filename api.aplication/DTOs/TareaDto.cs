using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace api.application.DTOs
{
    public class TareaDto
    {
        public long Id { get; set; }
        public string? NombreTareas { get; set; }
        public bool EstatusTarea { get; set; }

        public DateTime? FechaCreacion { get; set; }
     
        public DateTime? FechaActualizacion { get; set; }


    }
}
