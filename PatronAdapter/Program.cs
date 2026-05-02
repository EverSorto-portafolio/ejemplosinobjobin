using PatronAdapter.Estructura;

Console.WriteLine("prueba");

Ingles  ingl= new Ingles();
Spanish esp = new Spanish();
Traductor tr= new Traductor(esp); 
Traductor  tr2  = new Traductor(ingl);

//string preguntIngles = ingl.Ask("where are you from ");
////Console.WriteLine(preguntIngles);

//string respuestaEspa = ingl.Answer("Yo soy de mexico ");
//Console.WriteLine(respuestaEspa);

var r1 =  tr.Ask( "whats your name", ingl);
Console.WriteLine(r1);
var r2 = tr.Answer("I am Ever", esp);
Console.WriteLine(r2);

