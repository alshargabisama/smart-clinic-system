using System;
using System.Collections.Generic;

namespace SmartClinicSystem
{
    public static class ClinicAlgorithms
    {
        // =========================================================================
        // 1. MERGE SORT (Divide & Conquer - Lec 3) -> O(n log n)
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
        // 2. QUICK SORT (Divide & Conquer - Lec 3) -> Avg O(n log n), Worst O(n^2)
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
        // 3. BINARY SEARCH ON ARRAY (Lec 4) -> O(log n)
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
        // 4. MIN-HEAP / PRIORITY QUEUE (Lec 4) -> O(log n)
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
        // 5. MAX-HEAP & HEAP SORT (Lec 4) -> O(n log n)
        // يرتب المرضى تصاعدياً بالرقم باستخدام بناء Max-Heap ثم استخراج الجذر
        // =========================================================================
        public static List<Patient> HeapSortByID(List<Patient> input)
        {
            List<Patient> arr = new List<Patient>(input);
            int n = arr.Count;

            // الخطوة 1: بناء شجرة Build-Max-Heap
            for (int i = n / 2 - 1; i >= 0; i--)
                MaxHeapify(arr, n, i);

            // الخطوة 2: تبديل أكبر عنصر (الجذر) مع آخر عنصر وتقليص حجم الشجرة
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
        // 6. BINARY SEARCH TREE (BST) & TREE TRAVERSALS (Lec 4)
        // القاعدة: اليسار أصغر من الجذر (Left < Root) واليمين أكبر (Right > Root)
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

            // إضافة مريض إلى الشجرة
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

            // البحث عن مريض برقم الملف داخل الشجرة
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

            // 1. Inorder Traversal (Left -> Root -> Right) يعطي الأرقام مرتبة تصاعدياً
            public void Inorder(BSTNode node, List<string> result)
            {
                if (node == null) return;
                Inorder(node.Left, result);
                result.Add($"{node.Data.ID} ({node.Data.Name})");
                Inorder(node.Right, result);
            }

            // 2. Preorder Traversal (Root -> Left -> Right)
            public void Preorder(BSTNode node, List<string> result)
            {
                if (node == null) return;
                result.Add($"{node.Data.ID} ({node.Data.Name})");
                Preorder(node.Left, result);
                Preorder(node.Right, result);
            }

            // 3. Postorder Traversal (Left -> Right -> Root)
            public void Postorder(BSTNode node, List<string> result)
            {
                if (node == null) return;
                Postorder(node.Left, result);
                Postorder(node.Right, result);
                result.Add($"{node.Data.ID} ({node.Data.Name})");
            }
        }

        // =========================================================================
        // 7. GREEDY ACTIVITY SELECTION (Lec 6) -> O(n log n)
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
    }
}