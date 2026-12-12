using System;
using System.Collections.Generic;
using System.Linq;

namespace SmartClinicSystem
{
    public static class ClinicAlgorithms
    {
        // =========================================================================
        // 1. MERGE SORT -> O(n log n)
        // =========================================================================
        public static List<Patient> MergeSortByName(List<Patient> list)
        {
            if (list.Count <= 1) return list;

            int mid = list.Count / 2;
            List<Patient> left = MergeSortByName(list.GetRange(0, mid));
            List<Patient> right = MergeSortByName(list.GetRange(mid, list.Count - mid));

            return Merge(left, right);
        }

        private static List<Patient> Merge(List<Patient> left, List<Patient> right)
        {
            List<Patient> result = new List<Patient>();
            int i = 0, j = 0;

            while (i < left.Count && j < right.Count)
            {
                if (string.Compare(left[i].Name, right[j].Name, StringComparison.OrdinalIgnoreCase) <= 0)
                    result.Add(left[i++]);
                else
                    result.Add(right[j++]);
            }

            while (i < left.Count) result.Add(left[i++]);
            while (j < right.Count) result.Add(right[j++]);
            return result;
        }

        // =========================================================================
        // 2. QUICK SORT -> Avg O(n log n), Worst O(n^2)
        // =========================================================================
        public static void QuickSortByID(List<Patient> list, int low, int high)
        {
            if (low < high)
            {
                int pi = Partition(list, low, high);
                QuickSortByID(list, low, pi - 1);
                QuickSortByID(list, pi + 1, high);
            }
        }

        private static int Partition(List<Patient> list, int low, int high)
        {
            int pivot = list[high].ID;
            int i = low - 1;

            for (int j = low; j < high; j++)
            {
                if (list[j].ID <= pivot)
                {
                    i++;
                    Patient temp = list[i];
                    list[i] = list[j];
                    list[j] = temp;
                }
            }

            Patient tempPivot = list[i + 1];
            list[i + 1] = list[high];
            list[high] = tempPivot;
            return i + 1;
        }

        // =========================================================================
        // 3. BINARY SEARCH -> O(log n)
        // =========================================================================
        public static int BinarySearchByName(List<Patient> sortedList, string targetName, out int steps)
        {
            int left = 0, right = sortedList.Count - 1;
            steps = 0;

            while (left <= right)
            {
                steps++;
                int mid = (left + right) / 2;
                int comparison = string.Compare(sortedList[mid].Name, targetName, StringComparison.OrdinalIgnoreCase);

                if (comparison == 0) return mid;
                else if (comparison < 0) left = mid + 1;
                else right = mid - 1;
            }
            return -1;
        }

        // =========================================================================
        // 4. MIN-HEAP (PRIORITY QUEUE) -> O(log n)
        // =========================================================================
        public class PatientMinHeap
        {
            private List<Patient> heap = new List<Patient>();

            public void Insert(Patient patient)
            {
                heap.Add(patient);
                int index = heap.Count - 1;
                while (index > 0)
                {
                    int parent = (index - 1) / 2;
                    if (heap[index].Priority < heap[parent].Priority)
                    {
                        Swap(index, parent);
                        index = parent;
                    }
                    else break;
                }
            }

            public Patient ExtractMin()
            {
                if (heap.Count == 0) return null;
                Patient min = heap[0];
                heap[0] = heap[heap.Count - 1];
                heap.RemoveAt(heap.Count - 1);
                MinHeapify(0);
                return min;
            }

            private void MinHeapify(int i)
            {
                int smallest = i, left = 2 * i + 1, right = 2 * i + 2;
                if (left < heap.Count && heap[left].Priority < heap[smallest].Priority) smallest = left;
                if (right < heap.Count && heap[right].Priority < heap[smallest].Priority) smallest = right;

                if (smallest != i)
                {
                    Swap(i, smallest);
                    MinHeapify(smallest);
                }
            }

            private void Swap(int i, int j)
            {
                Patient temp = heap[i];
                heap[i] = heap[j];
                heap[j] = temp;
            }
        }

        // =========================================================================
        // 5. MAX-HEAP & HEAP SORT -> O(n log n)
        // =========================================================================
        public static List<Patient> HeapSortByID(List<Patient> input)
        {
            List<Patient> arr = new List<Patient>(input);
            int n = arr.Count;

            for (int i = n / 2 - 1; i >= 0; i--)
                MaxHeapify(arr, n, i);

            for (int i = n - 1; i > 0; i--)
            {
                Patient temp = arr[0];
                arr[0] = arr[i];
                arr[i] = temp;

                MaxHeapify(arr, i, 0);
            }
            return arr;
        }

        private static void MaxHeapify(List<Patient> arr, int n, int i)
        {
            int largest = i;
            int left = 2 * i + 1;
            int right = 2 * i + 2;

            if (left < n && arr[left].ID > arr[largest].ID) largest = left;
            if (right < n && arr[right].ID > arr[largest].ID) largest = right;

            if (largest != i)
            {
                Patient swap = arr[i];
                arr[i] = arr[largest];
                arr[largest] = swap;
                MaxHeapify(arr, n, largest);
            }
        }

        // =========================================================================
        // 6. BINARY SEARCH TREE (BST) & TRAVERSALS
        // =========================================================================
        public class BSTNode
        {
            public Patient Data;
            public BSTNode Left, Right;
            public BSTNode(Patient data) { Data = data; }
        }

