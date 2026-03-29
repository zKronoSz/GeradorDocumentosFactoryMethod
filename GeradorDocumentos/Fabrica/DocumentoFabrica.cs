using System;
using GeradorDocumentos.Core;

namespace GeradorDocumentos.Fabrica
{
    public abstract class DocumentoFabrica
    {
        public abstract IDocumento CriarDocumento();

        public void GerarDocumento()
        {
            IDocumento documento = CriarDocumento();
            Console.WriteLine("Iniciando geração do documento...");
            documento.Gerar();
        }
    }
}