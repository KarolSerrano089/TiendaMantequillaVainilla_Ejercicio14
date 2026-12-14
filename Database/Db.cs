using System.Data;
using System.Data.SQLite;
using System.IO;

namespace TiendaMantequillaVainilla.Database
{
    public class Db
    {
        // La base de datos está junto al ejecutable (Copy to Output Directory = Copy if newer)
        private static readonly string cadenaConexion =
            "Data Source=" + Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tienda_mv.db");

        public static SQLiteConnection Abrir()
        {
            SQLiteConnection con = new SQLiteConnection(cadenaConexion);
            con.Open();
            // En SQLite las claves ajenas vienen APAGADAS: las encendemos
            using (SQLiteCommand cmd = new SQLiteCommand("PRAGMA foreign_keys = ON;", con))
            {
                cmd.ExecuteNonQuery();
            }
            return con;
        }

        // Tablas de la tienda (solo se crean si no existen)
        public const string SqlTablas = @"
CREATE TABLE IF NOT EXISTS Empleados (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    Usuario     TEXT NOT NULL UNIQUE,
    Contrasena  TEXT NOT NULL,
    Nombre      TEXT NOT NULL,
    EsAdmin     INTEGER NOT NULL DEFAULT 0,
    Activo      INTEGER NOT NULL DEFAULT 1
);


CREATE TABLE IF NOT EXISTS Accesos (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    EmpleadoId  INTEGER NOT NULL,
    FechaHora   TEXT NOT NULL,
    FOREIGN KEY (EmpleadoId) REFERENCES Empleados(Id) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS Categorias (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    Nombre      TEXT NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS Articulos (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    Nombre      TEXT NOT NULL,
    Descripcion TEXT,
    Precio      REAL NOT NULL CHECK (Precio >= 0),
    Stock       INTEGER NOT NULL CHECK (Stock >= 0),
    Icono       TEXT NOT NULL DEFAULT '',
    CategoriaId INTEGER NOT NULL,
    FOREIGN KEY (CategoriaId) REFERENCES Categorias(Id) ON UPDATE CASCADE ON DELETE RESTRICT
);

CREATE TABLE IF NOT EXISTS Ventas (
    Id          INTEGER PRIMARY KEY AUTOINCREMENT,
    Fecha       TEXT NOT NULL,
    EmpleadoId  INTEGER NOT NULL,
    Servicio    TEXT NOT NULL,
    MetodoPago  TEXT NOT NULL,
    Recargo     REAL NOT NULL,
    Total       REAL NOT NULL,
    FOREIGN KEY (EmpleadoId) REFERENCES Empleados(Id)
);

CREATE TABLE IF NOT EXISTS LineasVenta (
    Id              INTEGER PRIMARY KEY AUTOINCREMENT,
    VentaId         INTEGER NOT NULL,
    ArticuloId      INTEGER NOT NULL,
    Cantidad        INTEGER NOT NULL CHECK (Cantidad > 0),
    PrecioUnitario  REAL NOT NULL,
    FOREIGN KEY (VentaId) REFERENCES Ventas(Id) ON DELETE CASCADE,
    FOREIGN KEY (ArticuloId) REFERENCES Articulos(Id)
);
";

        // Categorías y artículos de ejemplo (solo si la tabla de categorías está vacía)
        public const string SqlDatosIniciales = @"
INSERT INTO Categorias (Nombre) VALUES ('Tartas'), ('Galletas'), ('Bollería'), ('Chocolates'), ('Bebidas');

INSERT INTO Articulos (Nombre, Descripcion, Precio, Stock, Icono, CategoriaId) VALUES
('Tarta de queso', 'Tarta cremosa casera', 18.00, 6, '🍰', (SELECT Id FROM Categorias WHERE Nombre = 'Tartas')),
('Tarta de chocolate', 'Bizcocho húmedo con ganache', 19.50, 4, '🎂', (SELECT Id FROM Categorias WHERE Nombre = 'Tartas')),
('Tarta de zanahoria', 'Con frosting de queso crema', 16.50, 0, '🥕', (SELECT Id FROM Categorias WHERE Nombre = 'Tartas')),
('Cookies de chocolate', 'Galletas con pepitas de chocolate', 2.50, 24, '🍪', (SELECT Id FROM Categorias WHERE Nombre = 'Galletas')),
('Galletas de mantequilla', 'Clásicas, crujientes y doradas', 1.80, 30, '🍪', (SELECT Id FROM Categorias WHERE Nombre = 'Galletas')),
('Galletas de avena', 'Con pasas y canela', 2.20, 18, '🍪', (SELECT Id FROM Categorias WHERE Nombre = 'Galletas')),
('Croissant de mantequilla', 'Recién horneado', 1.80, 15, '🥐', (SELECT Id FROM Categorias WHERE Nombre = 'Bollería')),
('Napolitana de chocolate', 'Hojaldre relleno de chocolate', 2.00, 12, '🥐', (SELECT Id FROM Categorias WHERE Nombre = 'Bollería')),
('Donut glaseado', 'Esponjoso con glaseado de vainilla', 1.60, 20, '🍩', (SELECT Id FROM Categorias WHERE Nombre = 'Bollería')),
('Cupcake de vainilla', 'Con crema de mantequilla', 2.80, 10, '🧁', (SELECT Id FROM Categorias WHERE Nombre = 'Bollería')),
('Bombones surtidos', 'Caja de 12 bombones artesanales', 7.50, 8, '🍫', (SELECT Id FROM Categorias WHERE Nombre = 'Chocolates')),
('Tableta de chocolate negro', '70% cacao', 3.90, 14, '🍫', (SELECT Id FROM Categorias WHERE Nombre = 'Chocolates')),
('Café con leche', 'Café de especialidad', 1.60, 40, '☕', (SELECT Id FROM Categorias WHERE Nombre = 'Bebidas')),
('Chocolate caliente', 'A la taza, espeso', 2.50, 25, '☕', (SELECT Id FROM Categorias WHERE Nombre = 'Bebidas')),
('Zumo de naranja', 'Natural, recién exprimido', 2.20, 16, '🧃', (SELECT Id FROM Categorias WHERE Nombre = 'Bebidas'));
";

        // Crea las tablas y los datos de ejemplo si hace falta
        public static void Inicializar()
        {
            using (SQLiteConnection con = Abrir())
            {
                using (SQLiteCommand cmd = new SQLiteCommand(SqlTablas, con))
                {
                    cmd.ExecuteNonQuery();
                }

                // Añade la columna EsAdmin si la base de datos ya existía sin ella
                AsegurarColumnasEmpleados(con);

                // Deja únicamente al usuario admin si aún no está configurado
                if (!ExisteAdmin(con))
                {
                    InsertarEmpleado(con, "admin", "1234", "Administrador", true);
                }


                if (Contar(con, "Categorias") == 0)
                {
                    using (SQLiteCommand cmd = new SQLiteCommand(SqlDatosIniciales, con))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        private static void AsegurarColumnasEmpleados(SQLiteConnection con)
        {
            bool tieneEsAdmin = false;
            bool tieneActivo = false;

            using (SQLiteCommand cmd = new SQLiteCommand("PRAGMA table_info(Empleados);", con))
            using (SQLiteDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    string col = reader["name"].ToString();
                    if (col == "EsAdmin") tieneEsAdmin = true;
                    if (col == "Activo") tieneActivo = true;
                }
            }

            if (!tieneEsAdmin)
            {
                using (var alter = new SQLiteCommand("ALTER TABLE Empleados ADD COLUMN EsAdmin INTEGER NOT NULL DEFAULT 0;", con))
                    alter.ExecuteNonQuery();
            }

            if (!tieneActivo)
            {
                using (var alter = new SQLiteCommand("ALTER TABLE Empleados ADD COLUMN Activo INTEGER NOT NULL DEFAULT 1;", con))
                    alter.ExecuteNonQuery();
            }
        }


        private static bool ExisteAdmin(SQLiteConnection con)
        {
            using (SQLiteCommand cmd = new SQLiteCommand("SELECT COUNT(*) FROM Empleados WHERE EsAdmin = 1;", con))
            {
                return Convert.ToInt64(cmd.ExecuteScalar()) > 0;
            }
        }

        private static long Contar(SQLiteConnection con, string tabla)
        {
            using (SQLiteCommand cmd = new SQLiteCommand("SELECT COUNT(*) FROM " + tabla, con))
            {
                return Convert.ToInt64(cmd.ExecuteScalar());
            }
        }

        private static void InsertarEmpleado(SQLiteConnection con, string usuario, string contrasena, string nombre, bool esAdmin = false)
        {
            string sql = "INSERT INTO Empleados (Usuario, Contrasena, Nombre, EsAdmin) VALUES (@usuario, @contrasena, @nombre, @esAdmin)";
            using (SQLiteCommand cmd = new SQLiteCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@usuario", usuario);
                cmd.Parameters.AddWithValue("@contrasena", Seguridad.Hash(contrasena));
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@esAdmin", esAdmin ? 1 : 0);
                cmd.ExecuteNonQuery();
            }
        }

        // Ejecuta INSERT / UPDATE / DELETE con parámetros
        public static int Ejecutar(string sql, params SQLiteParameter[] ps)
        {
            using (var con = Abrir())
            using (var cmd = new SQLiteCommand(sql, con))
            {
                cmd.Parameters.AddRange(ps);
                return cmd.ExecuteNonQuery();
            }
        }

        // Ejecuta un SELECT con parámetros y devuelve una tabla en memoria
        public static DataTable Consultar(string sql, params SQLiteParameter[] ps)
        {
            using (var con = Abrir())
            using (var cmd = new SQLiteCommand(sql, con))
            {
                cmd.Parameters.AddRange(ps);
                var da = new SQLiteDataAdapter(cmd);
                DataTable tabla = new DataTable();
                da.Fill(tabla);
                return tabla;
            }
        }

        // true si el error es de restricción (clave ajena, valor repetido, CHECK...)
        public static bool EsRestriccion(SQLiteException ex)
        {
            return ((int)ex.ResultCode & 0xFF) == (int)SQLiteErrorCode.Constraint;
        }
    }
}
