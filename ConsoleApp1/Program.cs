// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

Console.Write("Mensaje sin salto de línea");
Console.Write("Otro mensaje sin salto de línea");

Console.WriteLine(""); 
//Variables
int edad = 42;
Console.WriteLine("Tu edad es: " + edad);
//Formato
Console.WriteLine("Tu edad es: {0}", edad);
//Interpolación de cadenas
string nombre = "Juan";
Console.WriteLine($"Tu nombre es: {nombre} y tu edad es: {edad}");