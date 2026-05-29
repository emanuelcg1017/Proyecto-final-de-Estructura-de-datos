using System;

namespace Busqueda
{
	public class NodoCarpeta
	{
		public string Nombre;
		public DateTime FechaCreacion;
		public NodoCarpeta Hijo;
		public NodoCarpeta Hermano;
		public ArbolAVLArchivos Archivos;

		public NodoCarpeta(string nombre)
		{
			this.Nombre = nombre;
			FechaCreacion = DateTime.Now;
			Archivos = new ArbolAVLArchivos();
		}
	}
}
