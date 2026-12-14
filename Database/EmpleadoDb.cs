using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using TiendaMantequillaVainilla.Models;

namespace TiendaMantequillaVainilla.Database
{
    public class EmpleadoDb
    {
        // Usado por LoginWindow.xaml.cs (comprueba también Activo = 1)
        public static Empleado Validar(string usuario, string contrasena)
        {
            string sql = @"SELECT Id, Usuario, Nombre, EsAdmin, Activo 
                           FROM Empleados 
                           WHERE Usuario = @usuario AND Contrasena = @contrasena AND Activo = 1;";

            DataTable dt = Db.Consultar(sql,
                new SQLiteParameter("@usuario", usuario),
                new SQLiteParameter("@contrasena", Seguridad.Hash(contrasena)));

            if (dt.Rows.Count == 0) return null;

            DataRow row = dt.Rows[0];
            return new Empleado
            {
                Id = Convert.ToInt32(row["Id"]),
                Usuario = row["Usuario"].ToString(),
                Nombre = row["Nombre"].ToString(),
                EsAdmin = Convert.ToInt32(row["EsAdmin"]) == 1,
                Activo = Convert.ToInt32(row["Activo"]) == 1
            };
        }

        // Usado por LoginWindow.xaml.cs (recibe Id y fecha/hora de inicio)
        public static void RegistrarAcceso(int empleadoId, DateTime fechaHora)
        {
            string sql = "INSERT INTO Accesos (EmpleadoId, FechaHora) VALUES (@id, @fecha);";
            Db.Ejecutar(sql,
                new SQLiteParameter("@id", empleadoId),
                new SQLiteParameter("@fecha", fechaHora.ToString("yyyy-MM-dd HH:mm:ss")));
        }


        // Solo permite insertar si quien llama es admin
        public static void Insertar(string usuario, string contrasena, string nombre, bool esSolicitanteAdmin)
        {
            if (!esSolicitanteAdmin)
                throw new UnauthorizedAccessException("Solo el administrador puede registrar trabajadores.");

            string sql = @"INSERT INTO Empleados (Usuario, Contrasena, Nombre, EsAdmin, Activo) 
                   VALUES (@usuario, @contrasena, @nombre, 0, 1);";
            Db.Ejecutar(sql,
                new SQLiteParameter("@usuario", usuario),
                new SQLiteParameter("@contrasena", Seguridad.Hash(contrasena)),
                new SQLiteParameter("@nombre", nombre));
        }

        // Solo permite eliminar si quien llama es admin (y además protege EsAdmin = 0)
        public static bool EliminarTrabajador(int idEmpleado, bool esSolicitanteAdmin)
        {
            if (!esSolicitanteAdmin)
                return false;

            string sql = "UPDATE Empleados SET Activo = 0 WHERE Id = @id AND EsAdmin = 0;";
            return Db.Ejecutar(sql, new SQLiteParameter("@id", idEmpleado)) > 0;
        }

        // Lista trabajadores activos para el desplegable de Eliminar trabajador
        public static List<Empleado> ObtenerActivos()
        {
            var lista = new List<Empleado>();
            string sql = "SELECT Id, Usuario, Nombre, EsAdmin FROM Empleados WHERE Activo = 1 ORDER BY Nombre;";
            DataTable dt = Db.Consultar(sql);

            foreach (DataRow row in dt.Rows)
            {
                lista.Add(new Empleado
                {
                    Id = Convert.ToInt32(row["Id"]),
                    Usuario = row["Usuario"].ToString(),
                    Nombre = row["Nombre"].ToString(),
                    EsAdmin = Convert.ToInt32(row["EsAdmin"]) == 1,
                    Activo = true
                });
            }
            return lista;
        }
    }
}

