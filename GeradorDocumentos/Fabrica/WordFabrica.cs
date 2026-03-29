using System;
using GeradorDocumentos.Core;
using GeradorDocumentos.Documentos;

namespace GeradorDocumentos.Fabrica
{
    public class WordFabrica : DocumentoFabrica
    {
        public override IDocumento CriarDocumento()
        {
            Console.WriteLine("WordFabrica: criando documento Word...");
            return new DocumentoWord();
        }
    }
}