using System;

class MatrixProgram
{
    static int[,] A = null; // Ma trận A để lưu toàn cục

    // 1. Nhập ma trận
    static int[,] NhapMaTran(string ten)
    {
        Console.Write($"Nhap so dong ma tran {ten}: ");
        int rows = int.Parse(Console.ReadLine());
        Console.Write($"Nhap so cot ma tran {ten}: ");
        int cols = int.Parse(Console.ReadLine());

        int[,] mat = new int[rows, cols];
        Console.WriteLine($"Nhap cac phan tu cua ma tran {ten}:");
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"[{i},{j}] = ");
                mat[i, j] = int.Parse(Console.ReadLine());
            }
        }
        return mat;
    }

    // 2. Hiển thị ma trận
    static void HienThiMaTran(int[,] mat)
    {
        if (mat == null)
        {
            Console.WriteLine("Chua co ma tran!");
            return;
        }
        int rows = mat.GetLength(0);
        int cols = mat.GetLength(1);
        Console.WriteLine($"Kic thuoc: {rows} x {cols}");
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
                Console.Write(mat[i, j] + "\t");
            Console.WriteLine();
        }
    }

    // Cộng 2 ma trận
    static void CongMaTran()
    {
        if (A == null)
        {
            Console.WriteLine("Chua co ma tran A!");
            return;
        }
        Console.WriteLine("Nhap ma tran B (cung kich thuoc voi A):");
        int[,] B = NhapMaTran("B");
        if (A.GetLength(0) != B.GetLength(0) || A.GetLength(1) != B.GetLength(1))
        {
            Console.WriteLine("Kich thuoc khong hop le, khong cong duoc!");
            return;
        }
        int rows = A.GetLength(0), cols = A.GetLength(1);
        int[,] C = new int[rows, cols];
        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
                C[i, j] = A[i, j] + B[i, j];

        Console.WriteLine("Ket qua A + B:");
        HienThiMaTran(C);
    }

    // Nhân 2 ma trận
    static void NhanMaTran()
    {
        if (A == null)
        {
            Console.WriteLine("Chua co ma tran A!");
            return;
        }
        Console.WriteLine("Nhap ma tran B:");
        int[,] B = NhapMaTran("B");

        int rowsA = A.GetLength(0), colsA = A.GetLength(1);
        int rowsB = B.GetLength(0), colsB = B.GetLength(1);

        if (colsA != rowsB)
        {
            Console.WriteLine("Khong the nhan do so cot A ≠ so dong B!");
            return;
        }

        int[,] C = new int[rowsA, colsB];
        for (int i = 0; i < rowsA; i++)
            for (int j = 0; j < colsB; j++)
                for (int k = 0; k < colsA; k++)
                    C[i, j] += A[i, k] * B[k, j];

        Console.WriteLine("Ket qua A × B:");
        HienThiMaTran(C);
    }

    // Chuyển vị ma trận
    static void ChuyenVi()
    {
        if (A == null)
        {
            Console.WriteLine("Chua co ma tran A!");
            return;
        }
        int rows = A.GetLength(0);
        int cols = A.GetLength(1);
        int[,] T = new int[cols, rows];
        for (int i = 0; i < rows; i++)
            for (int j = 0; j < cols; j++)
                T[j, i] = A[i, j];

        Console.WriteLine("Ma tran chuyen vi Aᵀ:");
        HienThiMaTran(T);
    }

    // Tìm max, min
    static void TimMaxMin()
    {
        if (A == null)
        {
            Console.WriteLine("Chua có ma tran A!");
            return;
        }
        int max = A[0, 0], min = A[0, 0];
        foreach (int val in A)
        {
            if (val > max) max = val;
            if (val < min) min = val;
        }
        Console.WriteLine($"Giá trị max: {max}");
        Console.WriteLine($"Giá trị min: {min}");
    }

    // Kiểm tra vuông
    static bool LaVuong(int[,] M) => M.GetLength(0) == M.GetLength(1);

    // Định thức (đệ quy)
    static int DinhThuc(int[,] M)
    {
        int n = M.GetLength(0);
        if (n == 1) return M[0, 0];
        if (n == 2) return M[0, 0] * M[1, 1] - M[0, 1] * M[1, 0];

        int det = 0;
        for (int p = 0; p < n; p++)
        {
            int[,] temp = new int[n - 1, n - 1];
            for (int i = 1; i < n; i++)
            {
                int colIndex = 0;
                for (int j = 0; j < n; j++)
                {
                    if (j == p) continue;
                    temp[i - 1, colIndex] = M[i, j];
                    colIndex++;
                }
            }
            det += M[0, p] * (int)Math.Pow(-1, p) * DinhThuc(temp);
        }
        return det;
    }

    // Đối xứng
    static bool LaDoiXung(int[,] M)
    {
        if (!LaVuong(M)) return false;
        int n = M.GetLength(0);
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                if (M[i, j] != M[j, i]) return false;
        return true;
    }

    // Menu
    static void Main()
    {
        int choice;
        do
        {
            Console.WriteLine("\n==== MENU XU LY MA TRAN ====");
            Console.WriteLine("1. Nhap ma tran A");
            Console.WriteLine("2. Hien thi ma tran A");
            Console.WriteLine("3. Cong 2 ma tran (A + B)");
            Console.WriteLine("4. Nhan 2 ma tran (A × B)");
            Console.WriteLine("5. Chuyen vị ma tran A");
            Console.WriteLine("6. Tim gia tri lon nhat & nho nhat trong A");
            Console.WriteLine("7. (Nang cao) Tinh đinh thuc & kiem tra đoi xung");
            Console.WriteLine("0. Thoat");
            Console.Write("Chon chuc nang: ");
            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1: A = NhapMaTran("A"); break;
                case 2: HienThiMaTran(A); break;
                case 3: CongMaTran(); break;
                case 4: NhanMaTran(); break;
                case 5: ChuyenVi(); break;
                case 6: TimMaxMin(); break;
                case 7:
                    if (A == null)
                    {
                        Console.WriteLine("Chưa có ma trận A!");
                        break;
                    }
                    if (!LaVuong(A))
                    {
                        Console.WriteLine("A không phai ma tran vuong -> khong tinh đuoc đinh thuc va đoi xung!");
                        break;
                    }
                    Console.WriteLine($"Đinh thuc(A) = {DinhThuc(A)}");
                    Console.WriteLine($"A co đoi xung khong? {(LaDoiXung(A) ? "Co" : "Khong")}");
                    break;
                case 0: Console.WriteLine("Ket thuc chuong trinh"); break;
                default: Console.WriteLine("Lua chon khong hop le!"); break;
            }
        } while (choice != 0);
    }
}
