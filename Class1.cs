using System;

namespace SampleCodeNet8
{
    public class Class1
    {
        // --- SECCIÓN VULNERABLE SEGÚN SNYK ---
        private string newkey = "secretkey123";
        private string secret = "P@ssw0rd123!";
        private string connectionString = "Server=localhost;Database=TestDB;User Id=sa;Password=Password123!;";
        private string jwtSecret = "my-secret-jwt-key-123";
        private string newsecret = "Kishore@12345!";
        private string tmm = "Kishore@12345!";

        // SAST Vulnerability: Path Traversal - CWE-22
        // ---------------------------------------

        public static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            
            // Instancia simple para que los campos privados no marquen advertencias de 'no usados'
            Class1 instance = new Class1();
            Console.WriteLine("El programa se ha ejecutado, pero contiene vulnerabilidades de Hardcoded Credentials.");
        }
    }
}