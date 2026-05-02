using PatronAdapter.interfaz;
using System;
using System.Collections.Generic;
using System.Text;

namespace PatronAdapter.Estructura
{
    public class Spanish : IAdapter
    {
        public string Ask(string preguntar)
        {
            return $"Pregunta en espanish {preguntar}";
        }
        public string Answer(string respuesta)
        {
            return $"Respuesta en espanish : {respuesta}";
        }
    }
}
