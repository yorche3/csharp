# Distributed Sort — C\#

Implementación de la especificación `09_Distributed_Sort` (ruta del monorepo: `docs/core/algorithms/09_Distributed_Sort.md`) en **C# (.NET 10)**, con **xUnit** como framework de pruebas. Expone cuatro operaciones manuales sobre arreglos de enteros no negativos: `CountingSort`, `RadixSort`, `BucketSort` y `ShellSort`, sin llamar a ordenaciones de la biblioteca estándar.

Implementation of the `09_Distributed_Sort` specification (monorepo path: `docs/core/algorithms/09_Distributed_Sort.md`) in **C# (.NET 10)**, using **xUnit** as the test framework. It exposes four hand-written operations over arrays of non-negative integers: `CountingSort`, `RadixSort`, `BucketSort`, and `ShellSort`, without calling any standard library sort.

---

## 📂 Archivos y estructura / Files & Structure

| Archivo / Directory | Propósito / Purpose |
|---|---|
| [`DistributedSort.slnx`](DistributedSort.slnx) | Solución .NET: referencia `src/` y `test/` / .NET solution referencing `src/` and `test/` |
| [`src/DistributedSort/DistributedSort.cs`](src/DistributedSort/DistributedSort.cs) | Clase `DistributedSortImpl` con las 4 operaciones públicas y helpers `private static` / `DistributedSortImpl` class with the 4 public operations and `private static` helpers |
| [`src/DistributedSort/DistributedSort.csproj`](src/DistributedSort/DistributedSort.csproj) | Proyecto de biblioteca de clases, `net10.0` / Class library project, `net10.0` |
| [`test/DistributedSort.Tests/DistributedSortTests.cs`](test/DistributedSort.Tests/DistributedSortTests.cs) | Suite xUnit: 8 métodos `[Fact]` / xUnit suite: 8 `[Fact]` methods |
| [`test/DistributedSort.Tests/DistributedSort.Tests.csproj`](test/DistributedSort.Tests/DistributedSort.Tests.csproj) | Proyecto de pruebas xUnit que referencia la biblioteca / xUnit test project referencing the library |
| [`.gitignore`](.gitignore) | Ignora `bin/` y `obj/` / Ignores `bin/` and `obj/` |

**Estructura de directorios / Directory structure:**

```text
distributed_sort/
├── DistributedSort.slnx
├── .gitignore
├── src/
│   └── DistributedSort/
│       ├── DistributedSort.csproj
│       └── DistributedSort.cs
├── test/
│   └── DistributedSort.Tests/
│       ├── DistributedSort.Tests.csproj
│       └── DistributedSortTests.cs
└── README.md
```

> **Nota de desviación / Deviation note:**
> **ES:** La especificación propone `src/distributed_sort.ext`, `test/distributed_sort_test.ext` y un ejecutable `test/run_tests.ext`. En C#, el layout idiomático es un proyecto de biblioteca en `src/DistributedSort/` y un proyecto xUnit en `test/DistributedSort.Tests/`, con `dotnet test` como runner. Es la misma forma que usan las bases `data_structures_basics` y `numbers`. Todo el código de producción vive en un único archivo; la spec no exige un archivo por algoritmo.
> **EN:** The specification proposes `src/distributed_sort.ext`, `test/distributed_sort_test.ext`, and a `test/run_tests.ext` executable. In C#, the idiomatic layout is a class library in `src/DistributedSort/` and an xUnit project in `test/DistributedSort.Tests/`, with `dotnet test` as the runner. This is the same form used by the `data_structures_basics` and `numbers` references. All production code lives in one file, as the module's specification allows; no per-algorithm file is created.

---

## 🛠️ Enfoque y construcción / Approach & Build

**ES:** El andamiaje (solución, proyectos y `.gitignore`) ya existe en el repositorio del submódulo. Este README no reejecuta comandos de inicialización. La solución se compila y prueba con la CLI de .NET, sin dependencias externas en el código de producción; las únicas dependencias son los paquetes de pruebas xUnit.

**EN:** The scaffolding (solution, projects, and `.gitignore`) already exists in the submodule repository. This README does not re-run initialization commands. The solution is built and tested with the .NET CLI; the production code has no external dependencies, and the only packages are the xUnit test packages.

```bash
dotnet build DistributedSort.slnx --no-incremental -warnaserror
dotnet test DistributedSort.slnx
```

---

## 📄 Configuración clave / Key Configuration

