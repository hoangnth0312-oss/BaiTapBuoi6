//Bài 1: In các số nguyên từ 1 đến 100 ra màn hình.

// for (int i = 0; i <= 100; i++)
// {
//     Console.WriteLine(i);
// }

//Bài 2: In các số chẵn trong khoảng từ 1 đến n (với n nhập từ bàn phím).

// Console.WriteLine("nhap vao mot so :");
// int a = Convert.ToInt32(Console.ReadLine());
//
// for (int i = 0; i <= a; i++)
// {
//     if (i % 2 == 0)
//     {
//         Console.Write("so duoc tao ra: ");
//         Console.WriteLine(i);
//     }
// }

//Bài 3: Tính tổng các số từ 1 đến n.
//Công thức: $S = 1 + 2 + 3 + ... + n$

// Console.WriteLine("nhap vao mot so :");
// int a = Convert.ToInt32(Console.ReadLine());
// int tong = 0;
// for (int i = 1; i <= a; i++)
// {
//     tong += i;
// }
// Console.WriteLine(tong);

//Bài 4: In bảng cửu chương của một số bất kỳ nhập từ bàn phím.

// Console.WriteLine("nhap vao mot so :");
// int a = Convert.ToInt32(Console.ReadLine());
//
// int tich;
//
// for (int i = 1; i <= 10; i++)
// {
//     tich = a * i;
//     Console.WriteLine($"{a} * {i} =" + tich);
// }

//Bài 5: Tính giai thừa.

// Console.WriteLine("nhap vao mot so :");
// int a = Convert.ToInt32(Console.ReadLine());
// long GiaiThua = 1;
//
// for (int i = 1; i <= a; i++)
// {
//     GiaiThua *= i;
// }
// Console.WriteLine($"giai thua cua {a} la: "+GiaiThua);

//Bài 6: Tính tổng phân số.

// Console.WriteLine("nhap vao mot so :");
// int a = Convert.ToInt32(Console.ReadLine());
//
// double tongPhanSo = 0;
//
// for (int i = 1; i <= a; i++)
// {
//     tongPhanSo += 1.0/i; // su dung 1.0 de tra ve kieu so thuc
// }
// Console.WriteLine(tongPhanSo);

// Số Fibonacci. In ra n số đầu tiên trong dãy Fibonacci
// (Số sau bằng tổng hai số trước: 1, 1, 2, 3, 5, 8...).

// Console.Write("nhap vao mot so : ");
// int a = Convert.ToInt32(Console.ReadLine());
// int b = 1;
// int c = 1;
// for (int i = 0; i < a; i++)
// {
//     int temp = b;
//     // gan "temp" ban dau la b=1
//     
//     b = c;
//     // gan b = c (c=1)
//     c = temp + c;
//     //gan c moi bang temp(temp da gan) + c (c = 1)
//     
//     Console.WriteLine(temp);
// }

//Bài 8: Vẽ hình chữ nhật đặc kích thước $m \times n$.

// Console.WriteLine("nhap chieu dai cua hinh");
// int a = int.Parse(Console.ReadLine());
// Console.WriteLine("Nhap chieu rong ");
// int b = int.Parse(Console.ReadLine());
//
// for (int i = 0; i < a; i++)
// {
//     for (int j = 0; j < b; j++)
//     {
//         Console.Write("* ");
//     }
//     Console.WriteLine();
// }

//Bài 9: Vẽ tam giác vuông cân có độ cao $h$.
// Plaintext
// *
// **
// ***
// ****


// Console.WriteLine("nhap chieu cao");
// int a = Convert.ToInt32(Console.ReadLine());
//
// for (int i = 1; i <= a; i++) //in ra so dong
// {
//     for (int j = 1; j <= i; j++)//in cot
//     {
//         Console.Write("* ");
//     }
//     Console.WriteLine();
//     
// }

//Bài 10: Vẽ tam giác cân (hình kim tự tháp) độ cao $h$.

Console.Write("Nhap chieu cao: ");
int h = Convert.ToInt32(Console.ReadLine());

for (int i = 1; i <= h; i++)
{
    for (int j = 1; j <= 2 * h - 1; j++)
    {
        if (j >= h - i + 1 && j <= h + i - 1)
        {
            Console.Write("*");
        }
        else
        {
            Console.Write(" ");
        }
    }
    Console.WriteLine();
}