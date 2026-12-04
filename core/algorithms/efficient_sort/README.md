# Efficient Sort — C\#

Implementación de la especificación [08_Efficient_Sort](https://yorche3.github.io/programming_languages/core/algorithms/08_Efficient_Sort/) en **C# (.NET 10)**, usando **xUnit** como framework de pruebas unitarias.

Implementa manualmente cuatro algoritmos de ordenamiento por comparación sobre secuencias de enteros (`int[]?`): **Quick Sort** (Hoare), **Merge Sort** (top-down), **Heap Sort** (max-heap plano) y **Red-Black Tree Sort** (LLRB 2-3 con contador de duplicados sobre `RedBlackNode` y `RedBlackTree` propios), además de la superficie mínima de inspección y paso para verificar las invariantes en `EfficientSort.Tests`.

Implementation of the [08_Efficient_Sort](https://yorche3.github.io/programming_languages/core/algorithms/08_Efficient_Sort/) specification in **C# (.NET 10)**, using **xUnit** as the unit testing framework.

Manually implements four comparison-based sorting algorithms over integer sequences (`int[]?`): **Quick Sort** (Hoare), **Merge Sort** (top-down), **Heap Sort** (flat max-heap), and **Red-Black Tree Sort** (2-3 LLRB with duplicate counts on custom `RedBlackNode` and `RedBlackTree`), along with the minimal step and inspection surface to verify invariants in `EfficientSort.Tests`.

---

## 📂 Archivos y estructura / Files & Structure

| Archivo / Directory | Propósito / Purpose |
|---|---|
| [`EfficientSort.slnx`](EfficientSort.slnx) | Archivo de solución .NET — referencia los proyectos `src/` y `test/` / .NET solution file — references `src/` and `test/` projects |
| [`src/EfficientSort/EfficientSort.cs`](src/EfficientSort/EfficientSort.cs) | Clase estática `EfficientSort` — `QuickSort`, `MergeSort`, `HeapSort`, `RedBlackTreeSort` y helpers de paso e inspección (`HeapBuild`, `SiftDown`, `RbEmpty`, `RbRoot`, `RbInsert`, `RbToSequence`) / Static class `EfficientSort` — four sorting algorithms plus step and inspection helpers |
| [`src/EfficientSort/RedBlackNode.cs`](src/EfficientSort/RedBlackNode.cs) | Clase sellada `RedBlackNode` — nodo LLRB propio con `Key`, `Count`, `IsRed`, `Left` y `Right` (`public get; internal set;`) / Sealed class `RedBlackNode` — custom LLRB node with `Key`, `Count`, `IsRed`, `Left`, and `Right` |
| [`src/EfficientSort/RedBlackTree.cs`](src/EfficientSort/RedBlackTree.cs) | Clase sellada `RedBlackTree` — envoltorio opaco del árbol con `internal RedBlackNode? Root` / Sealed class `RedBlackTree` — opaque tree wrapper with `internal RedBlackNode? Root` |
| [`src/EfficientSort/EfficientSort.csproj`](src/EfficientSort/EfficientSort.csproj) | Proyecto de biblioteca de clases — target `net10.0` con `<Nullable>enable</Nullable>` / Class library project — target `net10.0` with `<Nullable>enable</Nullable>` |
| [`test/EfficientSort.Tests/EfficientSortTests.cs`](test/EfficientSort.Tests/EfficientSortTests.cs) | Suite xUnit — 10 métodos (`[Fact]` y `[Theory]`, 35 ejecuciones en total) que validan ordenamiento, propiedad, ausencia, heap e invariantes LLRB / xUnit suite — 10 methods (`[Fact]` and `[Theory]`, 35 total runs) verifying sorting, ownership, absence, heap, and LLRB invariants |
| [`test/EfficientSort.Tests/EfficientSort.Tests.csproj`](test/EfficientSort.Tests/EfficientSort.Tests.csproj) | Proyecto de tests xUnit — referencia `EfficientSort.csproj` / xUnit test project — references `EfficientSort.csproj` |
| [`.gitignore`](.gitignore) | Ignora `bin/`, `obj/`, `.vs/`, caché de NuGet y archivos locales / Ignores `bin/`, `obj/`, `.vs/`, NuGet cache, and local files |

**Estructura de directorios / Directory structure:**

```text
efficient_sort/
├── .gitignore
├── EfficientSort.slnx
├── README.md
├── src/
│   └── EfficientSort/
│       ├── EfficientSort.cs
│       ├── EfficientSort.csproj
│       ├── RedBlackNode.cs
│       └── RedBlackTree.cs
└── test/
    └── EfficientSort.Tests/
        ├── EfficientSort.Tests.csproj
        └── EfficientSortTests.cs
```

> **Nota de desviación / Deviation note:**  
> **ES:** La especificación propone un archivo único `src/efficient_sort.ext`, `test/efficient_sort_test.ext` y `run_tests.ext`. Siguiendo la convención idiomática de C# (.NET) observada en [`data_structures_basics`](../data_structures_basics/README.md) y [`numbers`](../../foundations/numbers/README.md), cada tipo público reside en su propio archivo (`EfficientSort.cs`, `RedBlackNode.cs`, `RedBlackTree.cs`) dentro del proyecto de biblioteca `src/EfficientSort/`, y la suite vive en el proyecto xUnit `test/EfficientSort.Tests/`, coordinados por `EfficientSort.slnx`. No se crea `run_tests` manual porque `dotnet test` descubre y ejecuta automáticamente todos los `[Fact]` y `[Theory]`.  
> **EN:** The specification suggests a single `src/efficient_sort.ext`, `test/efficient_sort_test.ext`, and `run_tests.ext`. Following the idiomatic C# (.NET) convention observed in [`data_structures_basics`](../data_structures_basics/README.md) and [`numbers`](../../foundations/numbers/README.md), each public type resides in its own file (`EfficientSort.cs`, `RedBlackNode.cs`, `RedBlackTree.cs`) under the `src/EfficientSort/` library project, and the suite lives in the `test/EfficientSort.Tests/` xUnit project, coordinated by `EfficientSort.slnx`. A manual `run_tests` runner is not needed because `dotnet test` automatically discovers and runs all `[Fact]` and `[Theory]` cases.

---

## 🛠️ Enfoque y construcción / Approach & Build

**ES:** Solución .NET (`.slnx`) que agrupa una biblioteca de clases y un proyecto de pruebas xUnit, siguiendo el patrón de proyecto de [`data_structures_basics`](../data_structures_basics/README.md) y el uso de pruebas parametrizadas de xUnit. La implementación evita excepciones para validación de entradas y utiliza tipos de referencia anulables (`int[]?`, `RedBlackTree?`, `RedBlackNode?`) para distinguir ausencia (`null`) de secuencias vacías (`[]`).

**EN:** .NET solution (`.slnx`) grouping a class library and an xUnit test project, following the project layout of [`data_structures_basics`](../data_structures_basics/README.md) and parameterized xUnit testing. The implementation avoids exceptions for input validation and uses nullable reference types (`int[]?`, `RedBlackTree?`, `RedBlackNode?`) to distinguish absence (`null`) from empty sequences (`[]`).

```bash
dotnet new sln -n EfficientSort --format slnx
dotnet new classlib -n EfficientSort -o src/EfficientSort
dotnet new xunit -n EfficientSort.Tests -o test/EfficientSort.Tests
dotnet sln EfficientSort.slnx add src/EfficientSort/EfficientSort.csproj
dotnet sln EfficientSort.slnx add test/EfficientSort.Tests/EfficientSort.Tests.csproj
```

---

## 📄 Configuración clave / Key Configuration

### `src/EfficientSort/EfficientSort.csproj`

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

</Project>
```

### `test/EfficientSort.Tests/EfficientSort.Tests.csproj`

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <IsPackable>false</IsPackable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="coverlet.collector" Version="6.0.4" />
    <PackageReference Include="Microsoft.NET.Test.Sdk" Version="17.14.1" />
    <PackageReference Include="xunit" Version="2.9.3" />
    <PackageReference Include="xunit.runner.visualstudio" Version="3.1.4" />
  </ItemGroup>

  <ItemGroup>
    <Using Include="Xunit" />
  </ItemGroup>

  <ItemGroup>
    <ProjectReference Include="..\..\src\EfficientSort\EfficientSort.csproj" />
  </ItemGroup>

</Project>
```

---

## 🚀 Compilación y ejecución / Build & Run

```bash
dotnet --version
dotnet build EfficientSort.slnx -warnaserror
dotnet test EfficientSort.slnx
```

**Salida real / Actual output:**

```text
10.0.115
  Determining projects to restore...
  All projects are up-to-date for restore.
  EfficientSort -> ~/programming_languages/csharp/core/algorithms/efficient_sort/src/EfficientSort/bin/Debug/net10.0/EfficientSort.dll
  EfficientSort.Tests -> ~/programming_languages/csharp/core/algorithms/efficient_sort/test/EfficientSort.Tests/bin/Debug/net10.0/EfficientSort.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.46
  Determining projects to restore...
  All projects are up-to-date for restore.
  EfficientSort -> ~/programming_languages/csharp/core/algorithms/efficient_sort/src/EfficientSort/bin/Debug/net10.0/EfficientSort.dll
  EfficientSort.Tests -> ~/programming_languages/csharp/core/algorithms/efficient_sort/test/EfficientSort.Tests/bin/Debug/net10.0/EfficientSort.Tests.dll
Test run for ~/programming_languages/csharp/core/algorithms/efficient_sort/test/EfficientSort.Tests/bin/Debug/net10.0/EfficientSort.Tests.dll (.NETCoreApp,Version=v10.0)
VSTest version 18.0.2 (x64)

Starting test execution, please wait...
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:    35, Skipped:     0, Total:    35, Duration: 49 ms - EfficientSort.Tests.dll (net10.0)
```

---

## 🧠 Algoritmos y operaciones / Algorithms & Operations

| Operación / Operation | Entrada → salida / Input → output | Complejidad / Complexity | Notas / Notes |
|---|---|---|---|
| `QuickSort(arr)` | `int[]? → int[]?` | $O(n \log n)$ prom. / avg, $O(n^2)$ peor / worst; aux $O(\log n)$ pila / stack | Ordena *in-place* (Hoare, pivote central, recursión en partición menor) y devuelve la misma referencia `arr`, o `null` si `arr == null` / Sorts in-place and returns same `arr` reference, or `null` if `arr == null` |
| `MergeSort(arr)` | `int[]? → int[]?` | $O(n \log n)$ todos los casos / all cases; aux $O(n)$ buffer + $O(n)$ salida / output | Estable (`<=`). Clona `arr` una vez (`result`) y usa un único buffer `buf` en lugar de `slice` por llamada; no altera `arr` / Stable (`<=`). Clones `arr` once (`result`) and uses a single `buf` instead of per-call slices; preserves `arr` |
| `HeapSort(arr)` | `int[]? → int[]?` | $O(n \log n)$ peor / worst; aux $O(1)$ | Max-heap plano implícito *in-place* con construcción bottom-up `O(n)` y `SiftDownImpl` iterativo; devuelve `arr` o `null` / In-place implicit flat max-heap with `O(n)` bottom-up build and iterative `SiftDownImpl`; returns `arr` or `null` |
| `RedBlackTreeSort(arr)` | `int[]? → int[]?` | $O(n \log(d+1))$ inserción + $\Theta(n)$ emisión; aux $O(d)$ árbol + $O(n)$ salida | Inserta en LLRB 2-3 con `Count` por clave y emite in-order en un nuevo `int[]`; no altera `arr` / Inserts into counted 2-3 LLRB and emits in-order to a new `int[]`; preserves `arr` |
| `HeapBuild(arr)` | `int[]? → int[]?` | $O(n)$ | Superficie de prueba: construye max-heap bottom-up *in-place* / Test surface: builds max-heap bottom-up in-place |
| `SiftDown(arr, n, root)` | `(int[]?, int, int) → int[]?` | $O(\log n)$ | Superficie de prueba: valida `0 <= root < n <= arr.Length` antes de mutar; devuelve `null` sin mutar si es inválido / Test surface: validates bounds before mutation; returns `null` without mutating if invalid |
| `RbEmpty()` | `() → RedBlackTree?` | $O(1)$ | Superficie de prueba: crea `RedBlackTree` vacío (`Root = null`) / Test surface: creates empty `RedBlackTree` (`Root = null`) |
| `RbRoot(tree)` | `RedBlackTree? → RedBlackNode?` | $O(1)$ | Superficie de prueba: inspector de solo lectura de la raíz / Test surface: read-only root inspector |
| `RbInsert(tree, value)` | `(RedBlackTree?, int) → RedBlackTree?` | $O(\log(d+1))$ | Superficie de prueba: inserción LLRB completa con ennegrecimiento de raíz / Test surface: full LLRB insertion with root blackening |
| `RbToSequence(tree)` | `RedBlackTree? → int[]?` | $\Theta(n)$ | Superficie de prueba: emisión in-order repitiendo `Key` según `Count` en `List<int>` / Test surface: in-order emission repeating `Key` by `Count` into `List<int>` |

### Explicación teórica y ejemplo razonado / Theoretical explanation and worked example

- **Quick Sort (Hoare):**
  - **ES:** Separa elementos menores o iguales que un pivote central a la izquierda y mayores o iguales a la derecha mediante dos punteros (`i`, `j`) que avanzan hasta cruzarse (`i >= j`). Ambos índices avanzan tras cada intercambio incluso con duplicados, garantizando progreso. `QuickHelp` recurre solo sobre la partición más pequeña e itera sobre la mayor, manteniendo la invariante de que todo elemento fuera de `[low, high]` ya está particionado respecto a sus ancestros, terminando cuando `low >= high` con pila acotada a $O(\log n)$.
  - **EN:** Partitions values `<= pivot` to the left and `>= pivot` to the right using two converging pointers (`i`, `j`) until `i >= j`. Advancing both indices after every swap prevents stalling on duplicates. `QuickHelp` recurses only on the smaller partition and loops on the larger one, preserving the partition invariant until `low >= high` with $O(\log n)$ worst-case stack space.
  - **Ejemplo / Example (`[2, 3, 1]`):** `pivot = arr[1] = 3`. `i` avanza a `1` (`3 >= 3`), `j` queda en `2` (`1 <= 3`); se intercambian `3` y `1` → `[2, 1, 3]`, `i = 2, j = 1` (`i >= j`), devuelve frontera `p = 1`. Luego ordena `[2, 1]` → `[1, 2, 3]`.

- **Merge Sort (Top-down):**
  - **ES:** Divide el rango `[low, high]` por la mitad hasta subarreglos de longitud $\le 1$ (trivialmente ordenados) y fusiona dos subarreglos ordenados tomando siempre el menor frente (`arr[i] <= arr[j]`), prefiriendo la izquierda en igualdad para conservar estabilidad. La invariante de `MergeRuns` garantiza que `buf[low..k-1]` contiene los elementos ya consumidos en orden ascendente; al agotarse ambos rangos, el subarreglo completo queda ordenado y con igual multiplicidad.
  - **EN:** Halves `[low, high]` recursively until base slices of length $\le 1$, then merges two sorted runs by always picking the smaller front (`arr[i] <= arr[j]`), preferring the left on ties for stability. `MergeRuns` maintains that `buf[low..k-1]` is sorted and holds all consumed items; exhausting both runs proves order and multiplicity in $O(n \log n)$ time and $O(n)$ auxiliary buffer space.
  - **Ejemplo / Example (`[4, 1, 3, 2]`):** Se clona en `result`. Se divide en `[4, 1]` → `[1, 4]` y `[3, 2]` → `[2, 3]`. `MergeRuns` compara cabezas (`1 < 2`, `4 > 2`, `4 > 3`, resta `4`) y copia `buf` a `result` → `[1, 2, 3, 4]`.

- **Heap Sort (Max-heap plano):**
  - **ES:** Representa un árbol binario completo implícito en `int[]` (hijos en `2*cur + 1` y `2*cur + 2`), donde cada padre es $\ge$ sus hijos. `HeapBuild` aplica `SiftDownImpl` de abajo arriba desde `n/2 - 1` hasta `0` en $O(n)$. Luego, en cada extracción se intercambia la raíz máxima `arr[0]` con el último elemento activo `arr[i]` y se repara `[0, i)` con `SiftDownImpl`. Invariante: el prefijo `[0, i)` es un max-heap, el sufijo `[i, n)` está ordenado y todo valor del prefijo es $\le$ todo valor del sufijo.
  - **EN:** Stores an implicit complete binary tree in `int[]` (children at `2*cur + 1` and `2*cur + 2`) with parent $\ge$ children. `HeapBuild` runs bottom-up `SiftDownImpl` from `n/2 - 1` down to `0` in $O(n)$. Each extraction swaps the max root `arr[0]` with `arr[i]` and restores `[0, i)` via `SiftDownImpl`. Invariant: `[0, i)` is a max-heap, `[i, n)` is sorted, and all prefix values are $\le$ suffix values.
  - **Ejemplo / Example (`[2, 1, 3]`):** `HeapBuild` repara `root = 0` (`3 > 2`) → `[3, 1, 2]`. Extracción `i = 2`: intercambia `3` y `2` → `[2, 1 | 3]`, `SiftDownImpl` mantiene `[2, 1]`. Extracción `i = 1`: intercambia `2` y `1` → `[1 | 2, 3]`.

- **Red-Black Tree Sort (LLRB 2-3 con contador):**
  - **ES:** Un ABB balanceado LLRB 2-3 representa enlaces rojos inclinados a la izquierda mediante `IsRed` en `RedBlackNode`. Cada inserción baja comparando `value` con `node.Key` (incrementando `node.Count` en igualdad sin crear nodo nuevo) y al volver repara invariantes en tres pasos: rotar izquierda si `Right` es rojo y `Left` negro; rotar derecha si `Left` y `Left.Left` son rojos; invertir colores si ambos hijos son rojos. `RbInsert` pinta la raíz de negro al finalizar, garantizando altura $O(\log(d + 1))$ para $d$ claves distintas. `AppendInOrder` emite cada `Key` repetido `Count` veces en $\Theta(n)$.
  - **EN:** A 2-3 LLRB tree encodes left-leaning red links via `IsRed` on `RedBlackNode`. Insertion descends by comparing `value` to `node.Key` (incrementing `node.Count` on equality) and repairs on unwind: rotate left if `Right` is red and `Left` is black; rotate right if `Left` and `Left.Left` are red; flip colors if both children are red. `RbInsert` blackens the root, guaranteeing $O(\log(d + 1))$ height for $d$ distinct keys. `AppendInOrder` emits each `Key` `Count` times in $\Theta(n)$.
  - **Ejemplo / Example (`[1, 2, 3]`):** Inserta `1` (raíz negra `1`). Inserta `2` (hijo derecho rojo de `1` → `RotateLeft` → raíz negra `2`, hijo izq. rojo `1`). Inserta `3` (hijo der. rojo de `2` → `FlipColors` → raíz `2` negra con hijos negros `1` y `3`).

---

## 🧩 Decisiones de diseño / Design decisions

| Decisión / Decision | Alternativa considerada / Alternative | Razón / Reason |
|---|---|---|
| `MergeSort` clona `arr` una vez (`result`) y reutiliza un buffer `buf` de tamaño $n$ con índices `[low, high]` | Asignar nuevos arreglos en cada `slice(0, mid)` y `merge` recursivo | Mantiene la complejidad temporal $O(n \log n)$ y espacial $O(n)$ reduciendo la presión sobre el recolector de basura, conservando intacto `arr` y la estabilidad |
| `RedBlackNode` con propiedades `public get; internal set;` y `RedBlackTree.Root` `internal` | Exponer métodos inspectores individuales (`RbKey`, `RbCount`, `RbIsRed`, `RbLeft`, `RbRight`) | Permite que el proyecto separado `EfficientSort.Tests` inspeccione directamente estructura, colores y contadores en solo lectura (Vía B) sin poder mutar el árbol desde fuera del ensamblado |
| Clases selladas (`sealed class`) para `RedBlackNode` y `RedBlackTree`, y clase estática `EfficientSort` | Clases abiertas o structs mutables | Evita herencia no deseada y copia por valor accidental de enlaces en el árbol, manteniendo consistencia con [`data_structures_basics`](../data_structures_basics/README.md) |
| Uso de `int[]?` (`null`) para representar `absent` | Envoltorio `Option`/`Result` o centinela numérico (`-1`) | `<Nullable>enable</Nullable>` en C# distingue nativamente `null` (`absent`) de `[]` y de cualquier arreglo con `-1` o `0`, sin introducir `Option` antes de la Fase 4 |

---

## 🔀 Adaptaciones idiomáticas / Idiomatic adaptations

| Especificación / Specification | Adaptación / Adaptation | Justificación / Justification |
|---|---|---|
| Ubicación esperada `src/efficient_sort.ext`, `test/efficient_sort_test.ext`, `run_tests.ext` | `EfficientSort.slnx`, `src/EfficientSort/{EfficientSort,RedBlackNode,RedBlackTree}.cs` y `test/EfficientSort.Tests/EfficientSortTests.cs` | Convención estándar de proyectos .NET y descubrimiento automático de pruebas mediante `dotnet test` / xUnit |
| Nombres en `snake_case` (`quick_sort`, `merge_sort`, `heap_sort`, `red_black_tree_sort`) | Nombres en `PascalCase` (`QuickSort`, `MergeSort`, `HeapSort`, `RedBlackTreeSort`, `HeapBuild`, `SiftDown`, `RbEmpty`, `RbRoot`, `RbInsert`, `RbToSequence`) | Convención idiomática de nomenclatura pública en C# (.NET) |
| `if arr is absent return absent` | Parámetro y retorno `int[]?` (`if (arr == null) return null;`) y `RedBlackTree?`/`RedBlackNode?` | Los tipos de referencia anulables de C# (`<Nullable>enable</Nullable>`) expresan ausencia nativa sin excepciones ni envoltorios |
| `merge_sort` mediante `slice(arr, 0, mid)` y `copy_sequence(arr)` | Clonación inicial `(int[])arr.Clone()` y fusión por rangos `[low, mid]` y `[mid + 1, high]` sobre un buffer único `buf` | Evita múltiples copias por nivel recursivo conservando la no mutación de `arr` (incluso para `[]` y `[1]`), la estabilidad (`<=`) y la cota $O(n)$ |
| `Node` con campo `color` (`RED` / `BLACK`) y `NIL` | `RedBlackNode` con `bool IsRed` (`true` = rojo, `false` = negro) y `null` para `NIL` | Representación binaria directa en C# donde `IsRed(null)` evalúa a `false` |
| Superficie de prueba Vía B (`rb_free` si hay memoria manual) | Sin `rb_free`; se exponen `HeapBuild`, `SiftDown`, `RbEmpty`, `RbRoot`, `RbInsert`, `RbToSequence` | C# cuenta con recolección de basura gestionada (GC), por lo que no existe liberación manual de memoria; las pruebas externas leen `RedBlackNode` con `public get` |

---

## 🚨 Indicadores de fallo / Failure indicators

| Operación / Operation | Situación de fallo / Failure situation | Indicador / Indicator | Ejemplo / Example |
|---|---|---|---|
| `QuickSort(arr)` | Entrada ausente (`arr == null`) / Absent input | `null` (`int[]?`) | `QuickSort(null)` → `null` |
| `MergeSort(arr)` | Entrada ausente (`arr == null`) / Absent input | `null` (`int[]?`) | `MergeSort(null)` → `null` |
| `HeapSort(arr)` | Entrada ausente (`arr == null`) / Absent input | `null` (`int[]?`) | `HeapSort(null)` → `null` |
| `RedBlackTreeSort(arr)` | Entrada ausente (`arr == null`) / Absent input | `null` (`int[]?`) | `RedBlackTreeSort(null)` → `null` |
| `HeapBuild(arr)` | Entrada ausente (`arr == null`) / Absent input | `null` (`int[]?`) | `HeapBuild(null)` → `null` |
| `SiftDown(arr, n, root)` | `arr == null` o límites inválidos (`!(0 <= root < n <= arr.Length)`) / Absent input or invalid bounds | `null` sin mutar `arr` / `null` without mutating `arr` | `SiftDown([1, 2, 3], 3, 3)` → `null` |
| `RbRoot(tree)` / `RbInsert(tree, v)` / `RbToSequence(tree)` | Árbol ausente (`tree == null`) o árbol vacío en `RbRoot` / Absent tree or empty tree root | `null` | `RbInsert(null, 42)` → `null` |

---

## ✅ Cobertura de pruebas / Test coverage

**Organización / Organisation:** `EfficientSort / EfficientSortTests → 10 métodos xUnit (35 ejecuciones) → test/EfficientSort.Tests/EfficientSortTests.cs → dotnet test (xUnit)`

| Caso de la especificación / Specification case | Cubierto / Covered | Prueba / Test | Notas / Notes |
|---|---|:--:|---|
| Secuencia desordenada / Unordered sequence (`[12, 11, 13, 5, 6, 7]`) | Sí | [`TestSortingCases`](test/EfficientSort.Tests/EfficientSortTests.cs#L34) | `[Theory]` sobre los 4 algoritmos (`AlgorithmIndexes`); verifica orden, longitud, frecuencias y propiedad/identidad |
| Secuencia con duplicados / Sequence with duplicates (`[4, 10, 3, 5, 1, 4]`) | Sí | [`TestSortingCases`](test/EfficientSort.Tests/EfficientSortTests.cs#L34) | Cubierto para los 4 algoritmos |
| Todos iguales / All equal (`[5, 5, 5]`) | Sí | [`TestSortingCases`](test/EfficientSort.Tests/EfficientSortTests.cs#L34) | Cubierto para los 4 algoritmos |
| Ascendente / Ascending (`[1, 2, 3, 4, 5]`) | Sí | [`TestSortingCases`](test/EfficientSort.Tests/EfficientSortTests.cs#L34) | Cubierto para los 4 algoritmos |
| Secuencia ordenada inversamente / Reverse-ordered (`[9, 8, 7, 6, 5, 4]`) | Sí | [`TestSortingCases`](test/EfficientSort.Tests/EfficientSortTests.cs#L34) | Cubierto para los 4 algoritmos |
| Tamaño impar y par / Odd and even sized (`[3, 1, 2]`, `[4, 2, 1, 3]`) | Sí | [`TestSortingCases`](test/EfficientSort.Tests/EfficientSortTests.cs#L34) | Cubierto para los 4 algoritmos |
| Secuencia con negativos / With negatives (`[0, -5, 7, -2, 3]`) | Sí | [`TestSortingCases`](test/EfficientSort.Tests/EfficientSortTests.cs#L34) | Cubierto para los 4 algoritmos |
| Dos elementos / Two elements (`[2, 1]`, `[1, 2]`, `[1, 1]`) | Sí | [`TestSortingCases`](test/EfficientSort.Tests/EfficientSortTests.cs#L34) | Cubierto para los 4 algoritmos |
| Negativos repetidos / Repeated negatives (`[-1, 0, -1]`) | Sí | [`TestSortingCases`](test/EfficientSort.Tests/EfficientSortTests.cs#L34) | Cubierto para los 4 algoritmos |
| Un solo elemento y vacía / Single element and empty (`[1]`, `[]`) | Sí | [`TestSortingCases`](test/EfficientSort.Tests/EfficientSortTests.cs#L34) | Verifica identidad en Quick/Heap y nuevo contenedor en Merge/RedBlack |
| Entrada ausente / Absent input (`null` vs `[]`, `[0]`, `[-1]`) | Sí | [`TestAbsentInputIsDistinctFromEmptyZeroAndMinusOne`](test/EfficientSort.Tests/EfficientSortTests.cs#L71) | `[Theory]` sobre los 4 algoritmos; verifica `null` distinto de vacío, `[0]` y `[-1]` |
| Invariantes de Heap: construcción, extracción y solo hijo izquierdo | Sí | [`TestHeapBuildEstablishesMaxHeap`](test/EfficientSort.Tests/EfficientSortTests.cs#L95), [`TestHeapExtractionKeepsPrefixHeapAndSortedSuffix`](test/EfficientSort.Tests/EfficientSortTests.cs#L116), [`TestSiftDownRepairsOnlyLeftChildNode`](test/EfficientSort.Tests/EfficientSortTests.cs#L146) | Verifica `padre >= hijos`, prefijo `<=` sufijo y sufijo ordenado en tamaños pares e impares |
| Validación de límites de helpers (`SiftDown`, `HeapBuild`, `Rb*`) | Sí | [`TestSiftDownInvalidCallsReturnAbsentWithoutMutation`](test/EfficientSort.Tests/EfficientSortTests.cs#L158), [`TestHelpersReturnAbsentForAbsentInput`](test/EfficientSort.Tests/EfficientSortTests.cs#L182) | Verifica retorno `null` sin mutación ante índices inválidos o entradas `null` |
| Invariantes LLRB tras cada inserción, rotaciones y contadores | Sí | [`TestRedBlackInvariantsAfterEveryInsertion`](test/EfficientSort.Tests/EfficientSortTests.cs#L204), [`TestRedBlackSingleRotationShapes`](test/EfficientSort.Tests/EfficientSortTests.cs#L236), [`TestRedBlackDuplicateCounts`](test/EfficientSort.Tests/EfficientSortTests.cs#L248) | Verifica en `test/`: orden ABB, raíz negra, sin rojo-rojo, sin rojo derecho (LLRB), igual altura negra y suma de `Count` |

---

## ⚠️ Limitaciones conocidas / Known limitations

| Limitación / Limitation | Impacto / Impact | Alternativa o plan / Workaround or plan |
|---|---|---|
| Secuencias monomórficas de enteros de 32 bits (`int[]?`) | Solo ordena valores `int` | Coincide con el dominio exigido en Fase 1; tipos genéricos (`IComparable<T>`) corresponden a fases posteriores |
| Sin eliminación ni búsqueda general pública en `RedBlackTree` | `RedBlackTree` solo expone inserción, emisión in-order e inspección de raíz | Por especificación, el árbol rojo-negro es una estructura interna de ordenamiento |

---

## 📝 Notas de implementación / Implementation Notes

- **Recursión y pila / Recursion & stack:** `QuickHelp` usa recursión solo sobre la partición menor e iteración `while (low < high)` sobre la mayor para acotar la profundidad de pila a $O(\log n)$ incluso en particiones desbalanceadas (C# no garantiza TCO en el runtime .NET). `MergeHelp`, `Insert` y `AppendInOrder` usan recursión de profundidad $O(\log n)$ (o $O(\log(d+1))$ en LLRB). `SiftDownImpl` es iterativo ($O(1)$ de espacio auxiliar).
- **Propiedad y copias / Ownership & copies:** `QuickSort` y `HeapSort` mutan el arreglo recibido y devuelven la misma referencia (`ReferenceEquals(arr, result)`). `MergeSort` clona `arr` una sola vez (`(int[])arr.Clone()`) y `RedBlackTreeSort` construye un nuevo `int[]` mediante `List<int>.ToArray()`, preservando intacta la entrada incluso para arreglos vacíos o de un elemento.
- **Memoria y recolección de basura / Memory & GC:** Las instancias de `RedBlackNode` y `RedBlackTree` son gestionadas por el recolector de basura de .NET, por lo que no se requiere `rb_free`.
- **Superficie de inspección (Vía B) / Inspection surface (Path B):** `EfficientSort.Tests` reside en un ensamblado separado; `EfficientSort` expone `HeapBuild`, `SiftDown`, `RbEmpty`, `RbRoot`, `RbInsert` y `RbToSequence`, y `RedBlackNode` expone propiedades con `public get; internal set;` para que la lógica de verificación de invariantes viva íntegramente en `test/`.
- **Otras implementaciones / Other implementations:** Este proyecto también está implementado en otros lenguajes. Explora el repositorio principal para consultar las demás versiones.

---

## 🔍 Checklist de validación / Validation checklist

- [x] **ES:** La suite nativa se ejecutó y su salida real está copiada en este README. / **EN:** The native suite ran and its real output is copied in this README.
- [x] **ES:** _Algoritmos y operaciones_ incluye explicación teórica (idea, invariantes, terminación, coste) y ejemplo razonado cuando el módulo pertenece a Core. / **EN:** _Algorithms & Operations_ includes theoretical explanation (idea, invariants, termination, cost) and a worked example for Core modules.
- [x] **ES:** Cada caso de la especificación tiene su fila en _Cobertura de pruebas_ (o `Omitido` con razón). / **EN:** Every specification case has its row in _Test coverage_ (or `Omitted` with a reason).
- [x] **ES:** Cada desviación del pseudocódigo, representación o ubicación esperada está en _Adaptaciones idiomáticas_. / **EN:** Every deviation from pseudocode, representation, or expected location is in _Idiomatic adaptations_.
- [x] **ES:** Cada operación con fallo posible y coste real/mutabilidad está en _Indicadores de fallo_ y _Algoritmos y operaciones_. / **EN:** Every fallible operation and actual cost/mutability is in _Failure indicators_ and _Algorithms & Operations_.
- [x] **ES:** No hay rutas absolutas del autor, credenciales ni salidas inventadas. / **EN:** No author absolute paths, credentials, or invented outputs.
- [x] **ES:** Los enlaces relativos resuelven dentro del repositorio y el documento es bilingüe. / **EN:** Relative links resolve inside the repository and the document is bilingual.
- [x] **ES:** Ninguna sección repite en bloque lo que ya dice la especificación. / **EN:** No section copies the specification verbatim.

---

## 📚 Referencias / References

| Tipo / Kind | Referencia / Reference |
|---|---|
| Especificación / Specification | [`08_Efficient_Sort.md`](https://yorche3.github.io/programming_languages/core/algorithms/08_Efficient_Sort/) |
| Guía por familias / Family guide | [`implementations/08_Efficient_Sort.md`](https://yorche3.github.io/programming_languages/implementations/08_Efficient_Sort/) |
| Primera base del lenguaje / First language reference | [`data_structures_basics`](../data_structures_basics/README.md) |
| Segunda base del lenguaje / Second language reference | [`numbers`](../../foundations/numbers/README.md) |
| Documentación oficial del lenguaje / Language official docs | [C# documentation — Microsoft Learn](https://learn.microsoft.com/en-us/dotnet/csharp/) |
