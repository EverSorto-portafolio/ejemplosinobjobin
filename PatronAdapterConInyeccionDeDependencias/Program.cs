
using PatronAdapterConInyeccionDeDependencias.Implementacion;

Console.WriteLine("------------------");
ClaseLegada classN =  new ClaseLegada();
InyectarAdapter inyectar = new InyectarAdapter(classN);

UsarBDClass1 ejeplo = new UsarBDClass1(inyectar);

ejeplo.Guardar();
ejeplo.Eliminar();