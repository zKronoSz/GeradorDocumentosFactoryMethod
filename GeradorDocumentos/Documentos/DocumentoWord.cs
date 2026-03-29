using System;
using GeradorDocumentos.Core;

namespace GeradorDocumentos.Documentos
{
    public class DocumentoWord : IDocumento
    {
        public void Gerar()
        {
            Console.WriteLine("Documento Word gerado com sucesso.");
        }
    }
}