**ES:** Ambos proyectos usan `net10.0`, `<Nullable>enable</Nullable>` e `<ImplicitUsings>enable</ImplicitUsings>`. La nulabilidad activa es la que permite expresar `int[]?` como ausencia. El proyecto de pruebas referencia `xunit` 2.9.3, `Microsoft.NET.Test.Sdk` 17.14.1, `xunit.runner.visualstudio` 3.1.4 y `coverlet.collector` 6.0.4, declara `IsPackable` en `false` y añade `Xunit` como `Using` global.

**EN:** Both projects target `net10.0` with `<Nullable>enable</Nullable>` and `<ImplicitUsings>enable</ImplicitUsings>`. Active nullability is what lets `int[]?` express absence. The test project references `xunit` 2.9.3, `Microsoft.NET.Test.Sdk` 17.14.1, `xunit.runner.visualstudio` 3.1.4, and `coverlet.collector` 6.0.4, sets `IsPackable` to `false`, and adds `Xunit` as a global `Using`.

---

## 🚀 Compilación y ejecución / Build & Run

```bash
dotnet build DistributedSort.slnx --no-incremental -warnaserror
dotnet test DistributedSort.slnx
```

**Salida real / Actual output:**

```text
  Determining projects to restore...
  All projects are up-to-date for restore.
  DistributedSort -> ~/programming_languages/csharp/core/algorithms/distributed_sort/src/DistributedSort/bin/Debug/net10.0/DistributedSort.dll
  DistributedSort.Tests -> ~/programming_languages/csharp/core/algorithms/distributed_sort/test/DistributedSort.Tests/bin/Debug/net10.0/DistributedSort.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)

Time Elapsed 00:00:01.56
```

```text
  Determining projects to restore...
  All projects are up-to-date for restore.
  DistributedSort -> ~/programming_languages/csharp/core/algorithms/distributed_sort/src/DistributedSort/bin/Debug/net10.0/DistributedSort.dll
  DistributedSort.Tests -> ~/programming_languages/csharp/core/algorithms/distributed_sort/test/DistributedSort.Tests/bin/Debug/net10.0/DistributedSort.Tests.dll
Test run for ~/programming_languages/csharp/core/algorithms/distributed_sort/test/DistributedSort.Tests/bin/Debug/net10.0/DistributedSort.Tests.dll (.NETCoreApp,Version=v10.0)
VSTest version 18.0.2 (x64)

Starting test execution, please wait...
A total of 1 test files matched the specified pattern.

Passed!  - Failed:     0, Passed:     8, Skipped:     0, Total:     8, Duration: 18 ms - DistributedSort.Tests.dll (net10.0)
```

---

## 🧠 Algoritmos y operaciones / Algorithms & Operations

**Representación / Representation:** la entrada es un `int[]?` con valores `int` (32 bits) en `0..int.MaxValue`. `null` es ausencia; `[]` y `[x]` son entradas válidas que se devuelven sin trabajo. Las cuatro operaciones ordenan **in-place** y devuelven **la misma referencia** del arreglo de entrada (no una copia): el llamador ve el arreglo modificado. Todas son iterativas y no usan recursión.

**Representation:** the input is an `int[]?` of `int` (32-bit) values in `0..int.MaxValue`. `null` means absence; `[]` and `[x]` are valid inputs returned without work. All four operations sort **in-place** and return **the same reference** as the input array (not a copy), so the caller sees the modified array. All are iterative; none uses recursion.

| Operación / Operation | Entrada → salida / Input → output | Complejidad / Complexity | Notas / Notes |
|---|---|---|---|
| `DistributedSortImpl.CountingSort` | `int[]? → int[]?` | Tiempo y espacio auxiliar `O(n + k)`, `k = max + 1` / Time and auxiliary space `O(n + k)` | Estable. Contadores `long` en bloques de 65 536. Peor caso igual a la referencia (`Θ(n + k)`). / Stable. `long` counters in 65,536-element blocks. Same as the reference worst case (`Θ(n + k)`). |
| `DistributedSortImpl.RadixSort` | `int[]? → int[]?` | `O(n + d(n + 10))`, `d` pasadas; espacio auxiliar `O(n + 10)` / `O(n + d(n + 10))`, `d` passes; auxiliary space `O(n + 10)` | LSD decimal, estable por pasada. Si `max = 0`, `d = 0`. / LSD decimal, stable per pass. If `max = 0`, `d = 0`. |
| `DistributedSortImpl.BucketSort` | `int[]? → int[]?` | Peor caso `O(n²)`; con distribución por rango, `O(n + Σnᵢ²)` / Worst case `O(n²)`; range distribution gives `O(n + Σnᵢ²)` | `n` cubetas, inserción propia por cubeta. Espacio auxiliar `O(n)`. / `n` buckets, own insertion sort per bucket. Auxiliary space `O(n)`. |
| `DistributedSortImpl.ShellSort` | `int[]? → int[]?` | Peor caso `O(n²)` con brechas por mitades / Worst case `O(n²)` with halving gaps | No estable. `O(1)` auxiliar (una variable temporal). / Not stable. `O(1)` auxiliary (one temporary). |

