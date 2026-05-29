using System;


namespace Busqueda
{
	public class ArbolAVLArchivos
	{
		public NodoArchivo raiz;

		private int Altura(NodoArchivo n)
		{
			if (n == null) return 0;

			else return n.Altura; 
		}

		private int Balance(NodoArchivo n)
		{
			if (n == null) return 0;

			else return Altura(n.Izq) - Altura(n.Der);
		}

		private void ActualizarAltura(NodoArchivo n)
		{
			if (n != null)
				n.Altura = 1 + Math.Max(Altura(n.Izq), Altura(n.Der));
		}

		private NodoArchivo RotarDerecha(NodoArchivo y)
		{
			NodoArchivo x = y.Izq;
			NodoArchivo t = x.Der;

			x.Der = y;
			y.Izq = t;

			ActualizarAltura(y);
			ActualizarAltura(x);
			return x;
		}

		private NodoArchivo RotarIzquierda(NodoArchivo x)
		{
			NodoArchivo y = x.Der;
			NodoArchivo t = y.Izq;

			y.Izq = x;
			x.Der = t;

			ActualizarAltura(x);
			ActualizarAltura(y);
			return y;
		}

		private NodoArchivo Balancear(NodoArchivo n)
		{
			ActualizarAltura(n);
			int b = Balance(n);

			// Caso LL
			if (b > 1 && Balance(n.Izq) >= 0)
				return RotarDerecha(n);

			// Caso LR
			if (b > 1 && Balance(n.Izq) < 0)
			{
				n.Izq = RotarIzquierda(n.Izq);
				return RotarDerecha(n);
			}

			// Caso RR
			if (b < -1 && Balance(n.Der) <= 0)
				return RotarIzquierda(n);

			// Caso RL
			if (b < -1 && Balance(n.Der) > 0)
			{
				n.Der = RotarDerecha(n.Der);
				return RotarIzquierda(n);
			}

			return n;
		}


		public NodoArchivo Insertar(NodoArchivo actual, string nombreCompleto, double tamanoMB, DateTime fecha)
		{
			if (actual == null)
			{
				return new NodoArchivo(nombreCompleto, tamanoMB, fecha);
			}

			string nombreNuevo = new NodoArchivo(nombreCompleto, tamanoMB, fecha).NombreCompleto;
			int cmp = string.Compare(nombreNuevo, actual.NombreCompleto, StringComparison.OrdinalIgnoreCase);

			if (cmp < 0)
				actual.Izq = Insertar(actual.Izq, nombreCompleto, tamanoMB, fecha);
			else if (cmp > 0)
				actual.Der = Insertar(actual.Der, nombreCompleto, tamanoMB, fecha);
			// Si cmp == 0 el archivo ya existe, no se inserta

			return Balancear(actual);
		}


		public void FiltrarPorExtension(NodoArchivo n, string extension)
		{
			if (n != null)
			{
				FiltrarPorExtension(n.Izq, extension);

				if (n.Extension.ToLower() == extension.ToLower())
				{
					Console.WriteLine(n.NombreCompleto);
				}

				FiltrarPorExtension(n.Der, extension);
			}
		}

		public void FiltrarPorFecha(NodoArchivo n, DateTime fecha)
		{
			if (n == null) return;
			FiltrarPorFecha(n.Izq, fecha);
			if (n.Fecha.Date == fecha.Date)
				Console.WriteLine(n);
			FiltrarPorFecha(n.Der, fecha);
		}

		public void FiltrarPorRango(NodoArchivo n, double minMB, double maxMB)
		{
			if (n == null) return;
			FiltrarPorRango(n.Izq, minMB, maxMB);
			if (n.TamanoMB >= minMB && n.TamanoMB <= maxMB)
				Console.WriteLine(n);
			FiltrarPorRango(n.Der, minMB, maxMB);
		}
		public double PesoTotal(NodoArchivo n)
		{
			if (n == null) return 0;
			return n.TamanoMB + PesoTotal(n.Izq) + PesoTotal(n.Der);
		}
	}
}
