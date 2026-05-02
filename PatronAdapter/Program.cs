using PatronAdapter.Estructura;

Console.WriteLine("prueba");

Ingles  ingl= new Ingles();
Spanish esp = new Spanish();
Traductor tr= new Traductor(esp); 


string preguntIngles = ingl.Ask("where are you from ");
//Console.WriteLine(preguntIngles);

string respuestaEspa = ingl.Answer("Yo soy de mexico ");
Console.WriteLine(respuestaEspa);

tr.Answer("Yo soy de el Salvador");