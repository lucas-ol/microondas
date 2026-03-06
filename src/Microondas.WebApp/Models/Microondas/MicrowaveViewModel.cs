using System.ComponentModel.DataAnnotations;

namespace Microondas.WebApp.Models.Microondas
{
    public class MicrowaveViewModel
    {
        [Required(ErrorMessage = "Informe o tempo.")]
        [Range(1, 9999, ErrorMessage = "Tempo deve ser maior que 0.")]
        public float TempoInput { get; set; }  

        [Required(ErrorMessage = "Informe a potência.")]
        [Range(1, 10, ErrorMessage = "Potência deve ser entre 1 e 10.")]
        public int PotenciaInput { get; set; }

        public string Acao { get; set; } = string.Empty;

        public string CampoFocado { get; set; } = "tempo";

        public int TempoRestante { get; set; }

        public int PotenciaAtual { get; set; } = 10;

        public bool EmAquecimento { get; set; }

        public bool Pausado { get; set; }

        public string Mensagem { get; set; } = string.Empty;
    }
}
