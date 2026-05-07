using PatronAdapterConInyeccionDeDependencias.interfaceIDB;
using System;
using System.Collections.Generic;
using System.Text;

namespace PatronAdapterConInyeccionDeDependencias.Implementacion
{
    public class InyectarAdapter : IDB
    {

        // la inyeccion de dependencias es crear un objeto en una clase aparte 
        // y enviarla al constructor o por medio de otro metodo a una clase para ser 
        // utilizado.

        private readonly ClaseLegada _claseLegada;

        public InyectarAdapter(ClaseLegada claseLegada)
        {
            _claseLegada = claseLegada;
        }



        public void eliminar()
        {
            _claseLegada.Eliminar();
        }

        public void guardar()
        {
          _claseLegada.Guardar();
        }
    }
}
