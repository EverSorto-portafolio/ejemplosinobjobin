using System;
using System.Collections.Generic;
using System.Text;

namespace PatronAdapter.interfaz
{
    public interface IAdapter
    {
        public string Ask(string preguntar);
        public string Answer(string preguntar);
    }  
}
