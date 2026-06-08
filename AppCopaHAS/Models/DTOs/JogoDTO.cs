using System;
using System.Collections.Generic;
using System.Text;

namespace AppCopaHAS.Models.DTOs
{
    public class JogoDTO
    {
        public int IdJogo { get; set; }
        // 0 references
        public DateTime DataHora { get; set; }
        // 0 references
        public string Estadio { get; set; } = null!;
        // 0 references
        public string Cidade { get; set; } = null!;
        // 0 references
        public string SelecaoMandante { get; set; } = null!;
        // 0 references
        public int GolsMandante { get; set; }
        // 0 references
        public int GolsDecisaoPenaltisMandante { get; set; }
        // 0 references
        public string TecnicoMandante { get; set; } = string.Empty;
        // 0 references
        public string SelecaoVisitante { get; set; } = null!;
        // 0 references
        public int GolsVisitante { get; set; }
        // 0 references
        public int GolsDecisaoPenaltisVisitante { get; set; }
        // 0 references
        public string TecnicoVisitante { get; set; } = string.Empty;
    }
}
