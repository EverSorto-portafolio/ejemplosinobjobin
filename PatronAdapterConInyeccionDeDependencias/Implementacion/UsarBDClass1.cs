using PatronAdapterConInyeccionDeDependencias.interfaceIDB;
using System;
using System.Collections.Generic;
using System.Text;

namespace PatronAdapterConInyeccionDeDependencias.Implementacion
{
    public  class UsarBDClass1
    {

        // aplicar el principio de responsabilidad unica

        private readonly IDB _userDB;
       
        public UsarBDClass1(IDB userDB)
        {
            _userDB = userDB;
        }

        public void Guardar() { 
            _userDB.guardar();
            //Console.WriteLine("se insertoCon exito");
        }
        public void Eliminar() {
            _userDB.eliminar();
          //  Console.WriteLine("Se elimino con Exito");
        }
    }
}

// encapsulacion -> hacer algo  pero no saber como se realizo -> caja negra
// Polimorfismo -> definirmos que y como actuara un objeto partiendo
// des el origen que lo invoca