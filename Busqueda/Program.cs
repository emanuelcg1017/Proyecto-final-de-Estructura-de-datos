
//  Tipos de archivo permitidos en este proyecto:
//    .pdf  -> documentos
//    .docx -> textos
//    .xlsx -> hojas de cálculo
//    .pptx -> presentaciones
//    .jpg  -> imágenes
//    .png  -> imágenes
//    .txt  -> texto plano
using Busqueda;

SistemaCarpetas sistema = new SistemaCarpetas("Explorador de Archivos");

// ── Crear carpetas ──────────────────────────────────────────
sistema.CrearCarpeta("Documentos");
sistema.CrearCarpeta("Descargas");
sistema.CrearCarpeta("Escritorio");
sistema.CrearCarpeta("Imagenes");
sistema.CrearCarpeta("Videos");
sistema.CrearSubcarpeta("Documentos", "Universidad");
sistema.CrearSubcarpeta("Documentos", "Personal");
sistema.CrearSubcarpeta("Universidad", "ProyectoFinal");
sistema.CrearSubcarpeta("Descargas", "Musica");

// ── Generar archivos automáticamente ───────────────────────
GenerarArchivos(sistema);
void GenerarArchivos(SistemaCarpetas s)
{
	Random rnd = new Random();

	string[] extensiones = { ".pdf", ".docx", ".xlsx", ".pptx", ".jpg", ".png", ".txt" };

	// Carpeta → cuántos archivos genera en ella
	(string carpeta, int cantidad)[] configuracion =
	{
		("Documentos",    200),
		("Universidad",   150),
		("ProyectoFinal", 100),
		("Personal",      100),
		("Descargas",     150),
		("Musica",        100),
		("Escritorio",    100),
		("Imagenes",      100),
		("Videos",        100),
	};

	Console.WriteLine("  Generando archivos...");

	foreach (var (carpeta, cantidad) in configuracion)
	{
		for (int i = 1; i <= cantidad; i++)
		{
			string ext = extensiones[rnd.Next(extensiones.Length)];
			string nombre = $"{carpeta.ToLower()}_{i:D4}{ext}";
			double tamano = Math.Round(rnd.NextDouble() * 50 + 0.1, 2);
			int diasAtras = rnd.Next(0, 365);
			DateTime fecha = DateTime.Now.AddDays(-diasAtras);

			s.AgregarArchivo(carpeta, nombre, tamano, fecha);
		}
	}
}
Console.WriteLine("  Sistema listo.");

while (true)
{
	Console.WriteLine();
	Console.WriteLine("================ MENU ================");
	Console.WriteLine("1. Mostrar arbol de carpetas");
	Console.WriteLine("2. Filtrar por extension");
	Console.WriteLine("3. Filtrar por fecha");
	Console.WriteLine("4. Filtrar por rango de tamaño");
	Console.WriteLine("5. Calcular peso de carpeta");
	Console.WriteLine("0. Salir");
	Console.Write("Seleccione una opcion: ");

	string opcion = Console.ReadLine();

	if (opcion == "0")
		break;

	switch (opcion)
	{
		case "1":
			sistema.MostrarArbol(sistema.raiz, 0);
			break;

		case "2":
			Console.Write("Extension a buscar (ej: .pdf): ");
			string ext = Console.ReadLine();
			Console.WriteLine($"===== BÚSQUEDA: '{ext}' =====");
			var sw2 = System.Diagnostics.Stopwatch.StartNew();
			sistema.FiltrarPorExtension(sistema.raiz, ext);
			sw2.Stop();
			Console.WriteLine($"\n  Tiempo: {sw2.ElapsedMilliseconds} ms");
			break;

		case "3":
			Console.Write("Fecha a buscar (dd/MM/yyyy): ");
			string fechaTexto = Console.ReadLine();
			if (!DateTime.TryParseExact(fechaTexto,
				new string[] { "dd/MM/yyyy", "yyyy/M/d", "yyyy/MM/dd", "d/M/yyyy" },
				null,
				System.Globalization.DateTimeStyles.None,
				out DateTime fecha))
			{
				Console.WriteLine("  Fecha invalida.");
				break;
			}
			Console.WriteLine($"===== BÚSQUEDA: archivos del {fecha:dd/MM/yyyy} =====");
			var sw3 = System.Diagnostics.Stopwatch.StartNew();
			sistema.FiltrarPorFecha(sistema.raiz, fecha);
			sw3.Stop();
			Console.WriteLine($"\n  Tiempo: {sw3.ElapsedMilliseconds} ms");
			break;

		case "4":
			Console.Write("Tamaño minimo (MB): ");
			if (!double.TryParse(Console.ReadLine(), out double minMB)) { Console.WriteLine("Valor invalido."); break; }
			Console.Write("Tamaño maximo (MB): ");
			if (!double.TryParse(Console.ReadLine(), out double maxMB)) { Console.WriteLine("Valor invalido."); break; }
			Console.WriteLine($"===== BÚSQUEDA GLOBAL: {minMB} MB a {maxMB} MB =====");
			var sw4 = System.Diagnostics.Stopwatch.StartNew();
			sistema.FiltrarPorRango(sistema.raiz, minMB, maxMB);
			sw4.Stop();
			Console.WriteLine($"\n  Tiempo: {sw4.ElapsedMilliseconds} ms");
			break;

		case "5":
			Console.Write("Nombre de la carpeta: ");
			string carpetaPeso = Console.ReadLine();
			NodoCarpeta carpeta = sistema.BuscarCarpeta(sistema.raiz, carpetaPeso);
			if (carpeta == null)
				Console.WriteLine("  Carpeta no encontrada.");
			else
			{
				var sw5 = System.Diagnostics.Stopwatch.StartNew();
				double peso = sistema.PesoPostorden(carpeta);
				sw5.Stop();
				Console.WriteLine($"  Peso total de '{carpeta.Nombre}': {peso:F2} MB");
				Console.WriteLine($"  Tiempo: {sw5.ElapsedMilliseconds} ms");
			}
			break;
		default:
			Console.WriteLine("  Opcion invalida.");
			break;
	}
}

Console.WriteLine("\nPrograma finalizado.");
   