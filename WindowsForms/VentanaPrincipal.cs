namespace Unidad4Windows;

public partial class VentanaPrincipal : Form
{
    private ArbolABB arbol = new();
    private readonly Grafo grafo = Grafo.Ejemplo();

    public VentanaPrincipal()
    {
        InitializeComponent();
        if (System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime)
            return;
        insertar.Click += (_, _) => Operar("insertar");
        buscar.Click += (_, _) => Operar("buscar");
        eliminar.Click += (_, _) => Operar("eliminar");
        recorridos.Click += (_, _) => MostrarArbol();
        ejemplo.Click += (_, _) => CargarEjemplo();
        vaciar.Click += (_, _) => { arbol = new(); MostrarArbol("Árbol vacío."); };
        calcular.Click += (_, _) => CalcularRuta();
        matriz.Click += (_, _) => MostrarMatriz();
        numero.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter) { Operar("insertar"); e.SuppressKeyPress = true; }
        };
        origen.Items.AddRange(grafo.Ciudades);
        destino.Items.AddRange(grafo.Ciudades);
        origen.SelectedIndex = 0;
        destino.SelectedIndex = 4;
        CargarEjemplo();
        CalcularRuta();
    }

    private void CargarEjemplo()
    {
        arbol = new();
        foreach (int n in new[] { 50, 30, 70, 20, 40, 60, 80 }) arbol.Insertar(n);
        MostrarArbol("Árbol de ejemplo cargado.");
    }

    private void Operar(string operacion)
    {
        if (!int.TryParse(numero.Text, out int n)) { salidaArbol.Text = "Escribe un número entero."; return; }
        string mensaje = operacion switch
        {
            "insertar" => arbol.Insertar(n) ? "Número insertado." : "La clave ya existe.",
            "buscar" => arbol.Buscar(n) ? "Número encontrado." : "Número no encontrado.",
            _ => arbol.Eliminar(n) ? "Número eliminado." : "Número no encontrado."
        };
        MostrarArbol(mensaje);
    }

    private void MostrarArbol(string mensaje = "Recorridos")
    {
        dibujoArbol.Raiz = arbol.Raiz;
        dibujoArbol.Invalidate();
        salidaArbol.Text = mensaje + Environment.NewLine +
            "Preorden:  " + string.Join(" ", arbol.Preorden()) + Environment.NewLine +
            "Inorden:   " + string.Join(" ", arbol.Inorden()) + Environment.NewLine +
            "Postorden: " + string.Join(" ", arbol.Postorden());
    }

    private void CalcularRuta()
    {
        int a = origen.SelectedIndex, b = destino.SelectedIndex;
        if (a < 0 || b < 0) return;
        var (d, prev, traza) = grafo.Dijkstra(a);
        string[] ruta = Grafo.Camino(grafo.Ciudades, prev, d, b);
        dibujoGrafo.Ruta = ruta;
        dibujoGrafo.Invalidate();
        salidaGrafo.Text = (ruta.Length == 0 ? "No existe ruta." :
            "Ruta: " + string.Join(" → ", ruta) + " | Costo: " + d[b]) +
            Environment.NewLine + "Traza | " + string.Join(" | ", grafo.Ciudades) +
            Environment.NewLine + string.Join(Environment.NewLine, traza);
    }

    private void MostrarMatriz()
    {
        var m = grafo.Matriz();
        var lineas = new List<string> { "Matriz de pesos", "    " + string.Join("  ", grafo.Ciudades) };
        for (int i = 0; i < grafo.Ciudades.Length; i++)
            lineas.Add(grafo.Ciudades[i] + "   " + string.Join("  ", Enumerable.Range(0, grafo.Ciudades.Length)
                .Select(j => (m[i,j]?.ToString() ?? "–").PadLeft(2))));
        lineas.Add("Listas de adyacencia");
        for (int i = 0; i < grafo.Ciudades.Length; i++) lineas.Add(grafo.Ciudades[i] + ": " + grafo.Lista(i));
        salidaGrafo.Text = string.Join(Environment.NewLine, lineas);
    }
}
