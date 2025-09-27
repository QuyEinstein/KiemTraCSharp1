using System;
using System.Collections.Generic;

namespace KiemTraCSharp1
{

    public class Student
    {
        public string maSv { get; set; }
        public string name { get; set; }
        public double score { get; set; }
        public Student(string maSv, string name)
        {
            this.maSv = maSv;
            this.name = name;
        }
        public Student(string maSv, string name, double score)
        {
            this.maSv = maSv;
            this.name = name;
            this.score = score;
        }
        public void Display()
        {
            Console.WriteLine("Ma sinh vien: {0}, Ten sinh vien: {1}, Diem so: {2}", this.maSv, this.name, this.score);
        }
    }

    internal class Program
    {

        /*
         * Kiểm tra xem có muốn tiếp tục không
         */

        public static bool Exit()
        {
            Console.WriteLine("Ban co muon tiep tuc khong (Y/N): ");
            while (true)
            {
                string choice = Console.ReadLine().ToUpper();
                if (choice == "Y")
                {
                    return true;
                }
                else if (choice == "N")
                {
                    return false;
                }
                else
                {
                    Console.WriteLine("Nhap lai (Y/N): ");
                }
            }
        }

        /*
         * Xếp loại Sinh viên
         */

        public static string Xeploai(double diem)
        {
            if (diem < 5) return "truot";
            else if (diem < 6.9) return "trung binh";
            else if (diem < 8.4) return "kha";
            else return "gioi";
        }
        /*
         * Nhập điểm số (0 - 10)
         */
        public static double NhapDiem()
        {
            double diemSo;
            do
            {
                if (double.TryParse(Console.ReadLine(), out diemSo) && diemSo >= 0 && diemSo <= 10)
                {
                    return diemSo;
                }
                else
                {
                    Console.Write("Nhap lai diem so (0 - 10): \t");
                }
            } while (true);

        }

        /*
         * Nhập điểm số và xếp loại (0 - 10)
         */
        public static void Bai1()
        {
            double diemSo;
            do
            {
                Console.Write("Nhap diem so (0 - 10): \t");
                diemSo = NhapDiem();
                Console.WriteLine("Xep loai: " + Xeploai(diemSo));
            } while (Exit() == true);

        }

        /*
         * nhập bảng điểm
         */
        public static double[] BangDiem(double[] bangDiem, int n)
        {
            double[] diemSo = new double[n];
            for (int i = 0; i < n; i++)
            {
                Console.Write("Nhap diem so thu {0}: \t", i + 1);
                diemSo[i] = NhapDiem();
            }
            return bangDiem = diemSo;
        }

        /*
         *  Xuất bảng điểm
         */
        public static void XuatBangDiem(double[] bangDiem)
        {
            Console.WriteLine("Bang diem: ");
            for (int i = 0; i < bangDiem.Length; i++)
            {
                Console.WriteLine("Sinh vien {0}: {1}", i + 1, bangDiem[i]);
            }
        }

        /*
         * tìm điểm cao nhất.
         */
        public static void Max(double[] bangDiem)
        {
            int index = 0;
            for (int i = 1; i < bangDiem.Length; i++)
            {
                if (bangDiem[i] > bangDiem[index])
                {
                    index = i;
                }
            }
            Console.WriteLine("Diem cao nhat: " + bangDiem[index]);
        }

        /*
         *  tìm điểm thấp nhất.
         */
        public static void Min(double[] bangDiem)
        {
            int index = 0;
            for (int i = 1; i < bangDiem.Length; i++)
            {
                if (bangDiem[i] < bangDiem[index])
                {
                    index = i;
                }
            }
            Console.WriteLine("Diem thap nhat: " + bangDiem[index]);
        }

        /*
         * tìm điểm trung bình
         */
        public static double TrungBinh(double[] bangDiem)
        {
            double sum = 0;
            for (int i = 0; i < bangDiem.Length; i++)
            {
                sum += bangDiem[i];
            }
            return sum / bangDiem.Length;
        }