**Counting (`CountingSort`).** *Idea:* si los valores son enteros pequeños, contar cuántas veces aparece cada clave y convertir los conteos en posiciones finales, sin comparar elementos entre sí. *Pasos:* (1) contar cada clave; (2) acumular conteos de izquierda a derecha, de modo que `count[v]` sea el final exclusivo del grupo de `v`; (3) recorrer la entrada de derecha a izquierda, decrementar `count[v]` y escribir `v` en esa posición. *Invariante:* al procesar `arr[i]`, `count[v]` marca la siguiente posición libre del grupo de `v` a la izquierda de lo ya colocado. *Terminación:* cada paso es un bucle finito sobre `n` o `k` posiciones. *Coste:* `n` lecturas, `k` acumulaciones y `n` escrituras. *Mutabilidad:* el arreglo de salida es temporal y el resultado se copia a `arr`.

**Counting, worked example / ejemplo razonado.** Con la entrada de prueba `[4, 2, 2, 8, 3, 3, 1]`, `max = 8`, `k = 9`. Conteos: `c1=1, c2=2, c3=2, c4=1, c8=1`. Acumulados (`count[0..8]`): `0, 1, 3, 5, 6, 6, 6, 6, 7`. De derecha a izquierda: `1 → out[0]`, `3 → out[4]`, `3 → out[3]`, `8 → out[6]`, `2 → out[2]`, `2 → out[1]`, `4 → out[5]`. Resultado: `[1, 2, 2, 3, 3, 4, 8]`, igual al caso de prueba. Los dos `2` se colocan en orden inverso de lectura (de derecha a izquierda), que es la estabilidad: la prueba no puede observarla con enteros, pero el código la garantiza.

**Counting, worked example.** For the test input `[4, 2, 2, 8, 3, 3, 1]`, `max = 8`, `k = 9`. Counts: `c1=1, c2=2, c3=2, c4=1, c8=1`. Prefix sums (`count[0..8]`): `0, 1, 3, 5, 6, 6, 6, 6, 7`. Right to left: `1 → out[0]`, `3 → out[4]`, `3 → out[3]`, `8 → out[6]`, `2 → out[2]`, `2 → out[1]`, `4 → out[5]`. Result: `[1, 2, 2, 3, 3, 4, 8]`, matching the test case. The two `2`s are placed in reverse reading order, which is stability: the test cannot observe it with bare integers, but the code guarantees it.

**Radix LSD (`RadixSort`).** *Idea:* ordenar por dígitos, del menos al más significativo, con una pasada de conteo estable por dígito. *Pasos:* `exp = 1`; mientras `max / exp > 0`, ordenar por `(valor / exp) % 10`; salir si `exp > max / 10`, para no desbordar la siguiente potencia; si no, `exp *= 10`. *Invariante:* tras la pasada `j`, el arreglo está ordenado por los `j` dígitos menos significativos. La estabilidad de cada pasada conserva ese orden al agrupar por el siguiente dígito. *Terminación:* `exp` crece por factores de 10 y el bucle se detiene al superar `max`. *Coste:* `d` pasadas de `Θ(n + 10)`, con `d` igual al número de dígitos de `max`. *Mutabilidad:* cada pasada crea un arreglo de salida de tamaño `n` y lo copia a `arr`.

**Radix, worked example.** Con `[170, 45, 75, 90, 802, 24, 2, 66]`, `max = 802`, hay `d = 3` pasadas (`exp = 1, 10, 100`). Por unidades: `[170, 90, 802, 2, 24, 45, 75, 66]`. Por decenas: `[802, 2, 24, 45, 66, 170, 75, 90]`. Por centenas: `[2, 24, 45, 66, 75, 90, 170, 802]`, igual al caso de prueba. Un error habitual sería ordenar por decenas sin estabilidad: `75` y `170` perderían su orden por unidades.

**Radix, worked example.** For `[170, 45, 75, 90, 802, 24, 2, 66]`, `max = 802`, there are `d = 3` passes (`exp = 1, 10, 100`). By units: `[170, 90, 802, 2, 24, 45, 75, 66]`. By tens: `[802, 2, 24, 45, 66, 170, 75, 90]`. By hundreds: `[2, 24, 45, 66, 75, 90, 170, 802]`, matching the test case. A common mistake is a non-stable tens pass, which would break the units order of `75` and `170`.

