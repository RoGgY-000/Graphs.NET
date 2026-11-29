<h1 align="center">Graphs.NET</h1>

<div align="center">

[![NuGet Version](https://img.shields.io/nuget/vpre/Graphs.NET?style=flat-square&logo=nuget&logoColor=blue&color=blue)](https://nuget.org/packages/Graphs.NET)

</div>

A high-performance, zero-allocation, Native AOT-ready graph library for **.NET 10+** built on graph-specialized structures like Compressed Sparse Row (CSR) and forward star.

Designed for large-scale graphs (tens to hundreds of millions of vertices) where traditional object-oriented graph libraries suffer from heavy memory overhead and GC pressure.

---

## Key Features

* **Compressed Sparse Row (CSR) Storage:** Immutable `Graph` instances store topology in flat, contiguous arrays (`_offsets` and `_targets`), maximizing CPU cache locality and eliminating per-vertex/per-edge heap allocations.
* **Zero-Allocation Traversal:** Neighbor access returns sorted `ReadOnlySpan<int>` directly over the underlying target buffer (`GetNeighbors(int vertex)`).
* **O(1) Arc Slot Recycling:** `GraphBuilder` uses an intrusive free-list over its internal edge buffer, reusing freed slots in `O(1)` time with zero extra allocations upon arc or vertex removal.
* **Bit-Packed State Primitives:** Custom `OneBitArray` and  `TwoBitArraySpan` (`ref struct`) pack vertex states into 1 or 2 bits per vertex instead of `bool[]` or `HashSet<int>`.
* **Iterative Algorithms (No Recursion):** Graph traversals rely on pooled stacks (`ArrayPool<int>.Shared`), preventing `StackOverflowException` on deep graphs with millions of vertices.
* **Native AOT Compatible:** Built without reflection or dynamic code generation (`<IsAotCompatible>true</IsAotCompatible>`).

---

## Installation

```bash
dotnet add package Graphs.NET --prerelease
```

---

## Quick Start

### 1. Building a Graph

Use `GraphBuilder` to construct a graph dynamically, then call `Build()` to pack it into a cache-friendly immutable `Graph`:

```csharp
using Graphs.NET;

var builder = new GraphBuilder(vertexCapacity: 5, arcCapacity: 6);

// Add directed arcs (automatically creates vertices if they do not exist yet)
builder.AddArcAndVertices(0, 1);
builder.AddArcAndVertices(0, 2);
builder.AddArcAndVertices(1, 3);
builder.AddArcAndVertices(2, 3);
builder.AddArcAndVertices(3, 4);

// Optional: filter self-loops and duplicate parallel arcs during Build()
var options = new GraphBuildingOptions()
    .DisableReflexiveEdges()
    .DisableDuplicateEdges()
    .Fix();

Graph graph = builder.Build(options);
```

### 2. Querying & Running Algorithms

```csharp
// Zero-allocation neighbor iteration via ReadOnlySpan<int> (O(1))
ReadOnlySpan<int> neighbors = graph.GetNeighbors(0);

// Fast adjacency lookup via binary search over sorted neighbors (O(log(deg(v))))
bool hasArc = graph.HasArc(0, 2);

// Lazy-evaluated, cached graph metrics
bool isAcyclic = graph.IsAcyclic;
int duplicates = graph.DuplicateArcCount;
int selfLoops = graph.ReflexiveArcCount;

// Zero-allocation topological sort into a caller-provided Span<int>
Span<int> sorted = stackalloc int[graph.VertexCount];
if (graph.TryTopologicalSort(sorted))
{
    Console.WriteLine(\$"Topological order: {string.Join(" -> ", sorted.ToArray())}");
}
```

---

## Architecture Overview

`Graphs.NET` separates **graph construction** from **graph querying and algorithms**:

1. **Construction Phase (`GraphBuilder`):**
   * Uses a forward-star array representation (`_tails`, `_targets`, `_nexts`) paired with a `OneBitArray` active-vertex mask.
   * Supports dynamic insertion and removal of vertices and arcs without object allocations per edge.
   * Freed arc indices are tracked via an intrusive free-list (`_freeListTail`) and reused immediately on subsequent insertions.
2. **Compilation Phase (`Build()`):**
   * Rents temporary scratch buffers from `ArrayPool<int>.Shared`.
   * Filters reflexive/duplicate arcs if requested, sorts each vertex's adjacency list for fast binary search, and packs the final topology into compact `_offsets` and `_targets` CSR arrays.
3. **Algorithm Phase (`Graph` & `GraphAlgorithmsExtensions`):**
   * Operates strictly over `ReadOnlySpan<int>` slices and `TwoBitArraySpan` bitmasks, achieving **0 B** managed heap allocations during execution.

---

## Benchmarks

Benchmarks were run using **BenchmarkDotNet** comparing **Graphs.NET** against **QuikGraph** (`ShortestPathsDijkstra`) and a **Naive** implementation (`Dictionary<int, List<int>>` + standard collections).

* **Zero Allocation:** `Graphs.NET` allocates **0 B** on the managed heap across all graph sizes and densities.
* **Speedup:** Up to **2,638x faster** than `QuikGraph` and up to **11.4x faster** than the `Naive` implementation.

### Highlights: Shortest Path (`ShortestPath`)

| Vertices | Arcs | Graphs.NET (Mean) | Naive (Mean) | QuikGraph (Mean) | Speedup vs Naive | Speedup vs QuikGraph | Allocated (Graphs.NET / Naive / QuikGraph) |
| :--- | :--- | ---: | ---: | ---: | ---: | ---: | ---: |
| **1,000** | **1,000** | 251.59 ns | 1,667.37 ns | 22,594.08 ns | **6.63x** | **89.81x** | **0 B** / 6,205 B / 66,723 B |
| **5,000** | **5,000** | 325.60 ns | 2,445.61 ns | 100,331.90 ns | **7.51x** | **308.17x** | **0 B** / 7,391 B / 255,295 B |
| **10,000** | **5,000** | 49.65 ns | 85.79 ns | 130,992.01 ns | **1.73x** | **2,638.29x** | **0 B** / 471 B / 339,677 B |
| **100,000** | **500,000** | 797,707.69 ns | 7,655,385.57 ns | — | **9.60x** | — | **0 B** / 5,930,057 B / — |
| **500,000** | **500,000** | 3,680.66 ns | 18,944.02 ns | — | **5.15x** | — | **0 B** / 17,371 B / — |

### Highlights: Shortest Distances (`ShortestDistances`)

| Vertices | Arcs | Graphs.NET (Mean) | Naive (Mean) | QuikGraph (Mean) | Speedup vs Naive | Speedup vs QuikGraph | Allocated (Graphs.NET / Naive / QuikGraph) |
| :--- | :--- | ---: | ---: | ---: | ---: | ---: | ---: |
| **100** | **100** | 35.73 ns | 271.18 ns | 4,643.35 ns | **7.59x** | **129.98x** | **0 B** / 536 B / 12,120 B |
| **1,000** | **1,000** | 221.60 ns | 2,526.70 ns | 52,207.20 ns | **11.40x** | **235.63x** | **0 B** / 3,466 B / 114,406 B |
| **5,000** | **5,000** | 457.40 ns | 2,778.80 ns | 196,657.80 ns | **6.09x** | **430.77x** | **0 B** / 2,698 B / 418,042 B |
| **5,000** | **10,000** | 56,923.00 ns | 219,805.10 ns | 3,703,480.90 ns | **3.86x** | **65.07x** | **0 B** / 108,239 B / 2,177,607 B |
| **10,000** | **10,000** | 706.80 ns | 1,630.80 ns | 316,046.50 ns | **2.31x** | **447.22x** | **0 B** / 1,304 B / 776,561 B |

<details>
<summary><b>View Full Benchmark Results</b></summary>

#### Full Results: `ShortestPath`

| Vertices | Arcs | Graphs.NET (Mean) | Naive (Mean) | QuikGraph (Mean) | Speedup vs Naive | Speedup vs QuikGraph | Allocated (Graphs.NET / Naive / QuikGraph) |
| :--- | :--- | ---: | ---: | ---: | ---: | ---: | ---: |
| **1** | **1** | 369.5 ns | 248.0 ns | 88,653.2 ns | 0.67x | **239.96x** | **0 B** / 0 B / 279,203 B |
| **1** | **10** | 370.1 ns | 272.4 ns | 95,325.1 ns | 0.74x | **257.55x** | **0 B** / 0 B / 279,203 B |
| **1** | **100** | 359.2 ns | 277.3 ns | 198,403.5 ns | 0.77x | **552.35x** | **0 B** / 0 B / 279,205 B |
| **10** | **1** | 2,111.3 ns | 2,539.9 ns | 95,789.4 ns | **1.20x** | **45.37x** | **0 B** / 21,736 B / 293,949 B |
| **10** | **10** | 7,507.4 ns | 8,311.6 ns | 140,456.0 ns | **1.11x** | **18.71x** | **0 B** / 51,720 B / 417,790 B |
| **10** | **100** | 4,790.7 ns | 15,718.9 ns | 307,992.9 ns | **3.28x** | **64.30x** | **0 B** / 89,136 B / 638,436 B |
| **100** | **1** | 1,470.5 ns | 2,530.1 ns | 98,258.9 ns | **1.72x** | **66.83x** | **0 B** / 21,736 B / 293,949 B |
| **100** | **10** | 2,759.9 ns | 4,580.6 ns | 119,934.1 ns | **1.66x** | **43.46x** | **0 B** / 37,608 B / 388,859 B |
| **100** | **100** | 7,786.7 ns | 15,472.5 ns | 235,088.8 ns | **1.99x** | **30.20x** | **0 B** / 83,320 B / 840,859 B |
| **1,000** | **1,000** | 251.59 ns | 1,667.37 ns | 22,594.08 ns | **6.63x** | **89.81x** | **0 B** / 6,205 B / 66,723 B |
| **1,000** | **5,000** | 5,894.89 ns | 23,247.39 ns | 493,593.82 ns | **3.94x** | **83.73x** | **0 B** / 56,228 B / 403,288 B |
| **1,000** | **10,000** | 4,559.77 ns | 21,177.70 ns | 596,270.76 ns | **4.64x** | **130.77x** | **0 B** / 56,580 B / 404,675 B |
| **5,000** | **1,000** | 42.05 ns | 59.91 ns | 18,106.41 ns | **1.42x** | **430.61x** | **0 B** / 400 B / 95,519 B |
| **5,000** | **5,000** | 325.60 ns | 2,445.61 ns | 100,331.90 ns | **7.51x** | **308.17x** | **0 B** / 7,391 B / 255,295 B |
| **5,000** | **10,000** | 29,393.70 ns | 109,810.46 ns | 2,317,060.36 ns | **3.74x** | **78.83x** | **0 B** / 176,570 B / 1,082,229 B |
| **10,000** | **1,000** | 46.63 ns | 53.65 ns | 18,345.28 ns | **1.15x** | **393.48x** | **0 B** / 385 B / 95,469 B |
| **10,000** | **5,000** | 49.65 ns | 85.79 ns | 130,992.01 ns | **1.73x** | **2,638.29x** | **0 B** / 471 B / 339,677 B |
| **10,000** | **10,000** | 189.54 ns | 1,084.03 ns | 173,436.87 ns | **5.72x** | **915.28x** | **0 B** / 3,173 B / 495,426 B |
| **50,000** | **50,000** | 494.56 ns | 3,066.80 ns | — | **6.20x** | — | **0 B** / 6,436 B / — |
| **50,000** | **100,000** | 297,042.03 ns | 1,719,880.63 ns | — | **5.79x** | — | **0 B** / 1,962,531 B / — |
| **50,000** | **500,000** | 280,956.79 ns | 1,994,600.72 ns | — | **7.10x** | — | **0 B** / 2,782,022 B / — |
| **100,000** | **50,000** | 108.48 ns | 97.34 ns | — | 0.90x | — | **0 B** / 509 B / — |
| **100,000** | **100,000** | 1,383.53 ns | 9,036.06 ns | — | **6.53x** | — | **0 B** / 13,351 B / — |
| **100,000** | **500,000** | 797,707.69 ns | 7,655,385.57 ns | — | **9.60x** | — | **0 B** / 5,930,057 B / — |
| **500,000** | **50,000** | 901.71 ns | 61.08 ns | — | 0.07x | — | **0 B** / 385 B / — |
| **500,000** | **100,000** | 1,085.57 ns | 69.41 ns | — | 0.06x | — | **0 B** / 409 B / — |
| **500,000** | **500,000** | 3,680.66 ns | 18,944.02 ns | — | **5.15x** | — | **0 B** / 17,371 B / — |

#### Full Results: `ShortestDistances`

| Vertices | Arcs | Graphs.NET (Mean) | Naive (Mean) | QuikGraph (Mean) | Speedup vs Naive | Speedup vs QuikGraph | Allocated (Graphs.NET / Naive / QuikGraph) |
| :--- | :--- | ---: | ---: | ---: | ---: | ---: | ---: |
| **1** | **1** | 13.34 ns | 41.61 ns | 901.10 ns | **3.12x** | **67.58x** | **0 B** / 248 B / 2,792 B |
| **1** | **10** | 19.96 ns | 69.54 ns | 1,077.91 ns | **3.48x** | **54.00x** | **0 B** / 248 B / 2,792 B |
| **1** | **100** | 75.54 ns | 434.74 ns | 2,076.51 ns | **5.76x** | **27.49x** | **0 B** / 248 B / 2,792 B |
| **10** | **1** | 10.40 ns | 41.37 ns | 1,057.83 ns | **3.98x** | **101.72x** | **0 B** / 248 B / 2,972 B |
| **10** | **10** | 23.87 ns | 104.61 ns | 1,582.43 ns | **4.39x** | **66.36x** | **0 B** / 356 B / 4,496 B |
| **10** | **100** | 94.31 ns | 748.43 ns | 3,425.75 ns | **7.94x** | **36.34x** | **0 B** / 800 B / 7,088 B |
| **100** | **1** | 11.59 ns | 46.99 ns | 978.93 ns | **4.06x** | **84.50x** | **0 B** / 248 B / 2,972 B |
| **100** | **10** | 12.50 ns | 65.72 ns | 1,510.08 ns | **5.26x** | **120.85x** | **0 B** / 248 B / 4,476 B |
| **100** | **100** | 35.73 ns | 271.18 ns | 4,643.35 ns | **7.59x** | **129.98x** | **0 B** / 536 B / 12,120 B |
| **1,000** | **1,000** | 221.60 ns | 2,526.70 ns | 52,207.20 ns | **11.40x** | **235.63x** | **0 B** / 3,466 B / 114,406 B |
| **1,000** | **5,000** | 19,870.10 ns | 79,876.70 ns | 631,756.30 ns | **4.02x** | **31.80x** | **0 B** / 63,017 B / 535,378 B |
| **1,000** | **10,000** | 24,769.60 ns | 96,865.80 ns | 660,858.40 ns | **3.91x** | **26.68x** | **0 B** / 67,096 B / 492,810 B |
| **5,000** | **1,000** | 262.60 ns | 317.80 ns | 39,427.90 ns | **1.21x** | **150.16x** | **0 B** / 255 B / 148,441 B |
| **5,000** | **5,000** | 457.40 ns | 2,778.80 ns | 196,657.80 ns | **6.09x** | **430.77x** | **0 B** / 2,698 B / 418,042 B |
| **5,000** | **10,000** | 56,923.00 ns | 219,805.10 ns | 3,703,480.90 ns | **3.86x** | **65.07x** | **0 B** / 108,239 B / 2,177,607 B |
| **10,000** | **1,000** | 540.10 ns | 614.20 ns | 34,220.90 ns | **1.14x** | **63.36x** | **0 B** / 248 B / 153,777 B |
| **10,000** | **5,000** | 550.00 ns | 715.90 ns | 232,101.60 ns | **1.30x** | **422.05x** | **0 B** / 292 B / 542,412 B |
| **10,000** | **10,000** | 706.80 ns | 1,630.80 ns | 316,046.50 ns | **2.31x** | **447.22x** | **0 B** / 1,304 B / 776,561 B |

</details>

---

## Requirements

* **.NET 10.0** or later

## License

This project is licensed under the [MIT License](LICENSE.txt).
