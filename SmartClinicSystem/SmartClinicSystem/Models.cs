using System;

namespace SmartClinicSystem
{
    // يمثل بيانات المريض (يستخدم للترتيب، البحث، وطابور الطوارئ)
    public class Patient
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int Priority { get; set; } // 1 = طوارئ قصوى (أعلى أولوية)، 5 = حالة عادية

        public Patient(int id, string name, int priority)
        {
            ID = id;
            Name = name;
            Priority = priority;
        }
    }

    // يمثل موعد حجز غرفة الفحص (يستخدم في خوارزمية Activity Selection الجشعة)
    public class Appointment
    {
        public string PatientName { get; set; }
        public int StartTime { get; set; }  // وقت البداية (مثلاً 9 تعني 9:00 صباحاً)
        public int FinishTime { get; set; } // وقت النهاية (مثلاً 11 تعني 11:00 صباحاً)

        public Appointment(string patientName, int startTime, int finishTime)
        {
            PatientName = patientName;
            StartTime = startTime;
            FinishTime = finishTime;
        }
    }
}