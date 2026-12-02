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

    public class Opcion
    {
        public object Valor;
        public string Texto;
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
        public Func<int?, List<Opcion>> Fuente;
        public bool SoloCrear;
        public bool SoloModificar;
        public bool SeEnvia = true;
        public string VisibleSiCampo;
        public string[] VisibleSiValores;
        public string EtiquetaSiCampo;
        public string EtiquetaSiValor;
        public string EtiquetaAlterna;
        public string ColumnaGrilla;
        public object ValorInicial;
        public bool Medio;
        public string Ayuda;
        public bool Botones;
        public Func<List<string>> Sugerencias;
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

    public class Entidad
    {
        public string Titulo;
        public string Singular;

        public string SpListar;
        public Func<int?, SqlParameter[]> ParamsListar;
        public string ColId;
        public string ParamId;
        public string ParamPadre;

        public string SpObtener;
        public string SpRegistrar;
        public string SpModificar;
        public string SpEliminar;

        public string UsuarioRegistrar = "@IdUsuario";
        public string UsuarioModificar = "@IdUsuario";
        public string UsuarioEliminar = "@IdUsuario";

        public bool EliminarSimple;

        public int NivelEscribir = 3;
        public int NivelEliminar = 2;

        public Action<Dictionary<string, object>, int?> RegistrarEspecial;
        public string TituloEditar;

        public List<Campo> Campos = new List<Campo>();
        public List<Accion> Acciones = new List<Accion>();
    }
}
