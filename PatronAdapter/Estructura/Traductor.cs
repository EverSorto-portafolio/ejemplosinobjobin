using PatronAdapter.interfaz;
using System;

using System.Collections.Generic;
using System.Text;

namespace PatronAdapter.Estructura
{
    public  class Traductor : IAdapter
    {
        private readonly Spanish _espa;

        public Traductor(Spanish espa)
        {
            _espa = espa;
        }

        public string Answer(string respuesta)
        {
          return _espa .Answer(respuesta);
        }

        public string Ask(string preguntar)
        {
            return _espa.Ask(preguntar);
        }


    }
}
