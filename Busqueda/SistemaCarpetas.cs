using System;
using System.Collections.Generic;

namespace Busqueda
{
	public class SistemaCarpetas
	{
		public NodoCarpeta raiz;

		// Tipos usados en el proyecto:
		// .pdf  -> documentos
		// .docx -> textos
		// .xlsx -> hojas de cálculo
		// .pptx -> presentaciones
		// .jpg  -> imágenes
		// .png  -> imágenes
		// .txt  -> texto plano
		private readonly HashSet<string> tiposPermitidos = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
		{
		".pdf", ".docx", ".xlsx", ".pptx", ".jpg", ".png", ".txt"
		};

		public SistemaCarpetas(string nombreRaiz = "")
		{
			raiz = new NodoCarpeta(nombreRaiz);
		}

		public void CrearCarpeta(string nombre)
		{
			if (string.IsNullOrWhiteSpace(nombre))
			{
				Console.WriteLine("  Nombre de carpeta inválido.");
				return;
			}

			if (BuscarCarpeta(raiz, nombre) != null)
			{
				Console.WriteLine($"  La carpeta '{nombre}' ya existe.");
				return;
			}

			NodoCarpeta nueva = new NodoCarpeta(nombre);
			nueva.Hermano = raiz.Hijo;
			raiz.Hijo = nueva;
			Console.WriteLine($"  Carpeta '{nombre}' creada.");
		}

		public void CrearSubcarpeta(string nombrePadre, string nombreNueva)
		{
			NodoCarpeta padre = BuscarCarpeta(raiz, nombrePadre);
			if (padre == null)
			{
				Console.WriteLine($"  No se encontró la carpeta padre '{nombrePadre}'.");
				return;
			}

			if (BuscarCarpeta(padre.Hijo, nombreNueva) != null)
			{
				Console.WriteLine($"  La subcarpeta '{nombreNueva}' ya existe dentro de '{nombrePadre}'.");
				return;
			}

			NodoCarpeta nueva = new NodoCarpeta(nombreNueva);
			nueva.Hermano = padre.Hijo;
			padre.Hijo = nueva;
			Console.WriteLine($"  Subcarpeta '{nombreNueva}' creada dentro de '{nombrePadre}'.");
		}

		public void AgregarArchivo(string nombreCarpeta, string nombreArchivo, double tamanoMB, DateTime? fecha = null)
		{
			NodoCarpeta carpeta = BuscarCarpeta(raiz, nombreCarpeta);
			if (carpeta == null)
			{
				Console.WriteLine($"  No se encontró la carpeta '{nombreCarpeta}'.");
				return;
			}

			string extension = ObtenerExtension(nombreArchivo);
			if (!tiposPermitidos.Contains(extension))
			{
				Console.WriteLine($"Tipo no permitido: {extension}. Usa solo los 7 tipos definidos en el proyecto.");
				return;
			}

			carpeta.Archivos.raiz = carpeta.Archivos.Insertar(carpeta.Archivos.raiz, nombreArchivo, tamanoMB, fecha ?? DateTime.Now);
			Console.WriteLine($"  Archivo '{nombreArchivo}' agregado a '{carpeta.Nombre}'.");
		}

		public NodoCarpeta BuscarCarpeta(NodoCarpeta actual, string nombre)
		{
			if (actual == null || string.IsNullOrWhiteSpace(nombre))
				return null;

			if (string.Equals(actual.Nombre, nombre, StringComparison.OrdinalIgnoreCase))
				return actual;

			NodoCarpeta encontradaEnHijo = BuscarCarpeta(actual.Hijo, nombre);
			if (encontradaEnHijo != null)
				return encontradaEnHijo;

			return BuscarCarpeta(actual.Hermano, nombre);
		}
		public void MostrarArbol(NodoCarpeta nodo, int nivel)
		{
			if (nivel == 0)
			{
				Console.WriteLine();
				Console.WriteLine("===== ARBOL DE CARPETAS =====");
			}

			if (nodo != null)
			{
				string sangria = new string(' ', nivel * 4);
				Console.WriteLine($"{sangria} {nodo.Nombre}");

				// Muestra los archivos del AVL de esta carpeta
				MostrarArchivos(nodo.Archivos.raiz, sangria + "    ");

				MostrarArbol(nodo.Hijo, nivel + 1);
				MostrarArbol(nodo.Hermano, nivel);
			}
		}

		public void MostrarArchivos(NodoArchivo n, string sangria)
		{
			if (n == null) return;
			MostrarArchivos(n.Izq, sangria);
			Console.WriteLine($"{sangria} {n}");
			MostrarArchivos(n.Der, sangria);
		}


		public void FiltrarPorExtension(NodoCarpeta nodo, string extension)
		{
			if (nodo == null) return;

			nodo.Archivos.FiltrarPorExtension(nodo.Archivos.raiz, extension);

			FiltrarPorExtension(nodo.Hijo, extension);
			FiltrarPorExtension(nodo.Hermano, extension);
		}


		public void FiltrarPorFecha(NodoCarpeta nodo, DateTime fecha)
		{
			if (nodo == null) return;

			nodo.Archivos.FiltrarPorFecha(nodo.Archivos.raiz, fecha);

			FiltrarPorFecha(nodo.Hijo, fecha);
			FiltrarPorFecha(nodo.Hermano, fecha);
		}

		public void FiltrarPorRango(NodoCarpeta nodo, double minMB, double maxMB)
		{
			if (nodo == null) return;

			nodo.Archivos.FiltrarPorRango(nodo.Archivos.raiz, minMB, maxMB);

			FiltrarPorRango(nodo.Hijo, minMB, maxMB);
			FiltrarPorRango(nodo.Hermano, minMB, maxMB);
		}

		public double PesoPostorden(NodoCarpeta nodo)
		{
			if (nodo == null) return 0;

			double pesoHijos = 0;
			NodoCarpeta hijo = nodo.Hijo;
			while (hijo != null)
			{
				pesoHijos += PesoPostorden(hijo);
				hijo = hijo.Hermano;
			}

			return nodo.Archivos.PesoTotal(nodo.Archivos.raiz) + pesoHijos;
		}

		private string ObtenerExtension(string nombreArchivo)
		{
			int punto = nombreArchivo.LastIndexOf('.');
			if (punto < 0) return "";
			return nombreArchivo.Substring(punto).ToLower();
		}
	}
}
