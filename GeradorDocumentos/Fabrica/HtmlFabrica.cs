using System;
using GeradorDocumentos.Core;
using GeradorDocumentos.Documentos;

namespace GeradorDocumentos.Fabrica
{
    public class HtmlFabrica : DocumentoFabrica
    {
        public override IDocumento CriarDocumento()
        {
            Console.WriteLine("HtmlFabrica: criando documento HTML...");
            return new DocumentoHtml();
        }
    }
}