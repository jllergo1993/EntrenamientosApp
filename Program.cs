using System;
using System.Collections.Generic;

// ----- CLASES -----

class Entrenamiento
{
    public double Distancia;
    public double Tiempo;
}

class Usuario
{
    public string Email;
    public string Password;
    public List<Entrenamiento> Entrenamientos = new List<Entrenamiento>();
}

// ----- PROGRAMA -----

class Program
{
    static void Main()
    {
        List<Usuario> usuarios = new List<Usuario>();
        int opcion = 0;

        while (opcion != 3)
        {
            Console.WriteLine("\n1. Registrar usuario");
            Console.WriteLine("2. Login");
            Console.WriteLine("3. Salir");

            opcion = int.Parse(Console.ReadLine());

            // REGISTRAR
            if (opcion == 1)
            {
                Console.Write("Email: ");
                string email = Console.ReadLine();

                Console.Write("Password: ");
                string pass = Console.ReadLine();

                bool existe = false;

                foreach (Usuario u in usuarios)
                {
                    if (u.Email == email)
                        existe = true;
                }

                if (existe)
                    Console.WriteLine("Usuario ya existe");
                else
                {
                    Usuario nuevo = new Usuario();
                    nuevo.Email = email;
                    nuevo.Password = pass;
                    usuarios.Add(nuevo);
                    Console.WriteLine("Usuario registrado");
                }
            }

            // LOGIN
            if (opcion == 2)
            {
                Console.Write("Email: ");
                string email = Console.ReadLine();

                Console.Write("Password: ");
                string pass = Console.ReadLine();

                Usuario logeado = null;

                foreach (Usuario u in usuarios)
                {
                    if (u.Email == email && u.Password == pass)
                        logeado = u;
                }

                if (logeado == null)
                    Console.WriteLine("Login incorrecto");
                else
                    MenuUsuario(logeado);
            }
        }
    }

    static void MenuUsuario(Usuario usuario)
    {
        int opcion = 0;

        while (opcion != 4)
        {
            Console.WriteLine("\n1. Registrar entrenamiento");
            Console.WriteLine("2. Listar entrenamientos");
            Console.WriteLine("3. Vaciar entrenamientos");
            Console.WriteLine("4. Cerrar sesión");

            opcion = int.Parse(Console.ReadLine());

            if (opcion == 1)
            {
                Entrenamiento e = new Entrenamiento();

                Console.Write("Distancia: ");
                e.Distancia = double.Parse(Console.ReadLine());

                Console.Write("Tiempo: ");
                e.Tiempo = double.Parse(Console.ReadLine());

                usuario.Entrenamientos.Add(e);
            }

            if (opcion == 2)
            {
                foreach (Entrenamiento e in usuario.Entrenamientos)
                {
                    Console.WriteLine("Distancia: " + e.Distancia + " Tiempo: " + e.Tiempo);
                }
            }

            if (opcion == 3)
            {
                usuario.Entrenamientos.Clear();
                Console.WriteLine("Entrenamientos borrados");
            }
        }
    }
}