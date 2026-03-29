using System;
using GeradorDocumentos.Fabrica;

namespace GeradorDocumentos
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("=== GERADOR DE DOCUMENTOS COM FACTORY METHOD ===");
            Console.WriteLine();
            Console.WriteLine("Escolha o tipo de documento:");
            Console.WriteLine("1 - PDF");
            Console.WriteLine("2 - Word");
            Console.WriteLine("3 - HTML");
            Console.Write("Opção: ");

            string? opcao = Console.ReadLine();
            DocumentoFabrica? fabrica = null;

             /*
            ANTES DA REFATORAÇÃO:
            Esse código ja poderia instanciar diretamente DocumentoPdf, DocumentoWord ou DocumentoHtml
            no Program.cs usando várias condições.

            Mais o problema seria alto acoplamento, dificultando manutenção e extensão do sistema.

            Usando o FACTORY METHOD como foi pedido no documeto do pp O Program.cs escolhe apenas a fábrica adequada.
            Assim a criação concreta do objeto fica encapsulada nas subclasses de DocumentoFabrica.
               
                OBS: Professor esse projeto não cria nada, mas ele mostra que cada classe tem sua responsabilidade
                e a criacao do objeto foi delegada para as fábricas ^^
            */
            switch (opcao)
            {
                case "1":
                    fabrica = new PdfFabrica();
                    break;

                case "2":
                    fabrica = new WordFabrica();
                    break;

                case "3":
                    fabrica = new HtmlFabrica();
                    break;

                default:
                    Console.WriteLine("Opção inválida.");
                    return;
            }

            Console.WriteLine();
            fabrica.GerarDocumento();

            Console.WriteLine();
            Console.WriteLine("Processo finalizado.");
        }
    }
}