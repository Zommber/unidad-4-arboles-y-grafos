public sealed class Grafo
{
    public string[] Ciudades { get; }
    private readonly List<(int Destino, int Peso)>[] vecinos;
    public Grafo(string[] ciudades)
    {
        Ciudades = ciudades.ToArray();
        vecinos = ciudades.Select(_ => new List<(int, int)>()).ToArray();
    }
    public void Conectar(int a, int b, int peso)
    {
        if (peso <= 0 || a == b) throw new ArgumentException("Se requieren pesos positivos y vértices distintos.");
        if (vecinos[a].Any(v => v.Destino == b)) throw new ArgumentException("Arista duplicada.");
        vecinos[a].Add((b, peso));
        vecinos[b].Add((a, peso));
    }
    public int?[,] Matriz()
    {
        var m = new int?[Ciudades.Length, Ciudades.Length];
        for (int i = 0; i < Ciudades.Length; i++)
        {
            m[i,i] = 0;
            foreach (var v in vecinos[i]) m[i,v.Destino] = v.Peso;
        }
        return m;
    }
    public string Lista(int i) => string.Join(", ", vecinos[i].OrderBy(v => v.Destino)
        .Select(v => $"{Ciudades[v.Destino]}({v.Peso})"));
    public (int[] Distancias, int[] Anteriores, List<string> Traza) Dijkstra(int origen)
    {
        int n = Ciudades.Length;
        int[] d = Enumerable.Repeat(int.MaxValue, n).ToArray();
        int[] anterior = Enumerable.Repeat(-1, n).ToArray();
        bool[] fijo = new bool[n];
        var traza = new List<string>();
        d[origen] = 0;
        for (int paso = 0; paso < n; paso++)
        {
            int u = -1;
            for (int i = 0; i < n; i++)
                if (!fijo[i] && d[i] != int.MaxValue && (u == -1 || d[i] < d[u])) u = i;
            if (u == -1) break;
            fijo[u] = true;
            foreach (var (v, peso) in vecinos[u])
            {
                if (fijo[v]) continue;
                int candidato = checked(d[u] + peso);
                if (candidato < d[v]) { d[v] = candidato; anterior[v] = u; }
            }
            traza.Add($"{Ciudades[u]} | " + string.Join(" | ", d.Select(x => x == int.MaxValue ? "∞" : x.ToString())));
        }
        return (d, anterior, traza);
    }
    public static string[] Camino(string[] ciudades, int[] anteriores, int[] distancias, int destino)
    {
        if (distancias[destino] == int.MaxValue) return Array.Empty<string>();
        var ruta = new List<string>();
        for (int i = destino; i != -1; i = anteriores[i]) ruta.Add(ciudades[i]);
        ruta.Reverse();
        return ruta.ToArray();
    }
    public static Grafo Ejemplo()
    {
        var g = new Grafo(new[] { "A", "B", "C", "D", "E" });
        foreach (var (a,b,p) in new[] { (0,1,4), (0,2,2), (1,2,1), (1,3,5), (2,3,8), (2,4,10), (3,4,2), (1,4,6) })
            g.Conectar(a,b,p);
        return g;
    }
}
