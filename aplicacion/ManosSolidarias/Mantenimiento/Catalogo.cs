using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace ManosSolidarias
{
    public static class Catalogo
    {
        private static string S(DataRow r, string columna)
        {
            return Convert.ToString(r[columna]);
        }

        private static List<Opcion> Opciones(DataTable t, string columnaValor, Func<DataRow, string> texto)
        {
            List<Opcion> lista = new List<Opcion>();
            foreach (DataRow r in t.Rows)
            {
                lista.Add(new Opcion(r[columnaValor], texto(r)));
            }
            return lista;
        }

        private static void AbrirHijo(ControlTabla origen, Entidad hijo, int idPadre, string subtitulo)
        {
            using (FormTablaHija ventana = new FormTablaHija(hijo, idPadre, subtitulo))
            {
                ventana.ShowDialog(origen.FindForm());
            }
            origen.Recargar();
        }

        private static List<Opcion> FDepartamentos(int? padre)
        {
            return Opciones(BaseDatos.Consultar("sp_ListarDepartamentos"), "Id Departamento", r => S(r, "Departamento"));
        }

        private static List<Opcion> FMunicipios(int? padre)
        {
            return Opciones(BaseDatos.Consultar("sp_ListarMunicipios", BaseDatos.P("@IdDepartamento", null)), "Id Municipio",
                r => S(r, "Municipio") + " (" + S(r, "Departamento") + ")");
        }

        private static List<Opcion> FComunidades(int? padre)
        {
            List<Opcion> lista = new List<Opcion>();
            DataTable comunidades = BaseDatos.Consultar("sp_ListarComunidades", BaseDatos.P("@IdDepartamento", Sesion.DepartamentoVisible));
            foreach (DataRow r in comunidades.Rows)
            {
                Opcion opcion = new Opcion(r["Id Comunidad"], S(r, "Comunidad") + " (" + S(r, "Municipio") + ")");
                opcion.Dato = S(r, "Comunidad");
                lista.Add(opcion);
            }
            return lista;
        }

        private const int SegundosDeSugerencias = 300;
        private static DataTable familiasConocidas;
        private static DateTime familiasCargadas = DateTime.MinValue;
        private static int usuarioDeSugerencias;
        private static DataTable comunidadesConocidas;
        private static DateTime comunidadesCargadas = DateTime.MinValue;

        private static DataTable ComunidadesConocidas()
        {
            if (comunidadesConocidas == null || usuarioDeSugerencias != Sesion.IdUsuario
                || (DateTime.Now - comunidadesCargadas).TotalSeconds > SegundosDeSugerencias)
            {
                comunidadesConocidas = BaseDatos.Consultar("sp_ListarComunidades", BaseDatos.P("@IdDepartamento", Sesion.DepartamentoVisible));
                comunidadesCargadas = DateTime.Now;
            }
            return comunidadesConocidas;
        }

        private static DataTable FamiliasConocidas()
        {
            if (familiasConocidas == null || usuarioDeSugerencias != Sesion.IdUsuario
                || (DateTime.Now - familiasCargadas).TotalSeconds > SegundosDeSugerencias)
            {
                if (usuarioDeSugerencias != Sesion.IdUsuario)
                {
                    comunidadesConocidas = null;
                    usuarioDeSugerencias = Sesion.IdUsuario;
                }
                familiasConocidas = BaseDatos.Consultar("sp_ListarFamilias", BaseDatos.P("@IdDepartamento", Sesion.DepartamentoVisible));
                familiasCargadas = DateTime.Now;
            }
            return familiasConocidas;
        }

        private static List<string> PartesDeDireccion(int parte)
        {
            List<string> valores = new List<string>();
            HashSet<string> vistos = new HashSet<string>();
            try
            {
                foreach (DataRow r in FamiliasConocidas().Rows)
                {
                    string direccion = S(r, "Dirección");
                    string valor = null;
                    int numero = direccion.IndexOf(" N.º ");
                    if (parte < 2 && direccion.StartsWith("Zona ") && numero > 5)
                    {
                        string inicio = direccion.Substring(5, numero - 5);
                        int coma = inicio.IndexOf(", ");
                        if (coma > 0)
                        {
                            valor = parte == 0 ? inicio.Substring(0, coma) : inicio.Substring(coma + 2);
                        }
                    }
                    else if (parte == 2)
                    {
                        int marca = direccion.IndexOf("(Departamento: ");
                        int fin = marca < 0 ? -1 : direccion.IndexOf(", piso", marca);
                        if (marca >= 0 && fin > marca)
                        {
                            valor = direccion.Substring(marca + 15, fin - marca - 15);
                        }
                    }
                    if (valor != null && valor.Trim() != "" && vistos.Add(valor.Trim()))
                    {
                        valores.Add(valor.Trim());
                    }
                }
            }
            catch (Exception)
            {
            }
            return valores;
        }

        private static List<string> ZonasConocidas()
        {
            List<string> zonas = PartesDeDireccion(0);
            try
            {
                HashSet<string> vistas = new HashSet<string>(zonas);
                DataTable comunidades = ComunidadesConocidas();
                foreach (DataRow r in comunidades.Rows)
                {
                    if (vistas.Add(S(r, "Comunidad")))
                    {
                        zonas.Add(S(r, "Comunidad"));
                    }
                }
            }
            catch (Exception)
            {
            }
            return zonas;
        }

        private static List<string> CallesConocidas()
        {
            return PartesDeDireccion(1);
        }

        private static List<string> EdificiosConocidos()
        {
            return PartesDeDireccion(2);
        }

        private static List<Opcion> FSucursales(int? padre)
        {
            return Opciones(BaseDatos.Consultar("sp_ListarSucursales"), "Id Sucursal", r => S(r, "Sucursal"));
        }

        private static List<Opcion> FRoles(int? padre)
        {
            return Opciones(BaseDatos.Consultar("sp_ListarRoles"), "Id Rol", r => S(r, "Rol"));
        }

        private static List<Opcion> FNiveles(int? padre)
        {
            return Opciones(BaseDatos.Consultar("sp_ListarNivelesPrioridad"), "Id Nivel", r => S(r, "Nivel"));
        }

        private static List<Opcion> FEmergencias(int? padre)
        {
            return Opciones(BaseDatos.Consultar("sp_ListarEmergencias", BaseDatos.P("@IdDepartamento", null)), "Id Emergencia",
                r => S(r, "Emergencia") + (r["Fecha de Fin"] == DBNull.Value ? "" : " (cerrada)"));
        }

        private static List<Opcion> FCampanas(int? padre)
        {
            return Opciones(BaseDatos.Consultar("sp_ListarTodasCampanas", BaseDatos.P("@IdSucursal", Sesion.SucursalVisible)), "Id Campaña",
                r => S(r, "Campaña"));
        }

        private static List<Opcion> FCategorias(int? padre)
        {
            return Opciones(BaseDatos.Consultar("sp_ListarCategorias"), "Id Categoría", r => S(r, "Categoría"));
        }

        private static List<Opcion> FArticulos(int? padre)
        {
            return Opciones(BaseDatos.Consultar("sp_ListarArticulos"), "Id Artículo",
                r => S(r, "Artículo") + " (" + S(r, "Unidad") + ")" + (Convert.ToBoolean(r["Es Perecedero"]) ? " - perecedero" : ""));
        }

        private static List<Opcion> FDonantes(int? padre)
        {
            return Opciones(BaseDatos.Consultar("sp_ListarDonantes"), "Id Donante", r => S(r, "Donante") + " (" + S(r, "Tipo de Donante") + ")");
        }

        private static List<Opcion> FFamilias(int? padre)
        {
            return Opciones(BaseDatos.Consultar("sp_ListarFamilias", BaseDatos.P("@IdDepartamento", Sesion.DepartamentoVisible)), "Id Familia",
                r => "N.º " + S(r, "Id Familia") + " - " + S(r, "Jefe de Hogar") + " - " + S(r, "Comunidad"));
        }

        private static List<Opcion> FInstituciones(int? padre)
        {
            return Opciones(BaseDatos.Consultar("sp_ListarInstituciones", BaseDatos.P("@IdDepartamento", Sesion.DepartamentoVisible)), "Id Institución",
                r => S(r, "Institución") + " (" + S(r, "Tipo de Institución") + ")");
        }

        private static List<Opcion> FSexo(int? padre)
        {
            List<Opcion> lista = new List<Opcion>();
            lista.Add(new Opcion("F", "Femenino"));
            lista.Add(new Opcion("M", "Masculino"));
            return lista;
        }

        private static List<Opcion> LotesDe(int idSucursal)
        {
            DataTable t = BaseDatos.Consultar("sp_LotesSucursal", BaseDatos.P("@IdSucursal", idSucursal));
            return Opciones(t, "Id Lote", delegate (DataRow r)
            {
                string vence;
                if (r["Fecha de Vencimiento"] == DBNull.Value)
                {
                    vence = "sin vencimiento";
                }
                else
                {
                    DateTime fecha = Convert.ToDateTime(r["Fecha de Vencimiento"]);
                    bool vencido = Convert.ToInt32(r["Días para Vencer"]) < 0;
                    vence = (vencido ? "VENCIDO el " : "vence el ") + fecha.ToString("dd/MM/yyyy");
                }
                return S(r, "Artículo") + " | lote " + S(r, "Id Lote") + " | disponible: "
                    + Convert.ToDecimal(r["Cantidad Disponible"]).ToString("N2") + " " + S(r, "Unidad") + " | " + vence;
            });
        }

        private static List<Opcion> FLotesMiSucursal(int? padre)
        {
            return LotesDe(Sesion.IdSucursal);
        }

        private static List<Opcion> FLotesEntrega(int? padre)
        {
            DataTable t = BaseDatos.Consultar("sp_ObtenerEntrega", BaseDatos.P("@IdEntrega", padre.Value));
            if (t.Rows.Count == 0)
            {
                return new List<Opcion>();
            }
            return LotesDe(Convert.ToInt32(t.Rows[0]["IdSucursal"]));
        }

        private static List<Opcion> FLotesOrigen(int? padre)
        {
            DataTable t = BaseDatos.Consultar("sp_ObtenerTransferencia", BaseDatos.P("@IdTransferencia", padre.Value));
            if (t.Rows.Count == 0)
            {
                return new List<Opcion>();
            }
            return LotesDe(Convert.ToInt32(t.Rows[0]["IdSucursalOrigen"]));
        }

        private static void AgregarDireccion(Entidad e, bool esFamilia, Campo comunidad)
        {
            e.Campos.Add(C.Seccion("Dirección"));
            if (comunidad != null)
            {
                e.Campos.Add(comunidad);
            }
            e.Campos.Add(C.Texto("Zona", "Zona o barrio", 60).MitadDeAncho().Sugiere(ZonasConocidas));
            e.Campos.Add(C.Texto("Calle", "Calle o avenida", 80).MitadDeAncho().Sugiere(CallesConocidas));

            if (esFamilia)
            {
                e.Campos.Add(C.Lista("TipoInmueble", "¿Dónde vive la familia?", "Casa", "Departamento").Inicial("Casa").ComoBotones());
                e.Campos.Add(C.Texto("NumeroPuerta", "Número de la casa", 10).MitadDeAncho()
                    .EtiquetaSi("TipoInmueble", "Departamento", "Número de puerta del edificio")
                    .ConAyuda("S/N si no tiene número"));
                e.Campos.Add(C.Seccion("Datos del departamento").VisibleSi("TipoInmueble", "Departamento"));
                e.Campos.Add(C.Texto("NombreEdificio", "Nombre del edificio", 60).VisibleSi("TipoInmueble", "Departamento").Sugiere(EdificiosConocidos));
                e.Campos.Add(C.Texto("Piso", "Piso", 10).MitadDeAncho().VisibleSi("TipoInmueble", "Departamento"));
                e.Campos.Add(C.Texto("NumeroDepartamento", "Número de departamento", 10).MitadDeAncho().VisibleSi("TipoInmueble", "Departamento"));
            }
            else
            {
                e.Campos.Add(C.Lista("TipoInmueble", "Tipo de inmueble", "Casa", "Edificio", "Condominio", "Local", "Lote").Inicial("Local").MitadDeAncho());
                e.Campos.Add(C.Texto("NumeroPuerta", "Número de puerta", 10).MitadDeAncho().ConAyuda("S/N si no tiene número"));
                e.Campos.Add(C.Seccion("Datos del edificio").VisibleSi("TipoInmueble", "Edificio", "Condominio"));
                e.Campos.Add(C.Texto("NombreEdificio", "Nombre del edificio o condominio", 60).VisibleSi("TipoInmueble", "Edificio", "Condominio"));
                e.Campos.Add(C.Texto("Piso", "Piso", 10).Opcional().MitadDeAncho().VisibleSi("TipoInmueble", "Edificio", "Condominio")
                    .ConAyuda("Obligatorio si es edificio"));
                e.Campos.Add(C.Texto("NumeroDepartamento", "Número de oficina o departamento", 10).Opcional().MitadDeAncho().VisibleSi("TipoInmueble", "Edificio", "Condominio"));
            }

            e.Campos.Add(C.Texto("ReferenciaDireccion", "Referencia para llegar", 150).Opcional()
                .ConAyuda("Opcional. Por ejemplo: portón verde, frente a la cancha"));
            e.Campos.Add(C.Seccion("Contacto"));
        }

        public static Entidad Departamentos()
        {
            Entidad e = new Entidad();
            e.Titulo = "Departamentos";
            e.Singular = "departamento";
            e.SpListar = "sp_ListarDepartamentos";
            e.ColId = "Id Departamento";
            e.ParamId = "@IdDepartamento";
            e.SpObtener = "sp_ObtenerDepartamento";
            e.SpRegistrar = "sp_RegistrarDepartamento";
            e.SpModificar = "sp_ModificarDepartamento";
            e.SpEliminar = "sp_EliminarDepartamento";
            e.NivelEscribir = 1;
            e.NivelEliminar = 1;
            e.Campos.Add(C.Texto("NombreDepartamento", "Nombre del departamento", 30));
            return e;
        }

        public static Entidad Municipios()
        {
            Entidad e = new Entidad();
            e.Titulo = "Municipios";
            e.Singular = "municipio";
            e.SpListar = "sp_ListarMunicipios";
            e.ParamsListar = p => new[] { BaseDatos.P("@IdDepartamento", null) };
            e.ColId = "Id Municipio";
            e.ParamId = "@IdMunicipio";
            e.SpObtener = "sp_ObtenerMunicipio";
            e.SpRegistrar = "sp_RegistrarMunicipio";
            e.SpModificar = "sp_ModificarMunicipio";
            e.SpEliminar = "sp_EliminarMunicipio";
            e.NivelEscribir = 1;
            e.NivelEliminar = 1;
            e.Campos.Add(C.Combo("IdDepartamento", "Departamento", FDepartamentos));
            e.Campos.Add(C.Texto("NombreMunicipio", "Nombre del municipio", 60));
            return e;
        }

        public static Entidad Comunidades()
        {
            Entidad e = new Entidad();
            e.Titulo = "Comunidades";
            e.Singular = "comunidad";
            e.SpListar = "sp_ListarComunidades";
            e.ParamsListar = p => new[] { BaseDatos.P("@IdDepartamento", null) };
            e.ColId = "Id Comunidad";
            e.ParamId = "@IdComunidad";
            e.SpObtener = "sp_ObtenerComunidad";
            e.SpRegistrar = "sp_RegistrarComunidad";
            e.SpModificar = "sp_ModificarComunidad";
            e.SpEliminar = "sp_EliminarComunidad";
            e.NivelEscribir = 1;
            e.NivelEliminar = 1;
            e.Campos.Add(C.Combo("IdMunicipio", "Municipio", FMunicipios));
            e.Campos.Add(C.Texto("NombreComunidad", "Nombre de la comunidad o zona", 80));
            e.Campos.Add(C.SiNo("EsRural", "¿Es una comunidad rural?"));
            return e;
        }

        public static Entidad Sucursales()
        {
            Entidad e = new Entidad();
            e.Titulo = "Sucursales";
            e.Singular = "sucursal";
            e.SpListar = "sp_ListarTodasSucursales";
            e.ColId = "Id Sucursal";
            e.ParamId = "@IdSucursal";
            e.SpObtener = "sp_ObtenerSucursal";
            e.SpRegistrar = "sp_RegistrarSucursal";
            e.SpModificar = "sp_ModificarSucursal";
            e.SpEliminar = "sp_EliminarSucursal";
            e.NivelEscribir = 1;
            e.NivelEliminar = 1;
            e.Campos.Add(C.Seccion("Datos de la sucursal"));
            e.Campos.Add(C.Texto("NombreSucursal", "Nombre de la sucursal", 80));
            e.Campos.Add(C.Combo("IdMunicipio", "Municipio", FMunicipios));
            AgregarDireccion(e, false, null);
            e.Campos.Add(C.Texto("Telefono", "Teléfono", 8).Opcional().MitadDeAncho().ConAyuda("Opcional, 8 dígitos"));
            e.Campos.Add(C.SiNo("Activo", "¿La sucursal está activa?").SoloAlModificar());
            return e;
        }

        public static Entidad Roles()
        {
            Entidad e = new Entidad();
            e.Titulo = "Roles";
            e.Singular = "rol";
            e.SpListar = "sp_ListarRoles";
            e.ColId = "Id Rol";
            e.ParamId = "@IdRol";
            e.SpObtener = "sp_ObtenerRol";
            e.SpRegistrar = "sp_RegistrarRol";
            e.SpModificar = "sp_ModificarRol";
            e.SpEliminar = "sp_EliminarRol";
            e.NivelEscribir = 1;
            e.NivelEliminar = 1;
            e.Campos.Add(C.Texto("NombreRol", "Nombre del rol", 30));
            e.Campos.Add(C.Entero("NivelJerarquico", "Nivel jerárquico", 1, 5).ConAyuda("1 = el más alto."));
            e.Campos.Add(C.TextoLargo("Descripcion", "Qué puede hacer este rol", 250));
            return e;
        }

        private const string AyudaContrasena = "Mínimo 10 caracteres con mayúscula, minúscula, número y símbolo, o una frase de 15 o más";

        private static void PrepararContrasena(Dictionary<string, object> v, string campo, string nombreUsuario, out byte[] sal, out byte[] hash)
        {
            string clave = Convert.ToString(v[campo]);
            if (clave != Convert.ToString(v["Repetir"]))
            {
                throw new AvisoUsuario("Las dos contraseñas no son iguales.");
            }
            string problema = Seguridad.RevisarContrasena(clave, nombreUsuario);
            if (problema != null)
            {
                throw new AvisoUsuario(problema);
            }
            sal = Seguridad.NuevaSal();
            hash = Seguridad.CalcularHash(clave, sal, Seguridad.IteracionesPorDefecto);
        }

        public static Entidad DialogoContrasena(int idUsuario, string nombre)
        {
            Entidad e = new Entidad();
            e.TituloEditar = "Contraseña temporal para " + nombre;
            e.Singular = "contraseña";
            e.Campos.Add(C.Clave("ContrasenaNueva", "Contraseña temporal").ConAyuda(AyudaContrasena));
            e.Campos.Add(C.Clave("Repetir", "Repita la contraseña temporal"));
            e.RegistrarEspecial = delegate (Dictionary<string, object> v, int? padre)
            {
                byte[] sal, hash;
                PrepararContrasena(v, "ContrasenaNueva", nombre, out sal, out hash);
                try
                {
                    BaseDatos.Ejecutar("sp_CambiarContrasena",
                        BaseDatos.Entero("@IdUsuario", idUsuario),
                        BaseDatos.Binario("@ContrasenaSal", Seguridad.LargoSal, sal),
                        BaseDatos.Binario("@ContrasenaHash", Seguridad.LargoHash, hash),
                        BaseDatos.Entero("@Iteraciones", Seguridad.IteracionesPorDefecto),
                        BaseDatos.Entero("@IdUsuarioAdmin", Sesion.IdUsuario));
                }
                finally
                {
                    Seguridad.Borrar(hash);
                }
            };
            return e;
        }

        public static Entidad Usuarios()
        {
            Entidad e = new Entidad();
            e.Titulo = "Usuarios";
            e.Singular = "usuario";
            e.SpListar = "sp_ListarUsuarios";
            e.ColId = "Id Usuario";
            e.ParamId = "@IdUsuario";
            e.SpObtener = "sp_ObtenerUsuario";
            e.SpRegistrar = "sp_RegistrarUsuario";
            e.SpModificar = "sp_ModificarUsuario";
            e.SpEliminar = "sp_EliminarUsuario";
            e.UsuarioRegistrar = "@IdUsuarioAdmin";
            e.UsuarioModificar = "@IdUsuarioAdmin";
            e.UsuarioEliminar = "@IdUsuarioAdmin";
            e.NivelEscribir = 1;
            e.NivelEliminar = 1;
            e.Campos.Add(C.Texto("NombreUsuario", "Nombre de usuario", 30).ConAyuda("Mínimo 4 letras; con este nombre ingresa al sistema"));
            e.Campos.Add(C.Texto("Nombres", "Nombres", 60).MitadDeAncho());
            e.Campos.Add(C.Texto("Apellidos", "Apellidos", 80).MitadDeAncho());
            e.Campos.Add(C.Combo("IdRol", "Rol", FRoles).MitadDeAncho());
            e.Campos.Add(C.Combo("IdSucursal", "Sucursal", FSucursales).MitadDeAncho());
            e.Campos.Add(C.Clave("Contrasena", "Contraseña temporal").SoloAlCrear().ConAyuda(AyudaContrasena));
            e.Campos.Add(C.Clave("Repetir", "Repita la contraseña").SoloAlCrear());
            e.Campos.Add(C.SiNo("Activo", "¿El usuario está activo?").SoloAlModificar());

            e.RegistrarEspecial = delegate (Dictionary<string, object> v, int? padre)
            {
                string nombreUsuario = Convert.ToString(v["NombreUsuario"]).Trim();
                if (Seguridad.NombreUsuarioProhibido(nombreUsuario))
                {
                    throw new AvisoUsuario("Ese nombre de usuario no está permitido porque es muy fácil de adivinar (por ejemplo admin o root).");
                }
                byte[] sal, hash;
                PrepararContrasena(v, "Contrasena", nombreUsuario, out sal, out hash);
                try
                {
                    BaseDatos.EjecutarConResultado("sp_RegistrarUsuario",
                        BaseDatos.Entero("@IdUsuarioAdmin", Sesion.IdUsuario),
                        BaseDatos.Entero("@IdRol", v["IdRol"]),
                        BaseDatos.Entero("@IdSucursal", v["IdSucursal"]),
                        BaseDatos.Texto("@NombreUsuario", 30, nombreUsuario),
                        BaseDatos.Texto("@Nombres", 60, Convert.ToString(v["Nombres"])),
                        BaseDatos.Texto("@Apellidos", 80, Convert.ToString(v["Apellidos"])),
                        BaseDatos.Binario("@ContrasenaSal", Seguridad.LargoSal, sal),
                        BaseDatos.Binario("@ContrasenaHash", Seguridad.LargoHash, hash),
                        BaseDatos.Entero("@Iteraciones", Seguridad.IteracionesPorDefecto));
                }
                finally
                {
                    Seguridad.Borrar(hash);
                }
            };

            e.Acciones.Add(new Accion("Cambiar contraseña", delegate (ControlTabla origen, DataRow r)
            {
                int idElegido = Convert.ToInt32(r["Id Usuario"]);
                if (idElegido == Sesion.IdUsuario)
                {
                    using (FormCambiarContrasena propia = new FormCambiarContrasena(false, null))
                    {
                        propia.ShowDialog(origen.FindForm());
                    }
                    return;
                }
                int idCreado;
                if (Operaciones.Nuevo(origen.FindForm(), DialogoContrasena(idElegido, S(r, "Usuario")), null, out idCreado))
                {
                    Mensaje.Exito("Se asignó una contraseña temporal a " + S(r, "Usuario") + ". Deberá cambiarla cuando ingrese.");
                }
            }));
            e.Acciones.Add(new Accion("Desbloquear", delegate (ControlTabla origen, DataRow r)
            {
                try
                {
                    BaseDatos.Ejecutar("sp_DesbloquearUsuario",
                        BaseDatos.Entero("@IdUsuario", r["Id Usuario"]),
                        BaseDatos.Entero("@IdUsuarioAdmin", Sesion.IdUsuario));
                    Mensaje.Exito("La cuenta de " + S(r, "Usuario") + " fue desbloqueada.");
                    origen.Recargar();
                }
                catch (Exception ex)
                {
                    Mensaje.Error(ex);
                }
            }));
            return e;
        }

        public static Entidad NivelesPrioridad()
        {
            Entidad e = new Entidad();
            e.Titulo = "Niveles de prioridad";
            e.Singular = "nivel de prioridad";
            e.SpListar = "sp_ListarNivelesPrioridad";
            e.ColId = "Id Nivel";
            e.ParamId = "@IdNivel";
            e.SpObtener = "sp_ObtenerNivelPrioridad";
            e.SpRegistrar = "sp_RegistrarNivelPrioridad";
            e.SpModificar = "sp_ModificarNivelPrioridad";
            e.SpEliminar = "sp_EliminarNivelPrioridad";
            e.NivelEscribir = 1;
            e.NivelEliminar = 1;
            e.Campos.Add(C.Texto("NombreNivel", "Nombre del nivel", 20));
            e.Campos.Add(C.Entero("PuntajeMinimo", "Puntaje mínimo", 0, 1000));
            e.Campos.Add(C.Entero("PuntajeMaximo", "Puntaje máximo", 0, 1000));
            return e;
        }

        public static Entidad Integrantes()
        {
            Entidad e = new Entidad();
            e.Titulo = "Integrantes";
            e.Singular = "integrante";
            e.SpListar = "sp_ListarIntegrantes";
            e.ParamsListar = p => new[] { BaseDatos.P("@IdFamilia", p) };
            e.ColId = "Id Integrante";
            e.ParamId = "@IdIntegrante";
            e.ParamPadre = "@IdFamilia";
            e.SpObtener = "sp_ObtenerIntegrante";
            e.SpRegistrar = "sp_RegistrarIntegrante";
            e.SpModificar = "sp_ModificarIntegrante";
            e.SpEliminar = "sp_EliminarIntegrante";
            e.Campos.Add(C.Texto("Nombres", "Nombres", 60).MitadDeAncho());
            e.Campos.Add(C.Texto("Apellidos", "Apellidos", 80).MitadDeAncho());
            e.Campos.Add(C.Texto("Documento", "Carnet de identidad", 20).MitadDeAncho());
            e.Campos.Add(C.Fecha("FechaNacimiento", "Fecha de nacimiento"));
            e.Campos.Add(C.Combo("Sexo", "Sexo", FSexo).MitadDeAncho());
            e.Campos.Add(C.SiNo("EsJefeHogar", "¿Es el jefe o la jefa de hogar?"));
            e.Campos.Add(C.SiNo("TieneEnfermedad", "¿Tiene una enfermedad crónica?"));
            e.Campos.Add(C.SiNo("TieneDiscapacidad", "¿Tiene alguna discapacidad?"));
            return e;
        }

        public static Entidad Familias()
        {
            Entidad e = new Entidad();
            e.Titulo = "Familias";
            e.Singular = "familia";
            e.SpListar = "sp_ListarFamilias";
            e.ParamsListar = p => new[] { BaseDatos.P("@IdDepartamento", Sesion.DepartamentoVisible) };
            e.ColId = "Id Familia";
            e.ParamId = "@IdFamilia";
            e.SpObtener = "sp_ObtenerFamilia";
            e.SpRegistrar = "sp_RegistrarFamilia";
            e.SpModificar = "sp_ModificarFamilia";
            e.SpEliminar = "sp_EliminarFamilia";
            e.UsuarioRegistrar = "@IdUsuarioRegistro";
            AgregarDireccion(e, true, C.Combo("IdComunidad", "Comunidad", FComunidades).Rellena("Zona"));
            e.Campos.Add(C.Texto("Telefono", "Teléfono", 8).Opcional().MitadDeAncho().ConAyuda("Opcional, 8 dígitos"));

            e.Acciones.Add(new Accion("Integrantes", delegate (ControlTabla origen, DataRow r)
            {
                AbrirHijo(origen, Integrantes(), Convert.ToInt32(r["Id Familia"]), "Familia N.º " + S(r, "Id Familia") + " (" + S(r, "Jefe de Hogar") + ")");
            }));

            if (Sesion.EsSupervisorOSuperior)
            {
                e.Acciones.Add(new Accion("Ajustar prioridad", delegate (ControlTabla origen, DataRow r)
                {
                    using (FormAjustarPrioridad ventana = new FormAjustarPrioridad(Convert.ToInt32(r["Id Familia"]), S(r, "Prioridad")))
                    {
                        if (ventana.ShowDialog(origen.FindForm()) == DialogResult.OK)
                        {
                            origen.Recargar();
                        }
                    }
                }));
            }
            return e;
        }

        public static Entidad Instituciones()
        {
            Entidad e = new Entidad();
            e.Titulo = "Instituciones";
            e.Singular = "institución";
            e.SpListar = "sp_ListarInstitucionesCompleto";
            e.ParamsListar = p => new[] { BaseDatos.P("@IdDepartamento", Sesion.DepartamentoVisible) };
            e.ColId = "Id Institución";
            e.ParamId = "@IdInstitucion";
            e.SpObtener = "sp_ObtenerInstitucion";
            e.SpRegistrar = "sp_RegistrarInstitucion";
            e.SpModificar = "sp_ModificarInstitucion";
            e.SpEliminar = "sp_EliminarInstitucion";
            e.NivelEscribir = 2;
            e.Campos.Add(C.Seccion("Datos de la institución"));
            e.Campos.Add(C.Texto("NombreInstitucion", "Nombre de la institución", 100));
            e.Campos.Add(C.Combo("IdComunidad", "Comunidad", FComunidades).Rellena("Zona"));
            e.Campos.Add(C.Lista("TipoInstitucion", "Tipo de institución", "Hogar de adultos mayores", "Hogar de niños",
                "Centro penitenciario", "Comedor popular", "Centro para personas con discapacidad", "Albergue de migrantes"));
            e.Campos.Add(C.Entero("PersonasAtendidas", "Personas que atiende", 1, 100000));
            AgregarDireccion(e, false, null);
            e.Campos.Add(C.Texto("Telefono", "Teléfono", 8).Opcional().MitadDeAncho().ConAyuda("Opcional, 8 dígitos"));
            return e;
        }

        public static Entidad Emergencias()
        {
            Entidad e = new Entidad();
            e.Titulo = "Emergencias";
            e.Singular = "emergencia";
            e.SpListar = "sp_ListarEmergencias";
            e.ParamsListar = p => new[] { BaseDatos.P("@IdDepartamento", Sesion.DepartamentoVisible) };
            e.ColId = "Id Emergencia";
            e.ParamId = "@IdEmergencia";
            e.SpObtener = "sp_ObtenerEmergencia";
            e.SpRegistrar = "sp_RegistrarEmergencia";
            e.SpModificar = "sp_ModificarEmergencia";
            e.SpEliminar = "sp_EliminarEmergencia";
            e.NivelEscribir = 2;
            e.Campos.Add(C.Combo("IdMunicipio", "Municipio", FMunicipios));
            e.Campos.Add(C.Texto("NombreEmergencia", "Nombre de la emergencia", 100));
            e.Campos.Add(C.Lista("TipoEmergencia", "Tipo de emergencia", "Inundación", "Riada", "Mazamorra", "Granizada",
                "Helada", "Sequía", "Incendio", "Bloqueo de caminos"));
            e.Campos.Add(C.Lista("NivelAlerta", "Nivel de alerta", "Amarilla", "Naranja", "Roja").ComoBotones());
            e.Campos.Add(C.Fecha("FechaInicio", "Fecha de inicio"));
            e.Campos.Add(C.FechaOpcional("FechaFin", "Fecha de cierre").SoloAlModificar().ConAyuda("Marque la casilla para cerrar la emergencia."));
            return e;
        }

        public static Entidad Campanas()
        {
            Entidad e = new Entidad();
            e.Titulo = "Campañas";
            e.Singular = "campaña";
            e.SpListar = "sp_ListarTodasCampanas";
            e.ParamsListar = p => new[] { BaseDatos.P("@IdSucursal", Sesion.SucursalVisible) };
            e.ColId = "Id Campaña";
            e.ParamId = "@IdCampana";
            e.SpObtener = "sp_ObtenerCampana";
            e.SpRegistrar = "sp_RegistrarCampana";
            e.SpModificar = "sp_ModificarCampana";
            e.SpEliminar = "sp_EliminarCampana";
            e.NivelEscribir = 2;
            e.Campos.Add(C.Combo("IdSucursal", "Sucursal", FSucursales).Inicial(Sesion.IdSucursal));
            e.Campos.Add(C.Combo("IdEmergencia", "Emergencia", FEmergencias).Opcional().ConAyuda("Opcional."));
            e.Campos.Add(C.Texto("NombreCampana", "Nombre de la campaña", 100));
            e.Campos.Add(C.Fecha("FechaInicio", "Fecha de inicio"));
            e.Campos.Add(C.FechaOpcional("FechaFin", "Fecha de fin").ConAyuda("Opcional: marque la casilla si tiene."));
            return e;
        }

        public static Entidad Categorias()
        {
            Entidad e = new Entidad();
            e.Titulo = "Categorías";
            e.Singular = "categoría";
            e.SpListar = "sp_ListarCategorias";
            e.ColId = "Id Categoría";
            e.ParamId = "@IdCategoria";
            e.SpObtener = "sp_ObtenerCategoria";
            e.SpRegistrar = "sp_RegistrarCategoria";
            e.SpModificar = "sp_ModificarCategoria";
            e.SpEliminar = "sp_EliminarCategoria";
            e.NivelEscribir = 2;
            e.Campos.Add(C.Texto("NombreCategoria", "Nombre de la categoría", 50));
            return e;
        }

        public static Entidad ConfiguracionSeguridad()
        {
            Entidad e = new Entidad();
            e.Titulo = "Configuración de seguridad";
            e.Singular = "configuración de seguridad";
            e.SpListar = "sp_ListarConfiguracionSeguridad";
            e.ColId = "Id Configuración";
            e.ParamId = "@IdConfiguracion";
            e.SpObtener = "sp_ObtenerConfiguracionSeguridad";
            e.SpModificar = "sp_ModificarConfiguracionSeguridad";
            e.NivelEscribir = 1;
            e.NivelEliminar = 0;
            e.Campos.Add(C.Entero("MaximoIntentos", "Intentos fallidos antes de bloquear", 3, 10));
            e.Campos.Add(C.Entero("MinutosBloqueo", "Minutos que dura el bloqueo", 1, 1440));
            e.Campos.Add(C.Entero("MinutosInactividad", "Minutos sin uso antes de cerrar la sesión", 1, 120));
            return e;
        }

        public static Entidad Articulos()
        {
            Entidad e = new Entidad();
            e.Titulo = "Artículos";
            e.Singular = "artículo";
            e.SpListar = "sp_ListarArticulos";
            e.ColId = "Id Artículo";
            e.ParamId = "@IdArticulo";
            e.SpObtener = "sp_ObtenerArticulo";
            e.SpRegistrar = "sp_RegistrarArticulo";
            e.SpModificar = "sp_ModificarArticulo";
            e.SpEliminar = "sp_EliminarArticulo";
            e.NivelEscribir = 2;
            e.Campos.Add(C.Combo("IdCategoria", "Categoría", FCategorias));
            e.Campos.Add(C.Texto("NombreArticulo", "Nombre del artículo", 80));
            e.Campos.Add(C.Lista("Unidad", "Unidad de medida", "kg", "litro", "unidad", "caja", "sobre"));
            e.Campos.Add(C.SiNo("EsPerecedero", "Es perecedero (tiene fecha de vencimiento)"));
            e.Campos.Add(C.Decimal("StockMinimo", "Stock mínimo por sucursal"));
            return e;
        }

        public static Entidad Bajas()
        {
            Entidad e = new Entidad();
            e.Titulo = "Bajas de inventario";
            e.Singular = "baja de inventario";
            e.SpListar = "sp_ListarBajas";
            e.ParamsListar = p => new[] { BaseDatos.P("@IdSucursal", Sesion.SucursalVisible) };
            e.ColId = "Id Baja";
            e.ParamId = "@IdBaja";
            e.SpObtener = "sp_ObtenerBaja";
            e.SpModificar = "sp_ModificarBaja";
            e.SpEliminar = "sp_EliminarBaja";
            e.NivelEscribir = 2;
            e.Campos.Add(C.Combo("IdLote", "Lote de mi sucursal", FLotesMiSucursal).SoloAlCrear());
            e.Campos.Add(C.Decimal("Cantidad", "Cantidad que se retira"));
            e.Campos.Add(C.Lista("Motivo", "Motivo de la baja", "Vencido", "Dañado", "Perdido").ComoBotones());
            e.Campos.Add(C.TextoLargo("Observacion", "Observación", 200).Opcional().ConAyuda("Opcional"));
            return e;
        }

        public static Entidad Donantes()
        {
            Entidad e = new Entidad();
            e.Titulo = "Donantes";
            e.Singular = "donante";
            e.SpListar = "sp_ListarDonantesCompleto";
            e.ColId = "Id Donante";
            e.ParamId = "@IdDonante";
            e.SpObtener = "sp_ObtenerDonante";
            e.SpRegistrar = "sp_RegistrarDonante";
            e.SpModificar = "sp_ModificarDonante";
            e.SpEliminar = "sp_EliminarDonante";
            e.Campos.Add(C.Texto("NombreDonante", "Nombre del donante", 120));
            e.Campos.Add(C.Lista("TipoDonante", "Tipo de donante", "Persona", "Empresa", "Parroquia", "Fundación",
                "Cooperación internacional", "Entidad pública"));
            e.Campos.Add(C.Texto("Telefono", "Teléfono", 8).Opcional().MitadDeAncho().ConAyuda("Opcional, 8 dígitos"));
            e.Campos.Add(C.Texto("Correo", "Correo electrónico", 100).Opcional().MitadDeAncho().ConAyuda("Opcional"));
            return e;
        }

        public static Entidad Lotes()
        {
            Entidad e = new Entidad();
            e.Titulo = "Productos de la donación";
            e.Singular = "lote";
            e.SpListar = "sp_ListarLotesDonacion";
            e.ParamsListar = p => new[] { BaseDatos.P("@IdDonacion", p) };
            e.ColId = "Id Lote";
            e.ParamId = "@IdLote";
            e.ParamPadre = "@IdDonacion";
            e.SpObtener = "sp_ObtenerLote";
            e.SpRegistrar = "sp_AgregarLote";
            e.SpModificar = "sp_ModificarLote";
            e.SpEliminar = "sp_EliminarLote";
            e.UsuarioRegistrar = null;
            e.NivelEliminar = 3;
            e.Campos.Add(C.Combo("IdArticulo", "Artículo", FArticulos).SoloAlCrear());
            e.Campos.Add(C.Decimal("Cantidad", "Cantidad recibida"));
            e.Campos.Add(C.FechaOpcional("FechaVencimiento", "Fecha de vencimiento").ConAyuda("Obligatoria si es perecedero."));
            return e;
        }

        public static Entidad Donaciones()
        {
            Entidad e = new Entidad();
            e.Titulo = "Donaciones";
            e.Singular = "donación";
            e.SpListar = "sp_ListarDonaciones";
            e.ParamsListar = p => new[] { BaseDatos.P("@IdSucursal", Sesion.SucursalVisible) };
            e.ColId = "Id Donación";
            e.ParamId = "@IdDonacion";
            e.SpObtener = "sp_ObtenerDonacion";
            e.SpModificar = "sp_ModificarDonacion";
            e.SpEliminar = "sp_EliminarDonacion";
            e.NivelEliminar = 3;
            e.Campos.Add(C.Combo("IdDonante", "Donante", FDonantes).Opcional().ConAyuda("Ninguno = donación anónima."));
            e.Campos.Add(C.Combo("IdCampana", "Campaña", FCampanas).Opcional().ConAyuda("Opcional."));
            e.Campos.Add(C.Decimal("MontoDinero", "Dinero recibido (Bs)").ConAyuda("Escriba 0 si no hubo dinero."));
            e.Campos.Add(C.TextoLargo("Observacion", "Observación", 200).Opcional().ConAyuda("Opcional"));
            e.Acciones.Add(new Accion("Productos de la donación", delegate (ControlTabla origen, DataRow r)
            {
                AbrirHijo(origen, Lotes(), Convert.ToInt32(r["Id Donación"]), "Donación N.º " + S(r, "Id Donación") + " (" + S(r, "Donante") + ")");
            }));
            return e;
        }

        public static Entidad DetalleEntrega()
        {
            Entidad e = new Entidad();
            e.Titulo = "Productos de la entrega";
            e.Singular = "producto de la entrega";
            e.SpListar = "sp_ListarDetalleEntrega";
            e.ParamsListar = p => new[] { BaseDatos.P("@IdEntrega", p) };
            e.ColId = "Id Detalle";
            e.ParamId = "@IdDetalleEntrega";
            e.ParamPadre = "@IdEntrega";
            e.SpRegistrar = "sp_AgregarArticuloEntrega";
            e.SpModificar = "sp_ModificarDetalleEntrega";
            e.SpEliminar = "sp_EliminarDetalleEntrega";
            e.UsuarioRegistrar = null;
            e.EliminarSimple = true;
            e.NivelEliminar = 3;
            e.Campos.Add(C.Combo("IdLote", "Lote", FLotesEntrega).SoloAlCrear().ConAyuda("Se entrega primero el lote que vence antes."));
            e.Campos.Add(C.Decimal("Cantidad", "Cantidad que se entrega").DesdeGrilla("Cantidad"));
            return e;
        }

        public static Entidad Entregas()
        {
            Entidad e = new Entidad();
            e.Titulo = "Entregas de ayuda";
            e.Singular = "entrega";
            e.SpListar = "sp_ListarEntregas";
            e.ParamsListar = p => new[] { BaseDatos.P("@IdSucursal", Sesion.SucursalVisible) };
            e.ColId = "Id Entrega";
            e.ParamId = "@IdEntrega";
            e.SpObtener = "sp_ObtenerEntrega";
            e.SpModificar = "sp_ModificarEntrega";
            e.SpEliminar = "sp_EliminarEntrega";
            e.NivelEliminar = 3;
            e.Campos.Add(C.Combo("IdEmergencia", "Emergencia", FEmergencias).Opcional().ConAyuda("Ninguno = atención regular."));
            e.Campos.Add(C.TextoLargo("Observacion", "Observación", 200).Opcional().ConAyuda("Opcional"));

            e.Acciones.Add(new Accion("Productos de la entrega", delegate (ControlTabla origen, DataRow r)
            {
                AbrirHijo(origen, DetalleEntrega(), Convert.ToInt32(r["Id Entrega"]), "Entrega N.º " + S(r, "Id Entrega") + " (" + S(r, "Beneficiario") + ")");
            }));
            return e;
        }

        public static Entidad DetalleTransferencia()
        {
            Entidad e = new Entidad();
            e.Titulo = "Lotes de la transferencia";
            e.Singular = "lote de la transferencia";
            e.SpListar = "sp_ListarDetalleTransferencia";
            e.ParamsListar = p => new[] { BaseDatos.P("@IdTransferencia", p) };
            e.ColId = "Id Detalle";
            e.ParamId = "@IdDetalleTransferencia";
            e.ParamPadre = "@IdTransferencia";
            e.SpRegistrar = "sp_AgregarLoteTransferencia";
            e.SpModificar = "sp_ModificarDetalleTransferencia";
            e.SpEliminar = "sp_EliminarDetalleTransferencia";
            e.UsuarioRegistrar = null;
            e.EliminarSimple = true;
            e.NivelEliminar = 3;
            e.Campos.Add(C.Combo("IdLote", "Lote de la sucursal de origen", FLotesOrigen).SoloAlCrear());
            e.Campos.Add(C.Decimal("Cantidad", "Cantidad que se pide").DesdeGrilla("Cantidad"));
            return e;
        }

        public static Entidad Transferencias()
        {
            Entidad e = new Entidad();
            e.Titulo = "Transferencias entre sucursales";
            e.Singular = "transferencia";
            e.SpListar = "sp_TransferenciasSucursal";
            e.ParamsListar = p => new[] { BaseDatos.P("@IdSucursal", Sesion.IdSucursal) };
            e.ColId = "Id Transferencia";
            e.ParamId = "@IdTransferencia";
            e.SpObtener = "sp_ObtenerTransferencia";
            e.SpModificar = "sp_ModificarTransferencia";
            e.SpEliminar = "sp_EliminarTransferencia";
            e.NivelEliminar = 3;
            e.Campos.Add(C.Combo("IdSucursalOrigen", "Sucursal a la que se le pide (origen)", FSucursales));
            e.Campos.Add(C.TextoLargo("Motivo", "Motivo del pedido", 200));

            e.Acciones.Add(new Accion("Lotes de la transferencia", delegate (ControlTabla origen, DataRow r)
            {
                AbrirHijo(origen, DetalleTransferencia(), Convert.ToInt32(r["Id Transferencia"]),
                    "Transferencia N.º " + S(r, "Id Transferencia") + " (" + S(r, "Estado") + ")");
            }));
            return e;
        }
    }
}
