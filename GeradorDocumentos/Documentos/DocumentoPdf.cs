using System;
using GeradorDocumentos.Core;

namespace GeradorDocumentos.Documentos
{
    public class DocumentoPdf : IDocumento
    {
        public void Gerar()
        {
            Console.WriteLine("Documento PDF gerado com sucesso.");
        }
    }
}