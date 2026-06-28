using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CopaApi.Models;
using CopaHAS.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CopaApi.DTO
{
    public class JogoDTO
    {
        public int IdJogo { get; set; }
        public DateTime DataHora { get; set; }
        public string Estadio { get; set; }
        public string Cidade { get; set; }
        public string SelecaoMandante { get; set; } = null!;
        public int GolsMandante { get; set; }
        public int GolsDecisaoPenaltisMandante { get; set; }
        public string TecnicoMandante { get; set; } = string.Empty;
        public string SelecaoVisitante { get; set; } = null!;
        public int GolsVisitante { get; set; }
        public int GolsDecisaoPenaltisVisitante { get; set; }
        public string TecnicoVisitante { get; set; } = string.Empty;
    }
}