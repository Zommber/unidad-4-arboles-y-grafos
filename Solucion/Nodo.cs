public sealed class Nodo
{
    public int Valor { get; }
    public Nodo? Izquierdo { get; internal set; }
    public Nodo? Derecho { get; internal set; }
    public Nodo(int valor) => Valor = valor;
}
