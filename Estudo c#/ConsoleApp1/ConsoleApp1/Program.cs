using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
          

            var chamadosEmail = new[] {
                new { protocolo = "EM01", cliente = "Fernanda", prioridade = "alta", status = "aberto" },
                new { protocolo = "EM02", cliente = "Ricardo", prioridade = "baixa", status = "resolvido" },
                new { protocolo = "EM03", cliente = "Fernanda", prioridade = "media", status = "aberto" }
            };

                        var chamadosChat = new[] {
                new { protocolo = "CH01", cliente = "Bianca", prioridade = "alta", status = "aberto" },
                new { protocolo = "CH02", cliente = "Ricardo", prioridade = "alta", status = "aberto" }
            };

            // configuracaoSLA[0] = horas de prazo para prioridade "alta"
            // configuracaoSLA[1] = horas de prazo para prioridade "media"
            int[] configuracaoSLA = { 4, 24 };

            var todosChamados = chamadosEmail.Concat(chamadosChat).ToArray();

            for (int i = 0; i < todosChamados.Length; i++)
            {
                Console.WriteLine(todosChamados[i]);
            }

            int totalDeChamados = todosChamados.Length;
            Console.WriteLine($"O total de chamados é {totalDeChamados}");

            var protocolos = todosChamados.Select(x => x.protocolo).ToArray();
            //Console.WriteLine(String.Join(",", protocolos));
            Console.WriteLine(protocolos.Contains("CH02"));

            bool prioridadeAlta = todosChamados.Any(x => x.prioridade == "alta");
            bool statusAberto = todosChamados.Any(x => x.status == "aberto");

            if (prioridadeAlta == true && statusAberto == true)
            {
                Console.WriteLine("Alerta! tem um caso de prioridade alta aberto!");
            }

            var casosAbertos = todosChamados.Where(x => x.status == "aberto").ToArray();

            var fila = casosAbertos.Select(x => new
            {
                protocolo = x.protocolo,
                cliente = x.cliente,
                horasSla = x.prioridade == "alta" ? configuracaoSLA[0] : configuracaoSLA[1]
            }).ToArray();

            foreach (var chamado in fila)
            {
                Console.WriteLine($"Chamado {chamado.protocolo} - {chamado.cliente} - Resolver em até {chamado.horasSla}h");
            }

            /*int[] configEquipeNoturna = configuracaoSLA;
            configEquipeNoturna[0] = 2;

            Console.WriteLine(configuracaoSLA[0]);*/

            int[] configEquipeNoturna = new int[] { 4, 24 };
            configEquipeNoturna[0] = 2;

            Console.WriteLine(configuracaoSLA[0]);



        }
    }
}
