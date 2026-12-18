public sealed class ArbolABB
{
    public Nodo? Raiz { get; private set; }

    public bool Insertar(int valor)
    {
        if (Raiz is null) { Raiz = new Nodo(valor); return true; }
        Nodo actual = Raiz;
        while (true)
        {
            if (valor == actual.Valor) return false;
            if (valor < actual.Valor)
            {
                if (actual.Izquierdo is null) { actual.Izquierdo = new Nodo(valor); return true; }
                actual = actual.Izquierdo;
            }
            else
            {
                if (actual.Derecho is null) { actual.Derecho = new Nodo(valor); return true; }
                actual = actual.Derecho;
            }
        }
    }

    public bool Buscar(int valor)
    {
        Nodo? actual = Raiz;
        while (actual is not null)
        {
            if (valor == actual.Valor) return true;
            actual = valor < actual.Valor ? actual.Izquierdo : actual.Derecho;
        }
        return false;
    }

    public bool Eliminar(int valor)
    {
        bool eliminado = false;
        Raiz = EliminarNodo(Raiz, valor, ref eliminado);
        return eliminado;
    }

    private static Nodo? EliminarNodo(Nodo? nodo, int valor, ref bool eliminado)
    {
        if (nodo is null) return null;
        if (valor < nodo.Valor) nodo.Izquierdo = EliminarNodo(nodo.Izquierdo, valor, ref eliminado);
        else if (valor > nodo.Valor) nodo.Derecho = EliminarNodo(nodo.Derecho, valor, ref eliminado);
        else
        {
            eliminado = true;
            if (nodo.Izquierdo is null) return nodo.Derecho;
            if (nodo.Derecho is null) return nodo.Izquierdo;
            // Sustituir por un nodo con la clave del sucesor inorden.
            Nodo sucesor = nodo.Derecho;
            while (sucesor.Izquierdo is not null) sucesor = sucesor.Izquierdo;
            var reemplazo = new Nodo(sucesor.Valor) { Izquierdo = nodo.Izquierdo };
            reemplazo.Derecho = EliminarNodo(nodo.Derecho, sucesor.Valor, ref eliminado);
            return reemplazo;
        }
        return nodo;
    }

    public int[] Preorden() => Recorrer(0);
    public int[] Inorden() => Recorrer(1);
    public int[] Postorden() => Recorrer(2);
    private int[] Recorrer(int orden)
    {
        var salida = new List<int>();
        void Visitar(Nodo? n)
        {
            if (n is null) return;
            if (orden == 0) salida.Add(n.Valor);
            Visitar(n.Izquierdo);
            if (orden == 1) salida.Add(n.Valor);
            Visitar(n.Derecho);
            if (orden == 2) salida.Add(n.Valor);
        }
        Visitar(Raiz);
        return salida.ToArray();
    }
}
