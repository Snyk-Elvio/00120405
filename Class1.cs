using System;
using System.Data.SqlClient; // Necesario para el ejemplo de SQL

namespace SampleCodeNet8
{
    public class Class1
    {
        // --- SECCIÓN VULNERABLE: CREDENCIALES ---
        private string newkey = "secretkey123";
        private string secret = "P@ssw0rd123!";
        private string connectionString = "Server=localhost;Database=TestDB;User Id=sa;Password=Password123!;";
        private string jwtSecret = "my-secret-jwt-key-123";
        private string newsecret = "Kishore@12345!";

        // --- NUEVA VULNERABILIDAD: SQL INJECTION (CWE-89) ---
        public void GetUserContent(string userId)
        {
            // PELIGRO: Concatenar variables directamente en el query permite SQL Injection.
            // Un atacante podría enviar: "1; DROP TABLE Users--"
            string query = "SELECT * FROM Users WHERE ID = " + userId;
            
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                // Ejecución del comando...
            }
        }

        // SAST Vulnerability: Path Traversal - CWE-22
        // ---------------------------------------

        public static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            
            Class1 instance = new Class1();
            
            // Ejemplo de uso que Snyk detectaría como inseguro
            instance.GetUserContent("123"); 
        }
    }
}