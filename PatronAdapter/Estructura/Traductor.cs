using PatronAdapter.interfaz;
using System;

using System.Collections.Generic;
using System.Text;

namespace PatronAdapter.Estructura
{
    public  class Traductor : IAdapter
    {
        private readonly IAdapter _iadapter;

        public Traductor(IAdapter iadapter)

        {
             _iadapter = iadapter;
        }

        public IAdapter idioma(IAdapter cambioIdioma) { 
            return  cambioIdioma;
        }

        public string Answer(string respuesta)
        {
          return _iadapter.Answer(respuesta);
        }

        public string Ask(string preguntar)
        {
            return _iadapter.Ask(preguntar);
        }

        public string Answer(string respuesta, IAdapter idioma)
        {
            return idioma.Answer(respuesta);
        }

        public string Ask(string preguntar, IAdapter idioma)
        {
            return idioma.Ask(preguntar);
        }


    }
}
