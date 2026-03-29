using System;
using GeradorDocumentos.Core;
using GeradorDocumentos.Documentos;

namespace GeradorDocumentos.Fabrica
{
    public class PdfFabrica : DocumentoFabrica
    {
        public override IDocumento CriarDocumento()
        {
            Console.WriteLine("PdfFabrica: criando documento PDF...");
            return new DocumentoPdf();
        }
    }
}