**Bucket (`BucketSort`).** *Idea:* repartir los valores en `n` intervalos de igual anchura sobre `[0, max]`; los intervalos ya están ordenados entre sí, así que basta ordenar cada cubeta y concatenarlas. *Pasos:* `index = floor(x * n / (max + 1))`; insertar `x` en `buckets[index]`; ordenar cada cubeta con inserción propia; escribir las cubetas en orden en `arr`. *Invariante:* todos los valores de la cubeta `i` son menores que los de la cubeta `i+1`, porque sus índices son monótonos en `x`. *Terminación:* bucles finitos sobre `n` valores y `n` cubetas. *Coste:* la distribución es `O(n)`; la inserción por cubeta cuesta `O(nᵢ²)`. Por eso el peor caso es `O(n²)`: si todos los valores caen en una cubeta en orden inverso, la inserción hace `Θ(n²)` desplazamientos. *Mutabilidad:* las cubetas son listas temporales de tamaño total `n`; el resultado se escribe en `arr`.

**Bucket, worked example.** Con `[8, 2, 4, 1]`, `n = 4`, `max = 8`: `index(8)=32/9=3`, `index(2)=8/9=0`, `index(4)=16/9=1`, `index(1)=4/9=0`. Cubetas: `0: [2, 1]`, `1: [4]`, `2: []`, `3: [8]`. Tras ordenar la cubeta 0 y concatenar: `[1, 2, 4, 8]`. Con `[2, 1, 0, 16]`, la cubeta 0 contiene tres valores en orden inverso que la inserción debe desplazar: ilustra por qué una cubeta cargada aporta el término cuadrático.

**Bucket, worked example.** With `[8, 2, 4, 1]`, `n = 4`, `max = 8`: `index(8)=32/9=3`, `index(2)=8/9=0`, `index(4)=16/9=1`, `index(1)=4/9=0`. Buckets: `0: [2, 1]`, `1: [4]`, `2: []`, `3: [8]`. After sorting bucket 0 and concatenating: `[1, 2, 4, 8]`. A worst-cost-style input is `[2, 1, 0, 16]`: bucket 0 holds three values that insertion must shift.

**Shell (`ShellSort`).** *Idea:* insertar elementos separados por una brecha `gap`, de modo que valores lejanos se acerquen pronto; cuando `gap` llega a `1`, la última pasada es una inserción normal sobre una secuencia casi ordenada. *Pasos:* `gap = n / 2`; mientras `gap > 0`, insertar con desplazamientos de paso `gap`; `gap /= 2`. *Invariante:* tras cada pasada con brecha `g`, cada subsecuencia `arr[r], arr[r+g], ...` está ordenada. *Terminación:* `gap` se reduce por mitades hasta `0`. *Coste:* peor caso `O(n²)` con esta secuencia de brechas; no se garantiza menos. *Mutabilidad:* solo una variable temporal y los índices; no hay copia.

**Shell, worked example.** Con `[12, 34, 54, 2, 3]`, `gap = 2`: la pasada produce `[3, 2, 12, 34, 54]`; con `gap = 1` la inserción final produce `[2, 3, 12, 34, 54]`. Con la entrada `[4, 0, 5, 1, 6, 2, 7, 3]`, las brechas `4` y `2` no mueven nada y solo la última pasada ordena. Ilustra por qué el trabajo puede concentrarse al final; no demuestra la cota `O(n²)`.

**Shell, worked example.** With `[12, 34, 54, 2, 3]`, `gap = 2`: the pass yields `[3, 2, 12, 34, 54]`; with `gap = 1` the final insertion yields `[2, 3, 12, 34, 54]`. For `[4, 0, 5, 1, 6, 2, 7, 3]`, gaps `4` and `2` change nothing and only the last pass sorts: that is this sequence's worst case.

**Cotas y hipótesis / Bounds and assumptions.** Las cotas suponen aritmética de coste constante y que añadir a una lista es `O(1)` amortizado (en bucket). La cota `Θ(n + k)` de Counting vale para esta referencia y sus parámetros, no para todo algoritmo de ordenación. Una ejecución que tarda poco no demuestra la cota: la cota se justifica por el análisis del código, no por medición.

**Bounds and assumptions.** The bounds assume constant-cost arithmetic and amortized `O(1)` list appends (bucket). Counting's bound is tight for this reference, not for every sorting algorithm. A fast run does not prove a bound; the bound follows from code analysis, not from timing.

---

## 🧩 Decisiones de diseño / Design decisions

