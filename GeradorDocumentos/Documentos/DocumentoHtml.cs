using System;
using GeradorDocumentos.Core;

namespace GeradorDocumentos.Documentos
{
    public class DocumentoHtml : IDocumento
    {
        public void Gerar()
        {
            Console.WriteLine("Documento HTML gerado com sucesso.");
        }
    }
}