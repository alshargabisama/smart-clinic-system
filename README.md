# Smart Clinic System (C# Windows Forms)

A C# Windows Forms desktop application built for the **Analysis and Design of Algorithms** course (University of Aden, Faculty of Computer Science and Information Technology). It demonstrates how classic data structures and algorithms automate daily clinic workflows through a right-to-left (RTL) Arabic user interface.

## Core Features & Algorithms

| Clinic Feature | Algorithm / Data Structure | Time Complexity |
| :--- | :--- | :--- |
| **Alphabetical Patient Sorting** | Merge Sort (`MergeSortByName`) | $O(n \log n)$ |
| **Numeric File ID Sorting** | Quick Sort (`QuickSortByID`) & Heap Sort (`HeapSortByID`) | $O(n \log n)$ avg / $O(n^2)$ worst (Quick), $O(n \log n)$ (Heap) |
| **Search Patient by Name** | Binary Search (`BinarySearchByName`) | $O(\log n)$ |
| **Patient File Indexing & Traversals** | Binary Search Tree (`Inorder`, `Preorder`, `Postorder`) | $O(\log n)$ avg search, $O(n)$ traversal |
| **Emergency Triage Queue** | Min-Heap (`PatientMinHeap`) | $O(\log n)$ insert & extract-min |
| **Examination Room Scheduling** | Greedy Activity Selection (`SelectMaxAppointments`) | $O(n \log n)$ |
| **Medical Report Compression** | Huffman Coding (`BuildHuffmanCodes`) | $O(n \log n)$ |
| **Clinic Department Network** | Kruskal's Minimum Spanning Tree (`ComputeClinicMST`) | $O(E \log E)$ |

## Project Structure

```text
smart-clinic-system/
└── SmartClinicSystem/
    ├── Models.cs       # Patient and Appointment data models
    ├── Algorithms.cs   # Implementations of all sorting, searching, tree, heap, greedy, and graph algorithms
    └── Form1.cs        # Windows Forms RTL Arabic UI and event handlers