| Decisión / Decision | Alternativa considerada / Alternative | Razón / Reason |
|---|---|---|
| Ordenar **in-place** y devolver la misma referencia | Devolver un arreglo nuevo, como en la pseudocódigo de la spec / Return a new array, as in the spec pseudocode | La spec permite ambas formas. In-place cumple el uso típico de arreglos en C# y mantiene `Shell` en `O(1)` auxiliar. El coste: el llamador ve su arreglo modificado (las pruebas clonan la entrada). / The spec allows both. In-place fits typical C# array use and keeps `Shell` at `O(1)` auxiliary. Cost: the caller sees its array modified (the tests clone the input). |
| `long` para contadores y para `max + 1` | `int` / Use `int` | Con `max = int.MaxValue`, `max + 1` desborda `int`. `value * n` en Bucket también puede superar `int`. `long` evita el desbordamiento sin comprobaciones adicionales. / With `max = int.MaxValue`, `max + 1` overflows `int`. `value * n` in Bucket can also exceed `int`. `long` avoids overflow without extra checks. |
| Contadores de Counting en bloques de 65 536 | Un único arreglo de `k` elementos / A single array of `k` elements | Un arreglo de .NET no puede tener `k = 2³¹` elementos. Los bloques mantienen el almacenamiento proporcional a `k`. / A .NET array cannot hold `k = 2³¹` elements. Blocks keep storage proportional to `k`. |
| Inserción propia por cubeta | `Array.Sort` o `List.Sort` / `Array.Sort` or `List.Sort` | La spec exige una inserción propia; delegar en biblioteca no cumple la referencia. / The spec requires an own insertion sort; delegating to the library would not meet the reference. |
| `null` como indicador de ausencia | Excepción, o `-1` / Exception, or `-1` | La spec prohíbe excepciones. `-1` no puede representar un arreglo. `int[]?` con nulabilidad activa expresa la ausencia en el tipo de retorno. / The spec forbids exceptions. `-1` cannot represent an array. `int[]?` with nullability enabled expresses absence in the return type. |
| Helpers `Maximum`, `BucketIndex`, `InsertionSort`, `CountingSortByDigit` como `private static` | Helpers públicos o una clase aparte / Public helpers or a separate class | Son detalles internos. Mantenerlos privados no amplía la API del módulo. / They are internal details. Keeping them private does not widen the module's API. |
| Una suite con 8 `[Fact]` agrupados por operación | Una suite por algoritmo / One suite per algorithm | Los casos comunes (vacío, unitario, duplicados, ausencia) se aplican a las cuatro operaciones en un mismo test. Las específicas van con su algoritmo. / Common cases (empty, single, duplicates, absence) apply to all four operations in one test. Specific cases stay with their algorithm. |

---

## 🔀 Adaptaciones idiomáticas / Idiomatic adaptations

| Especificación / Specification | Adaptación / Adaptation | Justificación / Justification |
|---|---|---|
| `src/distributed_sort.ext`, `test/distributed_sort_test.ext`, `test/run_tests.ext` | `src/DistributedSort/DistributedSort.cs` (classlib), `test/DistributedSort.Tests/` (xUnit), sin `run_tests`; el runner es `dotnet test` | Layout .NET y runner nativo. Igual que las bases `data_structures_basics` y `numbers` (proyectos `src/` y `test/`). `dotnet test` descubre y ejecuta los `[Fact]`, y devuelve código de salida distinto de cero si alguno falla. |
| `distributed_sort.bucket_sort(arr)` y demás operaciones en `snake_case` | `DistributedSortImpl.BucketSort`, etc., en `PascalCase` | Convención de C# y tabla canónica de nombres (`IsEmpty`, `InsertHead`, `Push`). Nombre de clase con sufijo `Impl`, como `NumbersImpl` en la base `numbers`, para no chocar con el namespace `DistributedSort`. |
| `if arr is null return failure_indicator` | `null` como indicador, mediante `int[]?` / `null` as indicator via `int[]?` | `null` es representable en el tipo de retorno activado con nulabilidad. No se usa `Option`/`Maybe`: la spec no lo exige porque `null` no colisiona con ningún resultado válido. |
| Devolver una secuencia de salida nueva (`output`) | Ordenar `arr` in-place y devolver la misma referencia | La spec permite "una salida nueva o una modificación in-place" siempre que se conserve el contrato. Se documenta el aliasing en _Algoritmos y operaciones_. |
| `counting_sort`: tabla única de tamaño `k` | Bloques de hasta 65 536 contadores `long` | Límite de tamaño de arreglo de .NET. El almacenamiento total sigue siendo `Θ(k)`. Los contadores son `long` para evitar desbordamientos. |
| `counting_sort`: `output[count[x] - 1]` después de la acumulación | Decrementar primero y escribir en `count[x]` | Forma equivalente: ambas colocan cada valor en la misma posición final. Se mantiene la estabilidad (recorrido de derecha a izquierda). |
| `radix_sort`: `counting_sort_by_digit` con `count` de 10 elementos | `CountingSortByDigit` privado con `long[10]` | Mismo contrato. Se usa `long` por homogeneidad con el resto de contadores. |
| Casos de la spec | Ninguno omitido / None omitted | Todos los casos de la tabla son representables en C#. |

