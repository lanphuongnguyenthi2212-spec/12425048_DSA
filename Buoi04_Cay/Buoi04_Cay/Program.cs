using System;
using System.Text;

namespace Buoi04_Cay
{
    class Node
    {
        public int info;
        public Node left;
        public Node right;

        public Node(int x)
        {
            info = x;
            left = null;
            right = null;
        }
    }

    class CayNhiPhan
    {
        public int NhapSoNguyen(string thongBao)
        {
            int kq;
            while (true)
            {
                Console.Write(thongBao);
                if (int.TryParse(Console.ReadLine(), out kq))
                    return kq;
                Console.WriteLine("Giá trị không hợp lệ, nhập lại số nguyên!");
            }
        }

        public Node TaoCay()
        {
            int x = NhapSoNguyen("Nhập giá trị nút (-1 là không có nút): ");
            if (x == -1) return null;

            Node p = new Node(x);
            p.left = TaoCay();
            p.right = TaoCay();
            return p;
        }

        public void Bai1()
        {
            int DemNut(Node T)
            {
                if (T == null) return 0;
                return 1 + DemNut(T.left) + DemNut(T.right);
            }

            Console.WriteLine("\n=== Bài 1: Đếm số nút trên cây nhị phân ===");
            Node root = TaoCay();
            Console.WriteLine("Số nút trên cây: " + DemNut(root));
        }

        public void Bai2()
        {
            long TongNut(Node T)
            {
                if (T == null) return 0;
                return T.info + TongNut(T.left) + TongNut(T.right);
            }

            Console.WriteLine("\n=== Bài 2: Tính tổng giá trị các nút ===");
            Node root = TaoCay();
            Console.WriteLine("Tổng giá trị các nút: " + TongNut(root));
        }

        public void Bai3()
        {
            void HienThi(Node T)
            {
                if (T == null) return;
                Console.Write(T.info + " ");
                HienThi(T.left);
                HienThi(T.right);
            }

            Console.WriteLine("\n=== Bài 3: Hiển thị giá trị các nút ===");
            Node root = TaoCay();
            if (root == null)
            {
                Console.WriteLine("Cây rỗng!");
                return;
            }
            Console.Write("Các nút trên cây: ");
            HienThi(root);
            Console.WriteLine();
        }

        public void Bai4()
        {
            void HienThiChan(Node T)
            {
                if (T == null) return;
                if (T.info % 2 == 0)
                    Console.Write(T.info + " ");
                HienThiChan(T.left);
                HienThiChan(T.right);
            }

            Console.WriteLine("\n=== Bài 4: Hiển thị các nút có giá trị chẵn ===");
            Node root = TaoCay();
            Console.Write("Các nút có giá trị chẵn: ");
            HienThiChan(root);
            Console.WriteLine();
        }

        public void Bai5()
        {
            int DemChan(Node T)
            {
                if (T == null) return 0;
                int dem = 0;
                if (T.info % 2 == 0) dem = 1;
                return dem + DemChan(T.left) + DemChan(T.right);
            }

            Console.WriteLine("\n=== Bài 5: Đếm số nút có giá trị chẵn ===");
            Node root = TaoCay();
            Console.WriteLine("Số nút có giá trị chẵn: " + DemChan(root));
        }

        public void Bai6()
        {
            Node TimNut(Node T, int giaTri)
            {
                if (T == null) return null;
                if (T.info == giaTri) return T;
                Node kq = TimNut(T.left, giaTri);
                if (kq != null) return kq;
                return TimNut(T.right, giaTri);
            }

            Console.WriteLine("\n=== Bài 6: Đếm số con của một nút ===");
            Node root = TaoCay();
            int x = NhapSoNguyen("Nhập giá trị nút cần đếm con: ");
            Node nut = TimNut(root, x);
            if (nut == null)
            {
                Console.WriteLine("Không tìm thấy nút " + x);
                return;
            }

            int soCon = 0;
            if (nut.left != null) soCon++;
            if (nut.right != null) soCon++;
            Console.WriteLine("Nút " + x + " có " + soCon + " con");
        }

        public void Bai7()
        {
            void LNR(Node T)
            {
                if (T == null) return;
                LNR(T.left);
                Console.Write(T.info + " ");
                LNR(T.right);
            }

            Console.WriteLine("\n=== Bài 7: Hiển thị các nút trên cây con trái ===");
            Node root = TaoCay();
            if (root == null || root.left == null)
            {
                Console.WriteLine("Cây con trái rỗng!");
                return;
            }

            Console.Write("Các nút trên cây con trái (LNR): ");
            LNR(root.left);
            Console.WriteLine();
        }

        public void Bai8()
        {
            void NLR(Node T)
            {
                if (T == null) return;
                Console.Write(T.info + " ");
                NLR(T.left);
                NLR(T.right);
            }

            void LNR(Node T)
            {
                if (T == null) return;
                LNR(T.left);
                Console.Write(T.info + " ");
                LNR(T.right);
            }

            void LRN(Node T)
            {
                if (T == null) return;
                LRN(T.left);
                LRN(T.right);
                Console.Write(T.info + " ");
            }

            Console.WriteLine("\n=== Bài 8: Duyệt cây theo NLR, LNR, LRN ===");
            Node root = TaoCay();
            if (root == null)
            {
                Console.WriteLine("Cây rỗng!");
                return;
            }

            Console.Write("NLR: ");
            NLR(root);
            Console.WriteLine();

            Console.Write("LNR: ");
            LNR(root);
            Console.WriteLine();

            Console.Write("LRN: ");
            LRN(root);
            Console.WriteLine();
        }

        public void ChayMenu()
        {
            while (true)
            {
                Console.WriteLine("\n=== MENU BUỔI 04 - CÂY ===");
                Console.WriteLine("1. Bài 1 - Đếm số nút trên cây");
                Console.WriteLine("2. Bài 2 - Tính tổng giá trị các nút");
                Console.WriteLine("3. Bài 3 - Hiển thị giá trị các nút");
                Console.WriteLine("4. Bài 4 - Hiển thị các nút có giá trị chẵn");
                Console.WriteLine("5. Bài 5 - Đếm số nút có giá trị chẵn");
                Console.WriteLine("6. Bài 6 - Đếm số con của một nút");
                Console.WriteLine("7. Bài 7 - Hiển thị các nút trên cây con trái");
                Console.WriteLine("8. Bài 8 - Duyệt cây theo NLR, LNR, LRN");
                Console.WriteLine("0. Thoát");

                int chon = NhapSoNguyen("Chọn bài: ");
                if (chon == 0) break;

                switch (chon)
                {
                    case 1: Bai1(); break;
                    case 2: Bai2(); break;
                    case 3: Bai3(); break;
                    case 4: Bai4(); break;
                    case 5: Bai5(); break;
                    case 6: Bai6(); break;
                    case 7: Bai7(); break;
                    case 8: Bai8(); break;
                    default:
                        Console.WriteLine("Lựa chọn không hợp lệ!");
                        break;
                }
            }
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            CayNhiPhan cay = new CayNhiPhan();
            cay.ChayMenu();
        }
    }
}