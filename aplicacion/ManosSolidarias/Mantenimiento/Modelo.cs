using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace ManosSolidarias
{
    public enum TipoCampo
    {
        Texto,
        TextoLargo,
        Clave,
        Entero,
        Decimal,
        Fecha,
        FechaOpcional,
        Booleano,
        Lista,
        Combo,
        Seccion
    }

    /// <summary>Una opción de un combo: el valor que se guarda y el texto que se muestra.</summary>
    public class Opcion
    {
        public object Valor;
        public string Texto;
        // Dato corto de la opción (por ejemplo, el nombre de la comunidad) que puede rellenar otro campo.
        public string Dato;

        public Opcion(object valor, string texto)
        {
            Valor = valor;
            Texto = texto;
        }

        public override string ToString()
        {
            return Texto;
        }
    }

    /// <summary>Un dato que se pide en el formulario. Nombre es también el nombre del parámetro (sin @).</summary>
    public class Campo
    {
        public string Nombre;
        public string Etiqueta;
        public TipoCampo Tipo = TipoCampo.Texto;
        public bool Requerido = true;
        public int Largo = 100;
        public int Minimo = 0;
        public int Maximo = 99999999;
        public string[] Valores;
        /// <summary>Carga las opciones de un combo. Recibe el Id del registro padre (o null).</summary>
        public Func<int?, List<Opcion>> Fuente;
        public bool SoloCrear;
        public bool SoloModificar;
        public bool SeEnvia = true;
        /// <summary>El campo solo se muestra cuando otro campo tiene alguno de estos valores.</summary>
        public string VisibleSiCampo;
        public string[] VisibleSiValores;
        /// <summary>Etiqueta distinta cuando otro campo tiene cierto valor.</summary>
        public string EtiquetaSiCampo;
        public string EtiquetaSiValor;
        public string EtiquetaAlterna;
        /// <summary>Si no hay sp_Obtener, el valor actual se toma de esta columna de la grilla.</summary>
        public string ColumnaGrilla;
        public object ValorInicial;
        /// <summary>Ocupa media fila: dos campos así seguidos quedan uno al lado del otro.</summary>
        public bool Medio;
        /// <summary>Texto de ayuda: en las cajas de texto se ve dentro de la caja mientras está vacía; en los demás campos, debajo.</summary>
        public string Ayuda;
        /// <summary>Para listas de pocas opciones: se muestran como botones grandes en vez de un combo.</summary>
        public bool Botones;
        /// <summary>Valores que ya existen en la base: se sugieren mientras se escribe en la caja de texto.</summary>
        public Func<List<string>> Sugerencias;
        /// <summary>Para combos: al elegir una opción, su Dato rellena este otro campo si está vacío.</summary>
        public string RellenaCampo;

        public Campo Opcional()
        {
            Requerido = false;
            return this;
        }

        public Campo SoloAlCrear()
        {
            SoloCrear = true;
            return this;
        }

        public Campo SoloAlModificar()
        {
            SoloModificar = true;
            return this;
        }

        public Campo NoSeEnvia()
        {
            SeEnvia = false;
            return this;
        }

        public Campo VisibleSi(string campo, params string[] valores)
        {
            VisibleSiCampo = campo;
            VisibleSiValores = valores;
            return this;
        }

        public Campo EtiquetaSi(string campo, string valor, string etiqueta)
        {
            EtiquetaSiCampo = campo;
            EtiquetaSiValor = valor;
            EtiquetaAlterna = etiqueta;
            return this;
        }

        public Campo DesdeGrilla(string columna)
        {
            ColumnaGrilla = columna;
            return this;
        }

        public Campo Inicial(object valor)
        {
            ValorInicial = valor;
            return this;
        }

        public Campo MitadDeAncho()
        {
            Medio = true;
            return this;
        }

        public Campo ConAyuda(string texto)
        {
            Ayuda = texto;
            return this;
        }

        public Campo ComoBotones()
        {
            Botones = true;
            return this;
        }

        public Campo Sugiere(Func<List<string>> valores)
        {
            Sugerencias = valores;
            return this;
        }

        public Campo Rellena(string campo)
        {
            RellenaCampo = campo;
            return this;
        }
    }

    /// <summary>Atajos para crear campos.</summary>
    public static class C
    {
        private static Campo Nuevo(string nombre, string etiqueta, TipoCampo tipo)
        {
            Campo c = new Campo();
            c.Nombre = nombre;
            c.Etiqueta = etiqueta;
            c.Tipo = tipo;
            return c;
        }

        private static int secciones;

        // Título que agrupa los campos que vienen después (no es un dato: no se guarda).
        public static Campo Seccion(string titulo)
        {
            secciones++;
            Campo c = Nuevo("_Seccion" + secciones, titulo, TipoCampo.Seccion);
            c.Requerido = false;
            c.SeEnvia = false;
            return c;
        }

        public static Campo Texto(string nombre, string etiqueta, int largo)
        {
            Campo c = Nuevo(nombre, etiqueta, TipoCampo.Texto);
            c.Largo = largo;
            return c;
        }

        public static Campo TextoLargo(string nombre, string etiqueta, int largo)
        {
            Campo c = Nuevo(nombre, etiqueta, TipoCampo.TextoLargo);
            c.Largo = largo;
            return c;
        }

        public static Campo Clave(string nombre, string etiqueta)
        {
            Campo c = Nuevo(nombre, etiqueta, TipoCampo.Clave);
            c.Largo = 50;
            return c;
        }

        public static Campo Entero(string nombre, string etiqueta, int minimo, int maximo)
        {
            Campo c = Nuevo(nombre, etiqueta, TipoCampo.Entero);
            c.Minimo = minimo;
            c.Maximo = maximo;
            return c;
        }

        public static Campo Decimal(string nombre, string etiqueta)
        {
            return Nuevo(nombre, etiqueta, TipoCampo.Decimal);
        }

        public static Campo Fecha(string nombre, string etiqueta)
        {
            return Nuevo(nombre, etiqueta, TipoCampo.Fecha);
        }

        public static Campo FechaOpcional(string nombre, string etiqueta)
        {
            Campo c = Nuevo(nombre, etiqueta, TipoCampo.FechaOpcional);
            c.Requerido = false;
            return c;
        }

        public static Campo SiNo(string nombre, string etiqueta)
        {
            return Nuevo(nombre, etiqueta, TipoCampo.Booleano);
        }

        public static Campo Lista(string nombre, string etiqueta, params string[] valores)
        {
            Campo c = Nuevo(nombre, etiqueta, TipoCampo.Lista);
            c.Valores = valores;
            return c;
        }

        public static Campo Combo(string nombre, string etiqueta, Func<int?, List<Opcion>> fuente)
        {
            Campo c = Nuevo(nombre, etiqueta, TipoCampo.Combo);
            c.Fuente = fuente;
            return c;
        }
    }

    /// <summary>Botón adicional de una tabla (por ejemplo "Integrantes" en Familias).</summary>
    public class Accion
    {
        public string Texto;
        public Action<ControlTabla, DataRow> Ejecutar;

        public Accion(string texto, Action<ControlTabla, DataRow> ejecutar)
        {
            Texto = texto;
            Ejecutar = ejecutar;
        }
    }

    /// <summary>Describe una tabla: cómo se lista, registra, modifica y elimina.</summary>
    public class Entidad
    {
        public string Titulo;
        public string Singular;

        public string SpListar;
        /// <summary>Parámetros del listado. Recibe el Id del padre (o null).</summary>
        public Func<int?, SqlParameter[]> ParamsListar;
        /// <summary>Columna de la grilla que tiene el Id, por ejemplo "Id Familia".</summary>
        public string ColId;
        /// <summary>Parámetro del Id en los procedimientos, por ejemplo "@IdFamilia".</summary>
        public string ParamId;
        /// <summary>Para tablas hijas: parámetro del padre, por ejemplo "@IdFamilia" en Integrantes.</summary>
        public string ParamPadre;

        public string SpObtener;
        public string SpRegistrar;
        public string SpModificar;
        public string SpEliminar;

        /// <summary>Nombre del parámetro donde va el usuario que hace la acción (null = no se envía).</summary>
        public string UsuarioRegistrar = "@IdUsuario";
        public string UsuarioModificar = "@IdUsuario";
        public string UsuarioEliminar = "@IdUsuario";

        /// <summary>true = solo pide confirmación; false = además pide motivo y contraseña.</summary>
        public bool EliminarSimple;

        /// <summary>Nivel mínimo para ver los botones (1 Administrador, 2 Supervisor, 3 Empleado).</summary>
        public int NivelEscribir = 3;
        public int NivelEliminar = 2;

        /// <summary>Registro que no sigue la regla general. Recibe los valores y el Id del padre.</summary>
        public Action<Dictionary<string, object>, int?> RegistrarEspecial;
        public string TituloEditar;

        public List<Campo> Campos = new List<Campo>();
        public List<Accion> Acciones = new List<Accion>();
    }
}
