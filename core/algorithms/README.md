# 🚀 Algorithms Pure — C\#

Implementaciones de la [Fase 1 — Algoritmos Puros](https://yorche3.github.io/programming_languages/ROADMAP/#fase-1--algoritmos-puros--algorithms-pure-) en **C# (.NET 10)**: ordenamientos elementales, estructuras de datos propias, ordenamientos óptimos y distribuidos, y búsqueda.

Los módulos de esta fase usan **indicadores de fallo compatibles con el lenguaje** (`null` para tipos anulables, valor retornado) en lugar de excepciones.

---

## 📖 Módulos / Modules

| Módulo | Especificación | Enfoque | Tests | Estado |
|--------|---------------|---------|:-----:|:------:|
| [`naive_sort/`](naive_sort/) | [05_Naive_Sort](https://yorche3.github.io/programming_languages/core/algorithms/05_Naive_Sort/) | `dotnet test` + **xUnit** (solución `.slnx`) | 3 | ✅ |
| [`data_structures_basics/`](data_structures_basics/) | [06_Data_Structures_Basics](https://yorche3.github.io/programming_languages/core/algorithms/06_Data_Structures_Basics/) | `dotnet test` + **xUnit** (solución `.slnx`) | 4 | ✅ |
| [`data_structures_advanced/`](data_structures_advanced/) | [07_Data_Structures_Advanced](https://yorche3.github.io/programming_languages/core/algorithms/07_Data_Structures_Advanced/) | `dotnet test` + **xUnit** (solución `.slnx`) | 3 | ✅ |
| [`efficient_sort/`](efficient_sort/) | [08_Efficient_Sort](https://yorche3.github.io/programming_languages/core/algorithms/08_Efficient_Sort/) | `dotnet test` + **xUnit** (solución `.slnx`) | 35 | ✅ |
| [`distributed_sort/`](distributed_sort/) | [09_Distributed_Sort](https://yorche3.github.io/programming_languages/core/algorithms/09_Distributed_Sort/) | `dotnet test` + **xUnit** (solución `.slnx`) | 8 | ✅ |

---

## 📁 Estructura / Structure

```text
algorithms/
├── naive_sort/                       # 05_Naive_Sort
│   ├── NaiveSort.slnx                # Solución .NET
│   ├── src/
│   │   └── NaiveSort/
│   │       ├── NaiveSortImpl.cs      # selection_sort, bubble_sort, insertion_sort
│   │       └── NaiveSort.csproj
│   ├── test/
│   │   └── NaiveSort.Tests/
│   │       ├── NaiveSortTests.cs     # 3 tests (uno por algoritmo)
│   │       └── NaiveSort.Tests.csproj
│   ├── .gitignore
│   └── README.md
├── data_structures_basics/           # 06_Data_Structures_Basics
│   ├── DataStructuresBasics.slnx     # Solución .NET
│   ├── src/
│   │   └── DataStructuresBasics/
│   │       ├── Node.cs               # Tipo Node compartido
│   │       ├── LinkedList.cs         # Lista enlazada
│   │       ├── Stack.cs              # Pila (Stack) LIFO
│   │       ├── Queue.cs              # Cola (Queue) FIFO
│   │       └── DataStructuresBasics.csproj
│   ├── test/
│   │   └── DataStructuresBasics.Tests/
│   │       ├── UnitTest1.cs          # 4 tests xUnit
│   │       └── DataStructuresBasics.Tests.csproj
│   └── README.md
├── data_structures_advanced/         # 07_Data_Structures_Advanced
│   ├── DataStructuresAdvanced.slnx   # Solución .NET
│   ├── src/
│   │   └── DataStructuresAdvanced/
│   │       ├── BinaryTree.cs         # BinaryTree (BST)
│   │       ├── Graph.cs              # Graph no dirigido
│   │       ├── GraphNode.cs          # Nodo de grafo con lista de adyacencia
│   │       ├── Node.cs               # Tipo Node de conveniencia
│   │       ├── TreeNode.cs           # Nodo de árbol binario
│   │       └── DataStructuresAdvanced.csproj
│   ├── test/
│   │   └── DataStructuresAdvanced.Tests/
│   │       ├── DataStructuresAdvancedTests.cs # 3 tests xUnit
│   │       └── DataStructuresAdvanced.Tests.csproj
│   ├── .gitignore
│   └── README.md
├── efficient_sort/                   # 08_Efficient_Sort
│   ├── EfficientSort.slnx            # Solución .NET
│   ├── src/
│   │   └── EfficientSort/
│   │       ├── EfficientSort.cs      # QuickSort, MergeSort, HeapSort, RedBlackTreeSort y helpers
│   │       ├── RedBlackNode.cs       # Nodo LLRB propio
│   │       ├── RedBlackTree.cs       # Envoltorio opaco del árbol
│   │       └── EfficientSort.csproj
│   ├── test/
│   │   └── EfficientSort.Tests/
│   │       ├── EfficientSortTests.cs # 10 métodos xUnit (35 ejecuciones)
│   │       └── EfficientSort.Tests.csproj
│   ├── .gitignore
│   └── README.md
└── distributed_sort/                 # 09_Distributed_Sort
    ├── DistributedSort.slnx          # Solución .NET
    ├── src/
    │   └── DistributedSort/
    │       ├── DistributedSort.cs    # CountingSort, RadixSort, BucketSort, ShellSort y helpers
    │       └── DistributedSort.csproj
    ├── test/
    │   └── DistributedSort.Tests/
    │       ├── DistributedSortTests.cs # 8 métodos xUnit
    │       └── DistributedSort.Tests.csproj
    ├── .gitignore
    └── README.md
```

---

## 🛠️ Patrón común / Common Pattern

| Característica | Descripción |
|---------------|-------------|
| **SDK** | .NET 10.0 (`net10.0`) con `dotnet` CLI |
| **Proyectos con tests** | Solución `.slnx` con proyectos `src/` (biblioteca) y `test/` (xUnit) |
| **Framework de tests** | [xUnit](https://xunit.net/) v2.9.3 con `[Fact]` y `Assert` |
| **Detección de tests** | Automática — `dotnet test` descubre todos los `[Fact]` |
| **Paquetes NuGet** | `xunit`, `xunit.runner.visualstudio`, `Microsoft.NET.Test.Sdk`, `coverlet.collector` |
| **Nulabilidad** | `<Nullable>enable</Nullable>`; el indicador de fallo se declara como `int[]?` |
| **Sin excepciones** | Las entradas inválidas retornan el indicador de fallo, no lanzan |

---

## 🚀 Compilación rápida / Quick Build

```bash
# Naive Sort Tests
cd naive_sort && dotnet test NaiveSort.slnx

# Data Structures Basics Tests
cd data_structures_basics && dotnet test DataStructuresBasics.slnx

# Data Structures Advanced Tests
cd data_structures_advanced && dotnet test DataStructuresAdvanced.slnx

# Efficient Sort Tests
cd efficient_sort && dotnet test EfficientSort.slnx

# Distributed Sort Tests
cd distributed_sort && dotnet test DistributedSort.slnx
```

---

### 🌐 Otras implementaciones / Other implementations

Este proyecto también está implementado en otros lenguajes. Explora el [repositorio principal](https://github.com/yorche3/programming_languages) para ver todas las versiones.

---

## ▶️ Siguiente / Next

👉 Continúa con los módulos pendientes de esta fase en el [Roadmap](https://yorche3.github.io/programming_languages/ROADMAP/).  
👉 Continue with the pending modules of this phase in the [Roadmap](https://yorche3.github.io/programming_languages/ROADMAP/).

---

*[← Volver a Core](../README.md)*

*🌐 [github.com/yorche3/programming_languages](https://github.com/yorche3/programming_languages) · [GitHub Pages](https://yorche3.github.io/programming_languages/)*
