using System.ComponentModel.DataAnnotations;

namespace Microondas.WebApp.Models.Microondas
{
    public class MicrowaveViewModel : IValidatableObject
    {
        [Required(ErrorMessage = "Informe o tempo.")]
        [Range(1, 9999, ErrorMessage = "Tempo deve ser maior que 0.")]
        public string TempoInput { get; set; }

        [Required(ErrorMessage = "Informe a potência.")]
        [Range(1, 10, ErrorMessage = "Potência deve ser entre 1 e 10.")]
        public string PotenciaInput { get; set; } = string.Empty;

        public string Acao { get; set; } = string.Empty;

        public string CampoFocado { get; set; } = "tempo";

        public int TempoRestante { get; set; }

        public int PotenciaAtual { get; set; } = 10;

        public bool EmAquecimento { get; set; }

        public bool Pausado { get; set; }

        public string Mensagem { get; set; } = string.Empty; public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            bool isInicioRapido = string.IsNullOrWhiteSpace(TempoInput) && string.IsNullOrWhiteSpace(PotenciaInput);

            if (Acao == "Iniciar" && !isInicioRapido)
            {
                if (string.IsNullOrWhiteSpace(TempoInput))
                {
                    yield return new ValidationResult("O tempo deve ser informado.", new[] { nameof(TempoInput) });
                }
                else if (int.TryParse(TempoInput, out int tempo))
                {
                    if (tempo < 1 || tempo > 120)
                    {
                        yield return new ValidationResult(" Informe um tempo válido, entre 1 segundo e 2 minutos (120s).", [nameof(TempoInput)]);
                    }
                }
                else
                {
                    yield return new ValidationResult("Formato de tempo inválido.", [nameof(TempoInput)]);
                }

                if (!string.IsNullOrWhiteSpace(PotenciaInput))
                {
                    if (int.TryParse(PotenciaInput, out int potencia))
                    {
                        if (potencia < 1 || potencia > 10)
                        {
                            yield return new ValidationResult("Potência inválida. Informe um valor entre 1 e 10.", [nameof(PotenciaInput)]);
                        }
                    }
                    else
                    {
                        yield return new ValidationResult("Formato de potência inválido.", [nameof(PotenciaInput)]);
                    }
                }
            }
        }

    }
}
