using System;
using System.Collections;

namespace Unidad3y4CastillejoConil
{
    class Program
    {
        static void Main(string[] args)
        {
            // PUNTO 2
            MostrarMensaje("--- Ejercicio 2: Alturas ---");
            CalcularAlturas();
            MostrarMensaje("-----------------------------------------\n");

            // PUNTO 3
            MostrarMensaje("--- Ejercicio 3: Notas de Alumnos ---");
            CalcularNotas();
            MostrarMensaje("-----------------------------------------\n");

            // PUNTO 4
            MostrarMensaje("--- Ejercicio 4: Diccionario con Hashtable ---");
            EjecutarDiccionario();
            MostrarMensaje("-----------------------------------------\n");

            // PUNTO 5
            MostrarMensaje("--- Ejercicio 5: Ordenar 4 Numeros ---");
            OrdenarNumeros();

            MostrarMensaje("\n=== Fin del Programa ===");
            Console.ReadLine();
        }


        // PUNTO 1
       
        static void MostrarMensaje(string texto)
        {
            Console.WriteLine(texto);
        }


        // PUNTO 2

        static void CalcularAlturas()
        {
            int[] alturas = new int[5];

            for (int i = 0; i < 5; i++)
            {
                MostrarMensaje("Ingrese la altura en cm, numero " + (i + 1) + ":");
                alturas[i] = Convert.ToInt32(Console.ReadLine());
            }

            int masAlto = alturas[0];
            int masBajo = alturas[0];

            for (int i = 0; i < 5; i++)
            {
                if (alturas[i] > masAlto)
                {
                    masAlto = alturas[i];
                }

                if (alturas[i] < masBajo)
                {
                    masBajo = alturas[i];
                }
            }

            MostrarMensaje("La persona mas alta mide: " + masAlto + " cm");
            MostrarMensaje("La persona mas baja mide: " + masBajo + " cm");
        }


        // PUNTO 3
        static void CalcularNotas()
        {
            ArrayList listaNotas = new ArrayList();
            string respuesta = "si";

            while (respuesta == "si" || respuesta == "Si" || respuesta == "SI")
            {
                MostrarMensaje("Ingrese la nota del alumno:");
                double nota = Convert.ToDouble(Console.ReadLine());

                listaNotas.Add(nota);

                MostrarMensaje("¿Desea ingresar otra nota? (si/no):");
                respuesta = Console.ReadLine();
            }

            double suma = 0;
            double notaMaxima = (double)listaNotas[0];
            double notaMinima = (double)listaNotas[0];

            for (int i = 0; i < listaNotas.Count; i++)
            {
                double notaActual = (double)listaNotas[i];
                suma = suma + notaActual;

                if (notaActual > notaMaxima)
                {
                    notaMaxima = notaActual;
                }

                if (notaActual < notaMinima)
                {
                    notaMinima = notaActual;
                }
            }

            double promedio = suma / listaNotas.Count;

            MostrarMensaje("Promedio de las notas: " + promedio);
            MostrarMensaje("Nota mas alta: " + notaMaxima);
            MostrarMensaje("Nota mas baja: " + notaMinima);
        }

        // PUNTO 4
        static void EjecutarDiccionario()
        {
            Hashtable miDiccionario = new Hashtable();

            miDiccionario.Add("computadora", "Maquina electronica que procesa datos.");
            miDiccionario.Add("codigo", "Conjunto de instrucciones que entiende la computadora.");
            miDiccionario.Add("variable", "Espacio en memoria para guardar un valor.");
            miDiccionario.Add("bucle", "Estructura que repite un bloque de codigo.");
            miDiccionario.Add("funcion", "Bloque de codigo que realiza una tarea especifica.");

            MostrarMensaje("Palabras en el diccionario: computadora, codigo, variable, bucle, funcion");
            MostrarMensaje("Escriba la palabra que quiere buscar:");
            string buscar = Console.ReadLine();

            buscar = buscar.ToLower();

            if (miDiccionario.ContainsKey(buscar))
            {
                string definicion = (string)miDiccionario[buscar];
                MostrarMensaje("Definición: " + definicion);
            }
            else
            {
                MostrarMensaje("Esa palabra no está en el diccionario.");
            }
        }

        // PUNTO 5
        static void OrdenarNumeros()
        {
            double[] numeros = new double[4];

            for (int i = 0; i < 4; i++)
            {
                MostrarMensaje("Ingrese el numero " + (i + 1) + ":");
                numeros[i] = Convert.ToDouble(Console.ReadLine());
            }

            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (numeros[j] < numeros[j + 1])
                    {
                        double aux = numeros[j];
                        numeros[j] = numeros[j + 1];
                        numeros[j + 1] = aux;
                    }
                }
            }

            MostrarMensaje("Los numeros en orden descendente son:");
            for (int i = 0; i < 4; i++)
            {
                MostrarMensaje(numeros[i].ToString());
            }
        }
    }
}