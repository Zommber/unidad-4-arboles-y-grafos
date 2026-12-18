namespace Unidad4Windows;

public sealed class VentanaPrincipal : Form
{
    private ArbolABB arbol = new();
    private readonly Grafo grafo = Grafo.Ejemplo();
    private readonly PanelArbol dibujoArbol = new() { Dock = DockStyle.Fill };
    private readonly PanelGrafo dibujoGrafo = new() { Dock = DockStyle.Fill };
    private readonly TextBox numero = new() { Width = 100 };
    private readonly TextBox salidaArbol = CrearSalida();
    private readonly TextBox salidaGrafo = CrearSalida();
    private readonly ComboBox origen = CrearSelector();
    private readonly ComboBox destino = CrearSelector();

    public VentanaPrincipal()
    {
        Text = "Unidad 4 | Árboles y grafos";
        ClientSize = new Size(1050, 720);
        MinimumSize = new Size(800, 560);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10);
        var tabs = new TabControl { Dock = DockStyle.Fill };
        var tabArbol = new TabPage("Árbol binario de búsqueda");
        var tabGrafo = new TabPage("Grafo y Dijkstra");
        tabs.TabPages.AddRange(new[] { tabArbol, tabGrafo });
        Controls.Add(tabs);
        CrearVistaArbol(tabArbol);
        CrearVistaGrafo(tabGrafo);
        CargarEjemplo();
        CalcularRuta();
    }

    private static TextBox CrearSalida() => new()
    {
        Dock = DockStyle.Fill, Multiline = true, ReadOnly = true,
        ScrollBars = ScrollBars.Vertical, BackColor = Color.White,
        Font = new Font("Consolas", 10)
    };

    private static ComboBox CrearSelector() => new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList, Width = 65
    };

    private static Button Boton(string texto, Action accion)
    {
        var b = new Button { Text = texto, AutoSize = true, Margin = new Padding(5) };
        b.Click += (_, _) => accion();
        return b;
    }

    private static TableLayoutPanel Diseno(TabPage pagina, Control barra, Control dibujo, Control salida)
    {
        var tabla = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(8)
        };
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        tabla.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 70));
        tabla.RowStyles.Add(new RowStyle(SizeType.Percent, 30));
        tabla.Controls.Add(barra, 0, 0);
        tabla.Controls.Add(dibujo, 0, 1);
        tabla.Controls.Add(salida, 0, 2);
        pagina.Controls.Add(tabla);
        return tabla;
    }

    private void CrearVistaArbol(TabPage pagina)
    {
        var barra = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true };
        barra.Controls.Add(new Label { Text = "Número", AutoSize = true, Margin = new Padding(5, 10, 3, 3) });
        barra.Controls.Add(numero);
        barra.Controls.Add(Boton("Insertar", () => Operar("insertar")));
        barra.Controls.Add(Boton("Buscar", () => Operar("buscar")));
        barra.Controls.Add(Boton("Eliminar", () => Operar("eliminar")));
        barra.Controls.Add(Boton("Recorridos", () => MostrarArbol()));
        barra.Controls.Add(Boton("Ejemplo", CargarEjemplo));
        barra.Controls.Add(Boton("Vaciar", () => { arbol = new(); MostrarArbol(); }));
        Diseno(pagina, barra, dibujoArbol, salidaArbol);
        numero.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter) { Operar("insertar"); e.SuppressKeyPress = true; }
        };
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

    private void CargarEjemplo()
    {
        arbol = new();
        foreach (int n in new[] { 50, 30, 70, 20, 40, 60, 80 }) arbol.Insertar(n);
        MostrarArbol("Árbol de ejemplo cargado.");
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

    private void CrearVistaGrafo(TabPage pagina)
    {
        var barra = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true };
        origen.Items.AddRange(grafo.Ciudades);
        destino.Items.AddRange(grafo.Ciudades);
        origen.SelectedIndex = 0;
        destino.SelectedIndex = 4;
        barra.Controls.Add(new Label { Text = "Origen", AutoSize = true, Margin = new Padding(5, 10, 3, 3) });
        barra.Controls.Add(origen);
        barra.Controls.Add(new Label { Text = "Destino", AutoSize = true, Margin = new Padding(5, 10, 3, 3) });
        barra.Controls.Add(destino);
        barra.Controls.Add(Boton("Calcular ruta", CalcularRuta));
        barra.Controls.Add(Boton("Matriz y listas", MostrarMatriz));
        Diseno(pagina, barra, dibujoGrafo, salidaGrafo);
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
