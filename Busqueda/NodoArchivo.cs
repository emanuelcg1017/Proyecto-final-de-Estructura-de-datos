using System;

namespace Busqueda
{
	public class NodoArchivo
	{
		public string Nombre;
		public string Extension;
		public double TamanoMB;
		public DateTime Fecha;
		public int Altura;
		public NodoArchivo Izq;
		public NodoArchivo Der;

		public NodoArchivo(string nombreCompleto, double tamanoMB, DateTime fecha)
		{
			int punto = nombreCompleto.LastIndexOf('.');
			if (punto >= 0)
			{
				Nombre = nombreCompleto.Substring(0, punto);
				Extension = nombreCompleto.Substring(punto).ToLower();
			}
			else
			{
				Nombre = nombreCompleto;
				Extension = "";
			}

			this.TamanoMB = tamanoMB;
			this.Fecha = fecha;
			Altura = 1;
		}

		public string NombreCompleto
		{
			get { return Nombre + Extension; }
		}

		public override string ToString()
		{
			return $"[{Extension,-5}] {NombreCompleto,-25} {TamanoMB,8:F2} MB   {Fecha:dd/MM/yyyy}";
		}
	}
}
