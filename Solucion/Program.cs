using System.Text;

Console.OutputEncoding = Encoding.UTF8;
if (args.Contains("--pruebas")) { Pruebas.Ejecutar(); return; }
if (args.Contains("--grafo")) { MostrarGrafo(); return; }
if (args.Contains("--arbol")) { MostrarArbol(); return; }
if (args.Length == 0) { Menu.Ejecutar(); return; }
Console.WriteLine("Opción desconocida. Uso: dotnet run -- [--arbol | --pruebas | --grafo]");

static void MostrarArbol()
{
    var a = new ArbolABB();
    foreach (int x in new[] { 50, 30, 70, 20, 40, 60, 80 }) a.Insertar(x);
    Console.WriteLine("Preorden: " + string.Join(" ", a.Preorden()));
    Console.WriteLine("Inorden: " + string.Join(" ", a.Inorden()));
    Console.WriteLine("Postorden: " + string.Join(" ", a.Postorden()));
    Console.WriteLine("Buscar 40: " + a.Buscar(40));
    a.Eliminar(50);
    Console.WriteLine("Inorden tras eliminar 50: " + string.Join(" ", a.Inorden()));
}

static void MostrarGrafo()
{
    var g = Grafo.Ejemplo();
    Console.WriteLine("LISTAS DE ADYACENCIA");
    for (int i = 0; i < g.Ciudades.Length; i++) Console.WriteLine(g.Ciudades[i] + ": " + g.Lista(i));
    Console.WriteLine("MATRIZ DE ADYACENCIA");
    var m = g.Matriz();
    Console.WriteLine("  A B C D E");
    for (int i = 0; i < 5; i++)
        Console.WriteLine(g.Ciudades[i] + " " + string.Join(" ", Enumerable.Range(0,5).Select(j => m[i,j]?.ToString() ?? "–")));
    var (d, prev, traza) = g.Dijkstra(0);
    Console.WriteLine("TRAZA | A | B | C | D | E");
    foreach (string paso in traza) Console.WriteLine(paso);
    Console.WriteLine("Ruta A-E: " + string.Join(" → ", Grafo.Camino(g.Ciudades, prev, d, 4)) + " = " + d[4]);
}

static class Pruebas
{
    private static int total;
    private static void Verificar(bool condicion, string nombre)
    {
        if (!condicion) throw new Exception("FALLÓ: " + nombre);
        total++;
        Console.WriteLine("OK " + nombre);
    }
    public static void Ejecutar()
    {
        var a = new ArbolABB();
        Verificar(!a.Buscar(1) && !a.Eliminar(1), "Árbol vacío");
        Verificar(a.Preorden().Length == 0 && a.Inorden().Length == 0 && a.Postorden().Length == 0, "Recorridos vacíos");
        foreach (int x in new[] { 50, 30, 70, 20, 40, 60, 80 }) Verificar(a.Insertar(x), "Insertar " + x);
        Verificar(!a.Insertar(30), "Rechazar duplicado");
        Verificar(a.Buscar(40) && !a.Buscar(99), "Búsqueda presente y ausente");
        Verificar(a.Preorden().SequenceEqual(new[] { 50,30,20,40,70,60,80 }), "Preorden inicial");
        Verificar(a.Inorden().SequenceEqual(new[] { 20,30,40,50,60,70,80 }), "Inorden inicial");
        Verificar(a.Postorden().SequenceEqual(new[] { 20,40,30,60,80,70,50 }), "Postorden inicial");
        Verificar(a.Eliminar(20) && !a.Buscar(20), "Eliminar hoja");
        Verificar(a.Eliminar(30) && a.Buscar(40), "Eliminar nodo con un hijo");
        Verificar(a.Eliminar(50) && !a.Buscar(50), "Eliminar raíz con dos hijos");
        Verificar(a.Inorden().SequenceEqual(new[] { 40,60,70,80 }), "Inorden tras eliminar");
        Verificar(a.Preorden().SequenceEqual(new[] { 60,40,70,80 }), "Preorden tras eliminar");
        Verificar(a.Postorden().SequenceEqual(new[] { 40,80,70,60 }), "Postorden tras eliminar");
        Verificar(!a.Eliminar(999), "Eliminar ausente");
        var pequeno = new ArbolABB();
        pequeno.Insertar(10);
        pequeno.Insertar(15);
        Verificar(pequeno.Eliminar(10) && pequeno.Raiz?.Valor == 15, "Eliminar raíz con hijo derecho");
        Verificar(pequeno.Eliminar(15) && pequeno.Raiz is null, "Eliminar último nodo");
        var sesgado = new ArbolABB();
        foreach (int x in new[] { 1, 2, 3, 4 }) sesgado.Insertar(x);
        Verificar(sesgado.Preorden().SequenceEqual(new[] { 1, 2, 3, 4 }), "Preorden árbol sesgado");
        Verificar(sesgado.Postorden().SequenceEqual(new[] { 4, 3, 2, 1 }), "Postorden árbol sesgado");
        var sucesor = new ArbolABB();
        foreach (int x in new[] { 50, 20, 80, 60, 70 }) sucesor.Insertar(x);
        Verificar(sucesor.Eliminar(50) && sucesor.Inorden().SequenceEqual(new[] { 20, 60, 70, 80 }),
            "Sucesor con hijo derecho");
        var g = Grafo.Ejemplo();
        var (d, prev, _) = g.Dijkstra(0);
        Verificar(d.SequenceEqual(new[] { 0,3,2,8,9 }), "Distancias Dijkstra");
        Verificar(Grafo.Camino(g.Ciudades,prev,d,4).SequenceEqual(new[] { "A","C","B","E" }), "Ruta mínima A-E");
        var m = g.Matriz();
        Verificar(m[0,1] == 4 && m[1,0] == 4 && m[0,3] is null, "Matriz simétrica y ausencia");
        var aislado = new Grafo(new[] { "X","Y" });
        var (di, pi, _) = aislado.Dijkstra(0);
        Verificar(di[1] == int.MaxValue && Grafo.Camino(aislado.Ciudades,pi,di,1).Length == 0, "Destino inaccesible");
        var (desdeE, anterioresE, _) = g.Dijkstra(4);
        Verificar(desdeE.SequenceEqual(new[] { 9, 6, 7, 2, 0 }), "Distancias desde E");
        Verificar(Grafo.Camino(g.Ciudades, anterioresE, desdeE, 0).SequenceEqual(new[] { "E", "B", "C", "A" }),
            "Ruta inversa E-A");
        Console.WriteLine($"RESULTADO: {total} pruebas correctas.");
    }
}
