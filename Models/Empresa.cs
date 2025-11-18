using System.ComponentModel.DataAnnotations.Schema;

namespace MVCNDD.Models
{
    public class Empresa
    {
        public int Id { get; set; }

        public string RazaoSocial { get; set; }

        public string CNPJ { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal ISS { get; set; }

        public string RamoAtuacao { get; set; }
    }

}