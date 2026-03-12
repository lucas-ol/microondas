using Microondas.WebApp.Models;
using Microondas.WebApp.Models.Microondas;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Microondas.WebApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View(new MicrowaveViewModel());
        }
        public IActionResult Privacy()
        {
            return View();
        }
        private void LimparModelo(MicrowaveViewModel model)
        {
            model.TempoInput = string.Empty;
            model.PotenciaInput = string.Empty;
            model.TempoRestante = 0;
            model.PotenciaAtual = 10;
            model.EmAquecimento = false;
            model.Pausado = false;
        }
        [HttpPost]
        public IActionResult Microwave([FromBody] MicrowaveViewModel model)
        {
            // Limpa a mensagem anterior
            model.Mensagem = string.Empty;

            try
            {
                if (model.Acao == "PausarCancelar")
                {
                    if (model.EmAquecimento && !model.Pausado)
                    {
                        model.Pausado = true;
                        model.Mensagem = "Aquecimento pausado.";
                    }
                    else if (model.EmAquecimento && model.Pausado)
                    {
                        LimparModelo(model);
                        model.Mensagem = "Aquecimento cancelado.";
                    }
                    else
                    {
                        LimparModelo(model);
                        model.Mensagem = "Informações limpas.";
                    }
                }
                else if (model.Acao == "Iniciar")
                {
                    if (model.EmAquecimento && !model.Pausado)
                    {
                        model.TempoRestante += 30;
                        model.Mensagem = "Tempo acrescido em 30 segundos.";
                    }
                    else if (model.EmAquecimento && model.Pausado)
                    {
                        model.Pausado = false;
                        model.Mensagem = "Aquecimento retomado.";
                    }
                    else
                    {
                        // Regra de Início Rápido
                        if (string.IsNullOrWhiteSpace(model.TempoInput) && string.IsNullOrWhiteSpace(model.PotenciaInput))
                        {
                            model.TempoRestante = 30;
                            model.PotenciaAtual = 10;
                            model.EmAquecimento = true;
                            model.Pausado = false;
                            model.Mensagem = "Início Rápido acionado.";
                        }
                        else
                        {
                            // Validação de Tempo
                            if (!int.TryParse(model.TempoInput, out int tempo) || tempo < 1 || tempo > 120)
                            {
                                model.Mensagem = "Tempo inválido. Informe um tempo entre 1s e 120s.";
                                return Json(model);
                            }

                            // Validação de Potência
                            int potencia = 10; // Padrão
                            if (!string.IsNullOrWhiteSpace(model.PotenciaInput))
                            {
                                if (!int.TryParse(model.PotenciaInput, out potencia) || potencia < 1 || potencia > 10)
                                {
                                    model.Mensagem = "Potência inválida. Informe um valor entre 1 e 10.";
                                    return Json(model);
                                }
                            }

                            model.TempoRestante = tempo;
                            model.PotenciaAtual = potencia;
                            model.EmAquecimento = true;
                            model.Pausado = false;

                            // Atualiza os inputs na tela
                            model.TempoInput = tempo.ToString();
                            model.PotenciaInput = potencia.ToString();
                        }
                    }
                }
            }
            catch (System.Exception ex)
            {
                model.Mensagem = "Erro: " + ex.Message;
            }

            // Retorna a ViewModel atualizada no formato JSON
            return Json(model);
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
