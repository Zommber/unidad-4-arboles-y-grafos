# Notas técnicas

## Árbol binario de búsqueda

Cada nodo guarda una clave entera y referencias a sus hijos. Las claves del subárbol izquierdo son menores que la clave del nodo y las del derecho son mayores. La inserción rechaza duplicados.

La eliminación contempla hojas, nodos con un hijo y nodos con dos hijos. En el último caso se utiliza el sucesor inorden, que es la menor clave del subárbol derecho.

Preorden visita raíz, izquierda y derecha. Inorden visita izquierda, raíz y derecha. Postorden visita izquierda, derecha y raíz.

La búsqueda, inserción y eliminación requieren O(h) tiempo para una altura h. En un árbol degenerado, h puede ser n − 1. Cada recorrido visita n nodos y requiere O(n) tiempo. Las llamadas recursivas de eliminación y recorrido utilizan hasta O(h) espacio de pila.

## Grafo y Dijkstra

La red de ejemplo es no dirigida. Sus ocho aristas son A–B (4), A–C (2), B–C (1), B–D (5), B–E (6), C–D (8), C–E (10) y D–E (2).

La implementación guarda listas de vecinos. La matriz se genera a partir de ellas y usa null para indicar ausencia de arista. La diagonal contiene cero.

Dijkstra selecciona el vértice pendiente con menor distancia provisional y actualiza las distancias de sus vecinos cuando encuentra un costo menor. El arreglo de predecesores permite reconstruir la ruta. La selección lineal da un tiempo O(V² + E) y el grafo exige pesos enteros positivos en esta implementación.

| Fijado | A | B | C | D | E |
|---|---:|---:|---:|---:|---:|
| Inicial | 0 | ∞ | ∞ | ∞ | ∞ |
| A | 0 | 4 | 2 | ∞ | ∞ |
| C | 0 | 3 | 2 | 10 | 12 |
| B | 0 | 3 | 2 | 8 | 9 |
| D | 0 | 3 | 2 | 8 | 9 |
| E | 0 | 3 | 2 | 8 | 9 |

La ruta A → C → B → E suma 9 unidades de costo. El ejemplo supone costos fijos y aditivos.
