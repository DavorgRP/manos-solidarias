using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace ManosSolidarias
{
    public static class Seguridad
    {
        public const int IteracionesPorDefecto = 600000;
        public const int LargoSal = 16;
        public const int LargoHash = 32;
        public const int LargoMinimo = 10;
        public const int LargoFrase = 15;
        public const int LargoMaximo = 64;

        private static readonly string[] NombresProhibidos =
        {
            "admin", "administrador", "administrator", "root", "sa", "sysadmin", "superusuario", "superuser",
            "usuario", "user", "test", "prueba", "demo", "invitado", "guest", "soporte", "sistema"
        };

        private static readonly string[] PalabrasDebiles =
        {
            "admin", "administrador", "administrator", "password", "contrasena", "contraseña", "clave", "qwerty",
            "asdf", "usuario", "user", "root", "test", "prueba", "demo", "bienvenido", "welcome", "letmein",
            "caritas", "manossolidarias", "manos", "solidarias", "bolivia", "lapaz", "elalto", "unifranz",
            "abc", "abcd", "abcde", "iloveyou", "teamo", "hola", "secreto", "master", "dragon", "monkey"
        };

        public static bool NombreUsuarioProhibido(string nombre)
        {
            string limpio = (nombre ?? "").Trim().ToLowerInvariant();
            return Array.IndexOf(NombresProhibidos, limpio) >= 0;
        }

        public static string RevisarContrasena(string clave, string nombreUsuario)
        {
            if (clave == null || clave.Length < LargoMinimo)
            {
                return "La contraseña debe tener al menos " + LargoMinimo + " caracteres.";
            }
            if (clave.Length > LargoMaximo)
            {
                return "La contraseña no puede tener más de " + LargoMaximo + " caracteres.";
            }
            if (clave != clave.Trim())
            {
                return "La contraseña no puede empezar ni terminar con espacios.";
            }

            bool mayuscula = false, minuscula = false, numero = false, simbolo = false;
            foreach (char c in clave)
            {
                if (char.IsUpper(c)) mayuscula = true;
                else if (char.IsLower(c)) minuscula = true;
                else if (char.IsDigit(c)) numero = true;
                else simbolo = true;
            }
            if (clave.Length < LargoFrase && (!mayuscula || !minuscula || !numero || !simbolo))
            {
                return "La contraseña debe tener al menos una MAYÚSCULA, una minúscula, un número y un símbolo (por ejemplo # . - ! @), " +
                       "o ser una frase de " + LargoFrase + " caracteres o más.";
            }

            for (int i = 0; i + 3 < clave.Length; i++)
            {
                if (clave[i] == clave[i + 1] && clave[i] == clave[i + 2] && clave[i] == clave[i + 3])
                {
                    return "La contraseña no puede repetir el mismo carácter cuatro veces seguidas.";
                }
            }

            string usuario = (nombreUsuario ?? "").Trim().ToLowerInvariant();
            if (usuario.Length >= 3 && clave.ToLowerInvariant().Contains(usuario))
            {
                return "La contraseña no puede contener el nombre de usuario.";
            }

            if (EsSecuencia(clave.ToLowerInvariant()))
            {
                return "La contraseña no puede tener secuencias como 1234, abcd o qwer.";
            }

            StringBuilder letras = new StringBuilder();
            foreach (char c in clave.ToLowerInvariant())
            {
                if (char.IsLetter(c))
                {
                    letras.Append(c);
                }
            }
            string resto = letras.ToString();
            foreach (string palabra in PalabrasDebiles)
            {
                if (palabra.Length >= 4)
                {
                    resto = resto.Replace(palabra, "");
                }
            }
            if (resto.Length < 3 || Array.IndexOf(PalabrasDebiles, resto) >= 0)
            {
                return "Esa contraseña es de las más usadas y se adivina fácilmente. Elija otra más personal.";
            }
            return null;
        }

        private static bool EsSecuencia(string texto)
        {
            string[] series = { "0123456789", "9876543210", "abcdefghijklmnopqrstuvwxyz", "qwertyuiop", "asdfghjkl", "zxcvbnm" };
            for (int i = 0; i + 4 <= texto.Length; i++)
            {
                string trozo = texto.Substring(i, 4);
                foreach (string serie in series)
                {
                    if (serie.Contains(trozo))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public static byte[] NuevaSal()
        {
            byte[] sal = new byte[LargoSal];
            using (RandomNumberGenerator generador = RandomNumberGenerator.Create())
            {
                generador.GetBytes(sal);
            }
            return sal;
        }

        public static byte[] CalcularHash(string clave, byte[] sal, int iteraciones)
        {
            byte[] bytesClave = Encoding.UTF8.GetBytes(clave ?? "");
            try
            {
                using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(bytesClave, sal, iteraciones, HashAlgorithmName.SHA256))
                {
                    return pbkdf2.GetBytes(LargoHash);
                }
            }
            finally
            {
                Array.Clear(bytesClave, 0, bytesClave.Length);
            }
        }

        public static byte[] HashDeUsuario(string nombreUsuario, string clave)
        {
            DataTable tabla = BaseDatos.Consultar("sp_ObtenerSal", BaseDatos.Texto("@NombreUsuario", 30, nombreUsuario));
            if (tabla.Rows.Count == 0)
            {
                return CalcularHash(clave, NuevaSal(), IteracionesPorDefecto);
            }
            byte[] sal = (byte[])tabla.Rows[0]["Sal"];
            int iteraciones = Convert.ToInt32(tabla.Rows[0]["Iteraciones"]);
            return CalcularHash(clave, sal, iteraciones);
        }

        public static void Borrar(byte[] datos)
        {
            if (datos != null)
            {
                Array.Clear(datos, 0, datos.Length);
            }
        }
    }
}