**ES:** Dominio: la spec define enteros no negativos. El código acepta `int` no negativos. Los negativos quedan **fuera del dominio**: `CountingSort`, `RadixSort` y `BucketSort` no los validan y pueden lanzar excepción al indexar; `ShellSort` podría ordenarlos, pero no es una garantía del contrato.

**EN:** Domain: the specification defines non-negative integers. The code accepts non-negative `int` values. Negatives are **outside the domain**: `CountingSort`, `RadixSort`, and `BucketSort` do not validate them and may throw when indexing; `ShellSort` might sort them, but that is not a contract guarantee.

---

## 🚨 Indicadores de fallo / Failure indicators

| Operación / Operation | Situación de fallo / Failure situation | Indicador / Indicator | Ejemplo / Example |
|---|---|---|---|
| `CountingSort` | `arr` nulo / `arr` is null | `null` | `CountingSort(null)` → `null` |
| `RadixSort` | `arr` nulo / `arr` is null | `null` | `RadixSort(null)` → `null` |
| `BucketSort` | `arr` nulo / `arr` is null | `null` | `BucketSort(null)` → `null` |
| `ShellSort` | `arr` nulo / `arr` is null | `null` | `ShellSort(null)` → `null` |
| Las cuatro / All four | Vacío `[]` o unitario `[x]` / Empty `[]` or single `[x]` | No es fallo: devuelve la misma referencia / Not a failure: returns the same reference | `ShellSort([])` → `[]` (sin trabajo) |
| Las cuatro / All four | Valor negativo / Negative value | No representable como contrato: fuera de dominio / Not a contract case: out of domain | Ver _Limitaciones conocidas_ / See _Known limitations_ |

**ES:** `null` y `[]` son distintos: `null` es ausencia y `[]` es una secuencia vacía válida. Un `int[]` nunca es `null` dentro de sus elementos, porque `int` no admite `null`.

**EN:** `null` and `[]` are distinct: `null` is absence and `[]` is a valid empty sequence. An `int[]` element cannot be `null`, since `int` does not admit `null`.

---

## ✅ Cobertura de pruebas / Test coverage

**ES:** Mapeo de los 14 casos de la tabla «Casos de prueba» de la spec a los 8 métodos `[Fact]` de `DistributedSortTests.cs`. Los 8 métodos se ejecutan en verde. Cada llamada a `AssertSorts` clona la entrada, así cada caso parte de estado aislado.

**EN:** Mapping of the 14 cases in the specification's "Test Cases" table to the 8 `[Fact]` methods in `DistributedSortTests.cs`. All 8 pass. Each `AssertSorts` call clones the input, so each case starts from isolated state.

| Caso de la especificación / Specification case | Cubierto / Covered | Prueba / Test | Notas / Notes |
|---|:--:|---|---|
| `counting_sort` `[4, 2, 2, 8, 3, 3, 1]` | Sí / Yes | `TestCountingSort` (`:57`) | Caso estándar / Standard input |
| `radix_sort` `[170, 45, 75, 90, 802, 24, 2, 66]` | Sí / Yes | `TestRadixSort` (`:64`) | Caso estándar / Standard input |
| `shell_sort` `[12, 34, 54, 2, 3]` | Sí / Yes | `TestShellSort` (`:72`) | Caso estándar / Standard input |
| `counting_sort` `[0, 0, 1, 0]` | Sí / Yes | `TestCountingSort` (`:58`) | Ceros y un único `1` / Zeros and one `1` |
| `bucket_sort` `[8, 2, 4, 1]` | Sí / Yes | `TestBucketSort` (`:79`) | Caso estándar / Standard input |
| `bucket_sort` `[5, 5, 5, 5]` | Sí / Yes | `TestBucketSort` (`:80`) | Todos iguales / All equal |
| `bucket_sort` `[2, 1, 0, 16]` | Sí / Yes | `TestBucketSort` (`:81`) | Rango disperso / Sparse range |
| `bucket_sort`, `radix_sort` `[1000, 0, 10, 1000]` | Sí / Yes | `TestBucketAndRadixSharedDuplicates` (`:87`, `:88`) | Duplicados con cero / Duplicates with zero |
| `radix_sort` `[21, 12, 11]` | Sí / Yes | `TestRadixSort` (`:65`) | Pasadas estables / Stable passes |
| `radix_sort` `[0, 0]` | Sí / Yes | `TestRadixSort` (`:66`) | Solo ceros / Only zeros |
| `shell_sort` `[4, 0, 5, 1, 6, 2, 7, 3]` | Sí / Yes | `TestShellSort` (`:73`) | Brechas por mitades / Halving gaps |
| Todos: `[]` y `[5]` / All: `[]` and `[5]` | Sí / Yes | `TestAllSortsEmptyAndSingle` (`:96`, `:97`) | Las cuatro operaciones / All four operations |
| Todos: `[3, 0, 3, 1]` / All: `[3, 0, 3, 1]` | Sí / Yes | `TestAllSortsDuplicates` (`:106`) | Las cuatro operaciones / All four operations |
| Todos: entrada ausente / All: absent input | Sí / Yes | `TestAllSortsAbsentInput` (`:116`) | Devuelve `null`, distinto de `[]` / Returns `null`, distinct from `[]` |

