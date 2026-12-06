using System;
using System.Collections.Generic;

namespace SmartClinicSystem
{
    public static class ClinicAlgorithms
    {
        // =========================================================================
        // 1. MERGE SORT (Divide & Conquer - Lec 3) -> Time Complexity: O(n log n)
        // يرتب المرضى أبجدياً حسب الاسم
        // =========================================================================
        public static List<Patient> MergeSortByName(List<Patient> list)
        {
            // Base Case: إذا كانت القائمة تحتوي على عنصر واحد أو أقل فهي مرتبة
            if (list.Count <= 1)
                return list;

            // 1. DIVIDE: تقسيم القائمة إلى نصفين
            int mid = list.Count / 2;
            List<Patient> left = list.GetRange(0, mid);
            List<Patient> right = list.GetRange(mid, list.Count - mid);

            // 2. CONQUER: ترتيب كل نصف بشكل عودي (Recursive)
            left = MergeSortByName(left);
            right = MergeSortByName(right);

            // 3. COMBINE: دمج النصفين المرتبين في قائمة واحدة
            return Merge(left, right);
        }

        private static List<Patient> Merge(List<Patient> left, List<Patient> right)
        {
            List<Patient> result = new List<Patient>();
            int i = 0, j = 0;

            while (i < left.Count && j < right.Count)
            {
                // مقارنة الأسماء أبجدياً
                if (string.Compare(left[i].Name, right[j].Name, StringComparison.OrdinalIgnoreCase) <= 0)
                {
                    result.Add(left[i]);
                    i++;
                }
                else
                {
                    result.Add(right[j]);
                    j++;
                }
            }

            // إضافة العناصر المتبقية إن وجدت
            while (i < left.Count) result.Add(left[i++]);
            while (j < right.Count) result.Add(right[j++]);

            return result;
        }

        // =========================================================================
        // 2. QUICK SORT (Divide & Conquer - Lec 3) -> Average: O(n log n), Worst: O(n^2)
        // يرتب المرضى تصاعدياً حسب رقم الملف (ID)
        // =========================================================================
        public static void QuickSortByID(List<Patient> list, int low, int high)
        {
            if (low < high)
            {
                // إيجاد موقع المحور (Pivot) الصحيح
                int pi = Partition(list, low, high);

                // ترتيب العناصر قبل المحور وبعده
                QuickSortByID(list, low, pi - 1);
                QuickSortByID(list, pi + 1, high);
            }
        }

        private static int Partition(List<Patient> list, int low, int high)
        {
            // اختيار العنصر الأخير كـ Pivot (نفس كود الملزمة تماماً)
            int pivot = list[high].ID;
            int i = low - 1;

            for (int j = low; j < high; j++)
            {
                if (list[j].ID <= pivot)
                {
                    i++;
                    // تبديل العناصر (Swap)
                    Patient temp = list[i];
                    list[i] = list[j];
                    list[j] = temp;
                }
            }

            // وضع الـ Pivot في مكانه الصحيح
            Patient tempPivot = list[i + 1];
            list[i + 1] = list[high];
            list[high] = tempPivot;

            return i + 1;
        }

        // =========================================================================
        // 3. BINARY SEARCH (Lec 4) -> Time Complexity: O(log n)
        // يبحث عن مريض بالاسم (يشترط أن تكون القائمة مرتبة أولاً بـ Merge Sort)
        // =========================================================================
        public static int BinarySearchByName(List<Patient> sortedList, string targetName, out int steps)
        {
            int left = 0;
            int right = sortedList.Count - 1;
            steps = 0; // عداد لحساب عدد الخطوات وإثبات سرعة O(log n)

            while (left <= right)
            {
                steps++;
                int mid = (left + right) / 2;
                int comparison = string.Compare(sortedList[mid].Name, targetName, StringComparison.OrdinalIgnoreCase);

                if (comparison == 0)
                    return mid; // تم العثور على المريض في الموقع mid
                else if (comparison < 0)
                    left = mid + 1; // ابحث في النصف الأيمن
                else
                    right = mid - 1; // ابحث في النصف الأيسر
            }

            return -1; // المريض غير موجود
        }

        // =========================================================================
        // 4. MIN-HEAP / PRIORITY QUEUE (Lec 4) -> Insert/Extract: O(log n)
        // يدير طوارئ العيادة بحيث يخرج المريض ذو الأولوية الأصغر رقماً (1 = الأخطر) أولاً
        // =========================================================================
        public class PatientMinHeap
        {
            private List<Patient> heap = new List<Patient>();

            public int Count => heap.Count;

            // إضافة مريض جديد وإعادة ترتيب الشجرة للأعلى (Heapify Up)
            public void Insert(Patient patient)
            {
                heap.Add(patient);
                int index = heap.Count - 1;

                while (index > 0)
                {
                    int parentIndex = (index - 1) / 2;
                    if (heap[index].Priority < heap[parentIndex].Priority)
                    {
                        Swap(index, parentIndex);
                        index = parentIndex;
                    }
                    else
                        break;
                }
            }

            // استدعاء أخطر مريض (الجذر Root) وإعادة ترتيب الشجرة للأسفل (Min-Heapify)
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
                int smallest = i;
                int left = 2 * i + 1;
                int right = 2 * i + 2;

                if (left < heap.Count && heap[left].Priority < heap[smallest].Priority)
                    smallest = left;

                if (right < heap.Count && heap[right].Priority < heap[smallest].Priority)
                    smallest = right;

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

            public List<Patient> GetAll() => new List<Patient>(heap);
        }

        // =========================================================================
        // 5. GREEDY ACTIVITY SELECTION (Lec 6) -> Time Complexity: O(n log n)
        // يختار أكبر عدد ممكن من المواعيد غير المتداخلة في غرفة الطبيب
        // =========================================================================
        public static List<Appointment> SelectMaxAppointments(List<Appointment> appointments)
        {
            List<Appointment> selected = new List<Appointment>();
            if (appointments.Count == 0) return selected;

            // الخطوة 1: ترتيب المواعيد تصاعدياً حسب وقت الانتهاء (FinishTime)
            appointments.Sort((a, b) => a.FinishTime.CompareTo(b.FinishTime));

            // الخطوة 2: اختيار أول موعد ينتهي مبكراً
            selected.Add(appointments[0]);
            int lastFinishTime = appointments[0].FinishTime;

            // الخطوة 3: المرور على بقية المواعيد واختيار كل موعد يبدأ بعد أو عند انتهاء السابق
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