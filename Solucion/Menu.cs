public static class Menu
{
    public static void Ejecutar()
    {
        var arbol = new ArbolABB();
        var grafo = Grafo.Ejemplo();
        while (true)
        {
            Console.WriteLine("\n=== UNIDAD 4 | ÁRBOLES Y GRAFOS ===");
            Console.WriteLine("1. Insertar número en ABB");
            Console.WriteLine("2. Buscar número");
            Console.WriteLine("3. Eliminar número");
            Console.WriteLine("4. Mostrar recorridos");
            Console.WriteLine("5. Cargar árbol de ejemplo");
            Console.WriteLine("6. Mostrar red y matriz");
            Console.WriteLine("7. Calcular ruta con Dijkstra");
            Console.WriteLine("8. Salir");
            Console.Write("Elige una opción: ");
            string? opcion = Console.ReadLine();
            if (opcion is null || opcion.Trim() == "8") return;
            switch (opcion.Trim())
            {
                case "1":
                    if (LeerNumero(out int insertar))
                        Console.WriteLine(arbol.Insertar(insertar) ? "Número insertado." : "El número ya existe.");
                    break;
                case "2":
                    if (LeerNumero(out int buscar))
                        Console.WriteLine(arbol.Buscar(buscar) ? "Número encontrado." : "Número no encontrado.");
                    break;
                case "3":
                    if (LeerNumero(out int eliminar))
                        Console.WriteLine(arbol.Eliminar(eliminar) ? "Número eliminado." : "Número no encontrado.");
                    break;
                case "4":
                    if (arbol.Raiz is null) Console.WriteLine("El árbol está vacío.");
                    else
                    {
                        Console.WriteLine("Preorden: " + string.Join(" ", arbol.Preorden()));
                        Console.WriteLine("Inorden: " + string.Join(" ", arbol.Inorden()));
                        Console.WriteLine("Postorden: " + string.Join(" ", arbol.Postorden()));
                    }
                    break;
                case "5":
                    arbol = new ArbolABB();
                    foreach (int n in new[] { 50, 30, 70, 20, 40, 60, 80 }) arbol.Insertar(n);
                    Console.WriteLine("Árbol de ejemplo cargado. Usa la opción 4 para ver los recorridos.");
                    break;
                case "6":
                    MostrarRed(grafo);
                    break;
                case "7":
                    CalcularRuta(grafo);
                    break;
                default:
                    Console.WriteLine("Opción inválida. Elige un número del 1 al 8.");
                    break;
            }
        }
    }

    private static bool LeerNumero(out int numero)
    {
        Console.Write("Escribe un número entero: ");
        if (int.TryParse(Console.ReadLine(), out numero)) return true;
        Console.WriteLine("Entrada inválida.");
        return false;
    }

    private static void MostrarRed(Grafo g)
    {
        Console.WriteLine("Listas de adyacencia");
        for (int i = 0; i < g.Ciudades.Length; i++) Console.WriteLine(g.Ciudades[i] + ": " + g.Lista(i));
        Console.WriteLine("Matriz de pesos");
        Console.WriteLine("    " + string.Join("  ", g.Ciudades));
        var m = g.Matriz();
        for (int i = 0; i < g.Ciudades.Length; i++)
            Console.WriteLine(g.Ciudades[i] + "   " + string.Join("  ",
                Enumerable.Range(0, g.Ciudades.Length).Select(j => m[i,j]?.ToString() ?? "–")));
    }

    private static void CalcularRuta(Grafo g)
    {
        Console.Write("Origen (A–E): ");
        string? origen = Console.ReadLine()?.Trim().ToUpperInvariant();
        Console.Write("Destino (A–E): ");
        string? destino = Console.ReadLine()?.Trim().ToUpperInvariant();
        int a = Array.IndexOf(g.Ciudades, origen);
        int b = Array.IndexOf(g.Ciudades, destino);
        if (a < 0 || b < 0) { Console.WriteLine("Ciudad inválida."); return; }
        var (d, anteriores, traza) = g.Dijkstra(a);
        Console.WriteLine("Traza | " + string.Join(" | ", g.Ciudades));
        foreach (string paso in traza) Console.WriteLine(paso);
        string[] ruta = Grafo.Camino(g.Ciudades, anteriores, d, b);
        Console.WriteLine(ruta.Length == 0 ? "No existe ruta." :
            "Ruta: " + string.Join(" → ", ruta) + " | Costo: " + d[b]);
    }
}
