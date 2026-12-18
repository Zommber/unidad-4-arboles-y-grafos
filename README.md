# Unidad 4 — Árboles y grafos

Prácticas de estructuras no lineales en C# y material de exposición.

## Contenido

- `Solucion/` — árbol binario de búsqueda, grafo ponderado y Dijkstra.
- `WindowsForms/` — aplicación de escritorio con interfaz gráfica.
- `Presentaciones/` — organizadores gráficos e informe de grafos en PowerPoint.
- `Documentacion/` — guiones de exposición y reporte de pruebas.

## Ejecutar

### Windows Forms

En Windows, abre `Unidad4.sln` con Visual Studio y selecciona `WindowsForms` como proyecto de inicio. También puedes ejecutar desde la raíz del repositorio

```bash
dotnet run --project WindowsForms
```

La ventana incluye una pestaña para insertar, buscar y eliminar nodos con el árbol dibujado, y otra para seleccionar ciudades, calcular rutas y ver la traza de Dijkstra. Requiere el SDK de .NET 8 y Windows Desktop Runtime 8.

En Visual Studio, abre `VentanaPrincipal.cs` con la opción **Ver diseñador**. Los controles están definidos en `VentanaPrincipal.Designer.cs` y los eventos en `VentanaPrincipal.cs`.

### Consola

Se requiere el SDK de .NET 8 o compatible. Desde la carpeta `Solucion`:

```bash
dotnet run
```

Se abrirá un menú interactivo para insertar, buscar y eliminar números, mostrar recorridos y calcular rutas entre ciudades. La opción 5 carga el árbol de ejemplo y la opción 7 solicita origen y destino.

También puedes ejecutar las demostraciones directamente

```bash
dotnet run -- --arbol
dotnet run -- --pruebas
dotnet run -- --grafo
```

## Resultados

Las 32 comprobaciones automáticas finalizaron correctamente. La presentación original recoge las 25 comprobaciones iniciales; se añadieron 7 casos. El ABB crea nodos dinámicamente y rechaza claves duplicadas. Los recorridos se verifican antes y después de eliminar la raíz.

La red hipotética contiene cinco ciudades y ocho aristas no dirigidas. Dijkstra obtiene la ruta A → C → B → E con costo 9. El programa muestra la matriz, las listas de adyacencia y la traza.

## Exposición

Los guiones corresponden a las tareas 4.1, 4.2 y 4.3. Los enlaces de YouTube se incorporarán después de grabar y publicar los videos desde el canal del alumno.

