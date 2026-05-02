using PatronAdapter.interfaz;
using System;
using System.Collections.Generic;
using System.Text;

namespace PatronAdapter.Estructura
{
    public class Ingles : IAdapter
    {
        public string Ask(string preguntar)
        {
            return $"Ask in english: {preguntar}";
        }
        public string Answer(string respuesta)
        {
            return $"Anwer in english: {respuesta}";
        }
    }
}
