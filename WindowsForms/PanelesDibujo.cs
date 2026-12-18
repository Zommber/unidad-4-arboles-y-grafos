using System.Drawing.Drawing2D;

namespace Unidad4Windows;

internal abstract class PanelDibujo : Panel
{
    protected PanelDibujo()
    {
        DoubleBuffered = true;
        BackColor = Color.FromArgb(245, 248, 251);
        ResizeRedraw = true;
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
    }
    protected static void DibujarNodo(Graphics g, PointF p, float radio, string texto, Color color)
    {
        var circulo = new RectangleF(p.X - radio, p.Y - radio, radio * 2, radio * 2);
        using var relleno = new SolidBrush(color);
        using var letra = new Font("Segoe UI", Math.Max(9, radio * 0.72f), FontStyle.Bold);
        using var blanco = new SolidBrush(Color.White);
        using var centro = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.FillEllipse(relleno, circulo);
        g.DrawString(texto, letra, blanco, circulo, centro);
    }
}

internal sealed class PanelArbol : PanelDibujo
{
    public Nodo? Raiz { get; set; }
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Raiz is null) { e.Graphics.DrawString("Árbol vacío", Font, Brushes.SlateGray, 16, 16); return; }
        var orden = new List<(Nodo Nodo, int Nivel)>();
        void Visitar(Nodo? n, int nivel)
        {
            if (n is null) return;
            Visitar(n.Izquierdo, nivel + 1);
            orden.Add((n, nivel));
            Visitar(n.Derecho, nivel + 1);
        }
        Visitar(Raiz, 0);
        int altura = orden.Max(x => x.Nivel);
        float margen = 32;
        float ancho = Math.Max(1, ClientSize.Width - 2 * margen);
        float alto = Math.Max(1, ClientSize.Height - 2 * margen);
        float radio = Math.Max(9, Math.Min(23, ancho / (orden.Count + 1) * 0.42f));
        var puntos = new Dictionary<Nodo, PointF>();
        for (int i = 0; i < orden.Count; i++)
            puntos[orden[i].Nodo] = new PointF(margen + ancho * (i + 1) / (orden.Count + 1),
                margen + alto * orden[i].Nivel / Math.Max(1, altura));
        using var linea = new Pen(Color.SlateGray, 2);
        foreach (var (n, _) in orden)
        {
            if (n.Izquierdo is not null) e.Graphics.DrawLine(linea, puntos[n], puntos[n.Izquierdo]);
            if (n.Derecho is not null) e.Graphics.DrawLine(linea, puntos[n], puntos[n.Derecho]);
        }
        foreach (var (n, _) in orden)
            DibujarNodo(e.Graphics, puntos[n], radio, n.Valor.ToString(),
                n == Raiz ? Color.Teal : Color.FromArgb(30, 54, 79));
    }
}

internal sealed class PanelGrafo : PanelDibujo
{
    private readonly Grafo grafo = Grafo.Ejemplo();
    public string[] Ruta { get; set; } = Array.Empty<string>();
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        float w = Math.Max(1, ClientSize.Width - 60), h = Math.Max(1, ClientSize.Height - 60);
        PointF P(float x, float y) => new(30 + x * w, 30 + y * h);
        PointF[] p = { P(.08f,.5f), P(.34f,.12f), P(.34f,.88f), P(.65f,.12f), P(.91f,.74f) };
        var m = grafo.Matriz();
        using var normal = new Pen(Color.FromArgb(154, 171, 186), 2);
        using var destacada = new Pen(Color.Teal, 4);
        using var fondo = new SolidBrush(Color.FromArgb(245, 248, 251));
        using var centro = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        for (int i = 0; i < p.Length; i++)
            for (int j = i + 1; j < p.Length; j++)
            {
                if (m[i,j] is not int peso) continue;
                bool enRuta = Enumerable.Range(0, Math.Max(0, Ruta.Length - 1)).Any(k =>
                    (Ruta[k] == grafo.Ciudades[i] && Ruta[k+1] == grafo.Ciudades[j]) ||
                    (Ruta[k] == grafo.Ciudades[j] && Ruta[k+1] == grafo.Ciudades[i]));
                e.Graphics.DrawLine(enRuta ? destacada : normal, p[i], p[j]);
                float x = (p[i].X + p[j].X) / 2, y = (p[i].Y + p[j].Y) / 2;
                var etiqueta = new RectangleF(x - 13, y - 11, 26, 22);
                e.Graphics.FillRectangle(fondo, etiqueta);
                e.Graphics.DrawString(peso.ToString(), Font, Brushes.DarkSlateGray, etiqueta, centro);
            }
        for (int i = 0; i < p.Length; i++)
            DibujarNodo(e.Graphics, p[i], 22, grafo.Ciudades[i],
                Ruta.Contains(grafo.Ciudades[i]) ? Color.Teal : Color.FromArgb(30, 54, 79));
    }
}