        /*
         * Nhập số lượng sinh viên và bảng điểm của họ
         * In bảng điểm, điểm cao nhất, thấp nhất, trung bình
         */
        public static void Bai2()
        {
            int n;
            double[] bangDiem;
            Console.Write("Nhap so luong sinh vien: \t");
            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out n) && n > 0)
                {
                    break;
                }
                else
                {
                    Console.Write("Nhap lai so luong sinh vien: \t");
                }
            }
            bangDiem = new double[n];
            bangDiem = BangDiem(bangDiem, n);
            //XuatBangDiem(bangDiem);
            Max(bangDiem);
            Min(bangDiem);
            TrungBinh(bangDiem);
        }


        /*
         * nhập danh sách tên sinh viên
         */
        public static void NhapList(List<string> names)
        {
            while (true)
            {
                Console.Write("Nhap ten (hoac nhap 'end' de thoat): ");
                string name = Console.ReadLine();
                if (name.ToLower() == "end")
                {
                    break;
                }
                names.Add(name);
            }
        }

        /*
         * In toàn bộ danh sách sinh viên 
         */
        public static void XuatList(List<string> names)
        {
            Console.WriteLine("Cac sinh vien da nhap: ");
            foreach (string name in names)
            {
                Console.WriteLine(name);
            }
        }

        /*
         *    Tìm và in tên sinh viên dài nhất.
         */
        public static void MaxList(List<string> names)
        {
            string maxName = "";
            foreach (string name in names)
            {
                if (name.Length > maxName.Length)
                {
                    maxName = name;
                }
            }
            Console.WriteLine("Ten dai nhat: " + maxName);
        }

        /*
         * Nhập danh sách tên sinh viên (kết thúc khi nhập "end"), in toàn bộ danh sách sinh viên và tìm và in tên sinh viên dài nhất.
         */

        public static void Bai3()
        {
            List<string> names = new List<string>();
            NhapList(names);
            XuatList(names);
            MaxList(names);
        }

        /*
         * thêm sinh viên mới.
         */
        public static void NhapSv(Dictionary<string, string> dict)
        {
            while (Exit() == true)
            {
                Console.Write("Nhap ma sinh vien: ");
                string maSv = Console.ReadLine();
                Console.Write("Nhap ten sinh vien: ");
                string name = Console.ReadLine();
                dict.Add(maSv, name);
            }
        }

        /*
         * tìm tên sinh viên theo mã SV.
         */
        public static void XuatSv(Dictionary<string, string> dict, string maSV)
        {
            if (dict.ContainsKey(maSV))
            {
                Console.WriteLine("Ma sinh vien: {0}, Ten sinh vien: {1}", maSV, dict[maSV]);
            }
            else
            {
                Console.WriteLine("Khong tim thay sinh vien voi ma {0}", maSV);
            }
        }

        /*
         * Nhập danh sách sinh viên (mã SV là key, tên SV là value), tìm tên sinh viên theo mã SV.
         */
        public static void Bai4()
        {
            Dictionary<string, string> students = new Dictionary<string, string>();
            NhapSv(students);
            Console.Write("Nhap ma sinh vien can tim: ");
            string maSV = Console.ReadLine();
            XuatSv(students, maSV);
        }

        /*
         * Nhập sinh viên vào danh sách SV
         */
        public static void NhapSv(List<Student> students)
        {

            Console.Write("Nhap ma sinh vien: ");
            string maSv = Console.ReadLine();
            Console.Write("Nhap ten sinh vien: ");
            string name = Console.ReadLine();
            Console.Write("Nhap diem so: ");
            double score = NhapDiem();
            students.Add(new Student(maSv, name, score));
        }

        /*
         * Nhập ít nhất 3 sinh viên vào danh sách SV, in danh sách sinh viên.
         * Tìm kiếm sinh viên theo tên (so sánh không phân biệt hoa thường)
         * Tìm sinh viên có điểm cao nhất.
         * Tìm tất cả sinh viên có điểm ≥ 8.
         */
        public static void Bai5()
        {
            List<Student> students = new List<Student>();
            /*
            * Nhập ít nhất 3 sinh viên vào danh sách SV
            */
            int dem = 0;
            do
            {

                NhapSv(students);
                dem++;
                if (dem >= 3)
                {
                    Console.WriteLine("Da nhap it nhat 3 sinh vien. Ban co muon tiep tuc khong?");
                    if (Exit() != true)
                    {
                        break;
                    }
                }
            } while (true);
            /*
             * In danh sách sinh viên.
             */
            foreach (var student in students)
            {
                student.Display();
            }
            Console.Write("nhap ten sv can tim:");
            string find = Console.ReadLine();
            TimSV(students, find);
            MaxDiem(students);
            TimDiem(students, 8);
        }

        /*
         * tìm sinh viên có điểm cao nhất.
         */
        public static void MaxDiem(List<Student> students)
        {
            double maxScore = students[0].score;
            foreach (var student in students)
            {
                if (student.score > maxScore)
                {
                    maxScore = student.score;
                }
            }
            Console.WriteLine("Sinh vien co diem cao nhat: " + maxScore);
        }

        /*
         * tìm tất cả sinh viên có điểm ≥ 8.
         */
        public static void TimDiem(List<Student> students, double diem = 8)
        {
            foreach (var student in students)
            {
                if (student.score >= diem)
                {
                    Console.WriteLine("Ma SV:" + student.maSv + " Ten Sv: " + student.name + " Diem: " + student.score);
                }
            }
        }

        /*
         * Tìm kiếm sinh viên theo tên (so sánh không phân biệt hoa thường)T
         */
        public static void TimSV(List<Student> students, string ten)
        {
            for (int i = 0; i < students.Count; i++)
            {
                if (students[i].name.ToUpper() == ten.ToUpper())
                {
                    Console.WriteLine("Ma SV:" + students[i].maSv + ".\tTen Sv: " + students[i].name + ".\tDiem: " + students[i].score);
                    return;
                }
            }
            Console.Write(" Khong tim thay sinh vien co ten: " + ten);
        }

        static void Main(string[] args)
        {
            Bai1();
            Bai2();
            Bai3();
            Bai4();
            Bai5();
            Console.ReadKey();
        }
    }
}
