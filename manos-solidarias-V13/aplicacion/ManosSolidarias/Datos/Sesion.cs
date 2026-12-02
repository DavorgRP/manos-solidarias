namespace ManosSolidarias
{
    public static class Sesion
    {
        public static int IdUsuario;
        public static string NombreUsuario;
        public static string NombreCompleto;
        public static string Rol;
        public static int Nivel;
        public static int IdSucursal;
        public static string Sucursal;
        public static int IdDepartamento;
        public static string Departamento;

        public static int MinutosInactividad = 10;

        public static string MotivoCierre;

        public static bool EsAdministrador
        {
            get { return Nivel == 1; }
        }

        public static bool EsSupervisorOSuperior
        {
            get { return Nivel >= 1 && Nivel <= 2; }
        }

        public static bool EsEmpleado
        {
            get { return Nivel >= 3; }
        }

        public static object DepartamentoVisible
        {
            get { return EsAdministrador ? null : (object)IdDepartamento; }
        }

        public static object SucursalVisible
        {
            get { return EsAdministrador ? null : (object)IdSucursal; }
        }

        public static string DescripcionNivel
        {
            get
            {
                if (EsAdministrador)
                {
                    return "Nivel 1 · Alcance nacional";
                }
                if (EsSupervisorOSuperior)
                {
                    return "Nivel 2 · Alcance de sucursal";
                }
                return "Nivel 3 · Alcance operativo";
            }
        }

        public static void Cerrar()
        {
            IdUsuario = 0;
            NombreUsuario = null;
            NombreCompleto = null;
            Rol = null;
            Nivel = 0;
            IdSucursal = 0;
            Sucursal = null;
            IdDepartamento = 0;
            Departamento = null;
        }
    }
}