        public class PatientBST
        {
            public BSTNode Root;

            public void Insert(Patient patient)
            {
                Root = InsertRec(Root, patient);
            }

            private BSTNode InsertRec(BSTNode root, Patient patient)
            {
                if (root == null) return new BSTNode(patient);

                if (patient.ID < root.Data.ID)
                    root.Left = InsertRec(root.Left, patient);
                else if (patient.ID > root.Data.ID)
                    root.Right = InsertRec(root.Right, patient);

                return root;
            }

            public Patient Search(int id, out int steps)
            {
                steps = 0;
                BSTNode current = Root;
                while (current != null)
                {
                    steps++;
                    if (id == current.Data.ID) return current.Data;
                    current = (id < current.Data.ID) ? current.Left : current.Right;
                }
                return null;
            }

            public void Inorder(BSTNode node, List<string> result)
            {
                if (node == null) return;
                Inorder(node.Left, result);
                result.Add($"{node.Data.ID} ({node.Data.Name})");
                Inorder(node.Right, result);
            }

            public void Preorder(BSTNode node, List<string> result)
            {
                if (node == null) return;
                result.Add($"{node.Data.ID} ({node.Data.Name})");
                Preorder(node.Left, result);
                Preorder(node.Right, result);
            }

            public void Postorder(BSTNode node, List<string> result)
            {
                if (node == null) return;
                Postorder(node.Left, result);
                Postorder(node.Right, result);
                result.Add($"{node.Data.ID} ({node.Data.Name})");
            }
        }

        // =========================================================================
        // 7. GREEDY ACTIVITY SELECTION -> O(n log n)
        // =========================================================================
        public static List<Appointment> SelectMaxAppointments(List<Appointment> appointments)
        {
            List<Appointment> selected = new List<Appointment>();
            if (appointments.Count == 0) return selected;

            appointments.Sort((a, b) => a.FinishTime.CompareTo(b.FinishTime));
            selected.Add(appointments[0]);
            int lastFinishTime = appointments[0].FinishTime;

            for (int j = 1; j < appointments.Count; j++)
            {
                if (appointments[j].StartTime >= lastFinishTime)
                {
                    selected.Add(appointments[j]);
                    lastFinishTime = appointments[j].FinishTime;
                }
            }
            return selected;
        }

        // =========================================================================
        // 8. HUFFMAN CODING (ضغط نصوص التقارير الطبية) -> O(n log n)
        // =========================================================================
        private class HuffmanNode
        {
            public char Symbol;
            public int Frequency;
            public HuffmanNode Left, Right;
        }

        public static Dictionary<char, string> BuildHuffmanCodes(string text, out int originalBits, out int compressedBits)
        {
            var freqMap = new Dictionary<char, int>();
            foreach (char c in text)
            {
                if (!freqMap.ContainsKey(c)) freqMap[c] = 0;
                freqMap[c]++;
            }

            var nodes = freqMap.Select(kv => new HuffmanNode { Symbol = kv.Key, Frequency = kv.Value }).ToList();

            while (nodes.Count > 1)
            {
                nodes = nodes.OrderBy(n => n.Frequency).ToList();
                var left = nodes[0];
                var right = nodes[1];

                var parent = new HuffmanNode
                {
                    Symbol = '\0',
                    Frequency = left.Frequency + right.Frequency,
                    Left = left,
                    Right = right
                };

                nodes.RemoveRange(0, 2);
                nodes.Add(parent);
            }

            var codes = new Dictionary<char, string>();
            if (nodes.Count == 1)
                GenerateCodesRec(nodes[0], "", codes);

            originalBits = text.Length * 8; // ترميز ASCII القياسي 8 بت لكل حرف
            compressedBits = text.Sum(c => codes[c].Length);
            return codes;
        }

        private static void GenerateCodesRec(HuffmanNode node, string code, Dictionary<char, string> codes)
        {
            if (node == null) return;
            if (node.Left == null && node.Right == null)
            {
                codes[node.Symbol] = string.IsNullOrEmpty(code) ? "0" : code;
                return;
            }
            GenerateCodesRec(node.Left, code + "0", codes);
            GenerateCodesRec(node.Right, code + "1", codes);
        }

        // =========================================================================
        // 9. MINIMUM SPANNING TREE - KRUSKAL'S ALGORITHM (ربط أقسام العيادة بأقل تكلفة)
        // =========================================================================
        public class ClinicEdge
        {
            public int From { get; set; }
            public int To { get; set; }
            public string ConnectionName { get; set; }
            public int Cost { get; set; }
        }

        public static List<ClinicEdge> ComputeClinicMST(int verticesCount, List<ClinicEdge> edges, out int totalCost)
        {
            var sortedEdges = edges.OrderBy(e => e.Cost).ToList();
            int[] parent = new int[verticesCount];
            for (int i = 0; i < verticesCount; i++) parent[i] = i;

            int Find(int x)
            {
                while (parent[x] != x) x = parent[x];
                return x;
            }

            var mst = new List<ClinicEdge>();
            totalCost = 0;

            foreach (var edge in sortedEdges)
            {
                int rootA = Find(edge.From);
                int rootB = Find(edge.To);

                if (rootA != rootB) // لا يسبب حلقة مغلقة (No Cycle)
                {
                    mst.Add(edge);
                    totalCost += edge.Cost;
                    parent[rootA] = rootB;
                }
            }
            return mst;
        }
    }
}