**ES:** Los 14 casos de la spec están cubiertos; ninguno se omite. Los 8 `[Fact]` agrupan los casos por operación o por invariante común: no todos son 14 pruebas. Las aserciones (`Assert.True`) son las comprobaciones concretas dentro de cada método. La estabilidad de Counting y de cada pasada LSD no es observable con enteros idénticos, por lo que se verifica por revisión del código (recorrido de derecha a izquierda en `CountingSort` y en `CountingSortByDigit`), como pide la spec.

**EN:** All 14 specification cases are covered; none is omitted. The 8 `[Fact]` methods group cases by operation or shared invariant: they are not 14 tests. The `Assert.True` calls are the concrete checks within each method. Stability of Counting and of each LSD pass is not observable with identical integers, so it is verified by code review (right-to-left traversal in `CountingSort` and `CountingSortByDigit`), as the specification asks.

---

## ⚠️ Limitaciones conocidas / Known limitations

| Limitación / Limitation | Impacto / Impact | Alternativa o plan / Workaround or plan |
|---|---|---|
| Dominio limitado a `int` no negativos / Domain limited to non-negative `int` | Negativos pueden lanzar excepción en Counting, Radix y Bucket / Negatives may throw in Counting, Radix, and Bucket | Fuera del contrato común; no se validan. Un desplazamiento de rango lo resolvería, pero no forma parte de esta referencia. / Outside the common contract; not validated. An offset would address it, but that is not part of this reference. |
| Memoria de Counting proporcional a `max` / Counting memory proportional to `max` | Con `max` cercano a `int.MaxValue`, los contadores `long` ocupan del orden de 16 GiB / With `max` near `int.MaxValue`, `long` counters take on the order of 16 GiB | Propiedad de la referencia (`O(n + k)`). Se documenta; no se cambia. / Property of the reference (`O(n + k)`). Documented; not changed. |
| Bucket peor caso `O(n²)` / Bucket worst case `O(n²)` | Una distribución concentrada degrada el tiempo / Concentrated distributions degrade time | Es la cota de la referencia. El caso esperado lineal requiere distribución uniforme. / It is the reference's bound. Linear expected cost requires uniform distribution. |
| Aliasing de entrada / Input aliasing | El llamador ve su arreglo modificado / Caller sees its array modified | Copiar antes de llamar si se necesita el original. / Copy before calling if the original is needed. |
| Estabilidad no observable con enteros / Stability not observable with integers | La prueba no distingue un sort estable de uno inestable para `int` / The test cannot distinguish stable from unstable sorts for `int` | Verificada por revisión de código, como pide la spec. / Verified by code review, as the specification asks. |

---

## 📝 Notas de implementación / Implementation Notes

**ES:**
- **Recursión y TCO:** no hay recursión. Todas las operaciones son bucles, así que no depende de TCO (C# no lo garantiza).
- **Memoria y propiedad:** la memoria la gestiona el GC. Cada operación crea sus temporales (cubetas, contadores, arreglo de salida) y los libera al terminar; no hay punteros ni `unsafe`.
- **Helpers:** `Maximum`, `BucketIndex`, `InsertionSort` y `CountingSortByDigit` son `private static`. No hay helpers de inspección públicos porque la spec no exige verificar invariantes internos.
- **Overflow:** `max + 1`, `value * n` y `value / blockSize` se calculan con `long`. En Radix, `exp` solo se multiplica por 10 mientras `exp <= max / 10`, así que `exp * 10` no supera `max` y no desborda.
- **Caso `max = 0`:** en Radix, `d = 0` y el arreglo ya está ordenado; en Counting, `k = 1` y un único bloque.
- **Pruebas:** una clase de pruebas con `[Fact]` por operación o grupo. `AssertSorts` clona la entrada antes de ordenar. `dotnet test` descubre todos los `[Fact]` y propaga fallos mediante el código de salida.

**EN:**
- **Recursion and TCO:** there is no recursion. All operations are loops, so nothing depends on TCO (C# does not guarantee it).
- **Memory and ownership:** the GC manages memory. Each operation creates its temporaries (buckets, counters, output array) and releases them on return; there are no pointers and no `unsafe`.
- **Helpers:** `Maximum`, `BucketIndex`, `InsertionSort`, and `CountingSortByDigit` are `private static`. No public inspection helpers exist because the specification does not require verifying internal invariants.
- **Overflow:** `max + 1`, `value * n`, and `value / blockSize` are computed in `long`. In Radix, `exp` is multiplied by 10 only while `exp <= max / 10`, so `exp * 10` never exceeds `max` and cannot overflow.
- **Case `max = 0`:** in Radix, `d = 0` and the array is already sorted; in Counting, `k = 1` and a single block.
- **Tests:** one test class with `[Fact]` per operation or group. `AssertSorts` clones the input before sorting. `dotnet test` discovers every `[Fact]` and propagates failures through the exit code.

---

## 🔍 Checklist de validación / Validation checklist

- [x] **ES:** La suite nativa se ejecutó y su salida real está copiada en este README. / **EN:** The native suite ran and its real output is copied in this README.
- [x] **ES:** _Algoritmos y operaciones_ incluye explicación teórica (idea, invariantes, terminación, coste) y ejemplo razonado para cada algoritmo. / **EN:** _Algorithms & Operations_ includes theoretical explanation (idea, invariants, termination, cost) and a worked example for each algorithm.
- [x] **ES:** Cada caso de la especificación tiene su fila en _Cobertura de pruebas_. / **EN:** Every specification case has its row in _Test coverage_.
- [x] **ES:** Cada desviación del pseudocódigo, representación o ubicación esperada está en _Adaptaciones idiomáticas_. / **EN:** Every deviation from pseudocode, representation, or expected location is in _Idiomatic adaptations_.
- [x] **ES:** Cada operación con fallo posible y coste real/mutabilidad está en _Indicadores de fallo_ y _Algoritmos y operaciones_. / **EN:** Every fallible operation and actual cost/mutability is in _Failure indicators_ and _Algorithms & Operations_.
- [x] **ES:** No hay rutas absolutas del autor, credenciales ni salidas inventadas. / **EN:** No author absolute paths, credentials, or invented outputs.
- [x] **ES:** Los enlaces relativos resuelven dentro del repositorio y el documento es bilingüe. / **EN:** Relative links resolve inside the repository and the document is bilingual.
- [x] **ES:** Ninguna sección repite en bloque lo que ya dice la especificación. / **EN:** No section copies the specification verbatim.

---

## 📚 Referencias / References

| Tipo / Kind | Referencia / Reference |
|---|---|
| Especificación / Specification | `docs/core/algorithms/09_Distributed_Sort.md` (ruta del monorepo, sin enlace: la página publicada devuelve 404 desde este repositorio / monorepo path, unlinked: the published page returns 404 from this repository) |
| Guía por familias (si existe) / Family guide (if present) | `docs/implementations/09_Distributed_Sort.md` (ruta del monorepo, sin enlace / monorepo path, unlinked). Aporta las variantes y el uso de `null` en lugar de `Option` sin cambiar la referencia. / Provides variants; does not change the reference. |
| Primera base del lenguaje / First language reference | `data_structures_basics` — [`../data_structures_basics/README.md`](../data_structures_basics/README.md). Aporta: layout `src/` y `test/` con csproj, paquetes xUnit, `Nullable` activo y la forma de la nota de desviación. / Provides: `src/`/`test/` layout with csproj files, xUnit packages, active `Nullable`, and the deviation-note form. |
| Segunda base del lenguaje / Second language reference | `numbers` — [`../../foundations/numbers/README.md`](../../foundations/numbers/README.md). Aporta: sufijo `Impl` en la clase para evitar el choque con el namespace, y helpers `private static`. / Provides: the `Impl` class suffix to avoid a namespace clash, and `private static` helpers. |
| Guía de inicialización / Initialisation guide | No aplica / Not applicable: no se reejecutaron comandos de inicialización en este paso. / No initialization commands were re-run in this step. |
| Adaptaciones idiomáticas / Idiomatic adaptations | `docs/AGENT_Template.md` (ruta del monorepo / monorepo path) |
| Validación de la documentación / Documentation validation | `docs/WORKFLOW.md` (ruta del monorepo / monorepo path) |
| Documentación oficial del lenguaje / Language official docs | [Nullable reference types — C# reference (Microsoft Learn)](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/nullable-reference-types) |
