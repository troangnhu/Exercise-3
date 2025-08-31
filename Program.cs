using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise_3
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            //game_engine();
            dice_game();
        }

        static void game_engine()
        {
        int quy = 100;       // tiền quỹ ban đầu
        int win = 0, lose = 0;

        Console.WriteLine("Chao mung den voi tro choi doan so\n");

        do
        {
        Console.WriteLine($"\n== So du quy: {quy}$ | Thang: {win} | Thua: {lose}");
        Console.WriteLine("Level:\n\tKho: 4 lan choi\n\tTrung binh: 7 lan choi\n\tDe: 10 lan choi");

        int level;
        do
        {
           Console.Write("Ban chon cap do nao? [1-Kho ; 2 - Trung binh; 3 - De]: ");
        } while (!int.TryParse(Console.ReadLine(), out level) || level < 0 || level > 3);

        int solanchoi;
        if (level == 1) solanchoi = 4;
        else if (level == 2) solanchoi = 7;
        else solanchoi = 10; 
        int tienMoiVan = solanchoi;

        Random rnd = new Random();// máy nghĩ 1 số [1..100]
        int comp_num = rnd.Next(0, 100) + 1; //[1,10]
        bool is_won = false;

        // người chơi đoán số
        for (int i = 0; i < solanchoi; i++)
        {
            Console.Write($"{i + 1}. Ban doan so may [1-100]: ");
            int man_num;
            if (!int.TryParse(Console.ReadLine(), out man_num))
            {
                Console.WriteLine("Nhap sai, mat luot nay.");
                continue;
            }

            if (man_num == comp_num)
            {
                is_won = true;
                Console.WriteLine("You are Genius!.");
                break; // thoát vòng for
            }
            else
            {
                if (man_num > comp_num)
                    Console.WriteLine("So ban doan lon hon so may nghi");
                else
                    Console.WriteLine("So ban doan nho hon so may nghi");
            }
        }

        // cập nhật quỹ & thống kê
        if (is_won)
        {
            win++;
            quy += tienMoiVan;
        }
        else
        {
            Console.WriteLine($"May nghi ra so {comp_num}. Phuc khong!");
            lose++;
            quy -= tienMoiVan;
        }

        Console.WriteLine($"==> Ket qua van nay: {(is_won ? "+" : "-")}{tienMoiVan}$  | Quy hien tai: {quy}$");

        // hết tiền thì dừng
        if (quy <= 0)
        {
            Console.WriteLine("Ban da het tien. Game over!");
            break;
        }

        // hỏi chơi tiếp?
        Console.Write("\nDam choi nua khong? <c/k> ");
        string tl = Console.ReadLine();
        if (tl == null || tl.Trim().ToLower().Equals("k"))
        {
            Console.WriteLine("Bye, hen gap lai");
            break; // thoát do..while
        }

        } while (true);

        Console.WriteLine($"\nTHONG KE CUOI: Thang {win} | Thua {lose} | So du cuoi: {quy}$");
        }

        public static void dice_game()
        {
            int quy = 100;                     // quỹ ban đầu
            const int cuoc = 5;               // mức cược mỗi ván
            int win = 0, lose = 0;            // tổng thắng/thua

            // thống kê theo loại dự đoán
            int winTai = 0, winXiu = 0, winSo5 = 0;
            int loseTai = 0, loseXiu = 0, loseSo5 = 0;

            Console.WriteLine("--- Tro choi Tai-Xiu (2 xuc sac) ---");
            Console.WriteLine("tong < 5: xiu, tong > 5: tai");
            Random rnd = new Random();

            do
            {
                Console.WriteLine($"\nSo du: {quy}$ | Thang: {win} | Thua: {lose}");

                // máy tính gieo 2 con xúc xắc
                int die_1 = rnd.Next(1, 7);
                int die_2 = rnd.Next(1, 7);
                int pair_of_dice = die_1 + die_2;

                // hỏi người chơi đoán tài/xỉu/5
                string guess;
                while (true)
                {
                    Console.Write("Ban doan gi? [t=Tai / x=Xiu / 5=So 5]: ");
                    guess = Console.ReadLine()?.Trim().ToLower();
                    if (guess == "t" || guess == "tai" || guess == "x" || guess == "xiu" || guess == "5")
                        break;
                    Console.WriteLine("Nhap khong hop le, vui long nhap t/x/5.");
                }

                // kết quả thực tế theo đề: >5 = Tài, <5 = Xỉu, =5 là trường hợp đặc biệt
                string outcome = (pair_of_dice > 5) ? "tai" : (pair_of_dice < 5 ? "xiu" : "5");

                bool isWin = false;
                int delta = -cuoc; // mặc định thua trừ 5$

                if (guess == "t" || guess == "tai")
                {
                    if (outcome == "tai") { isWin = true; delta = +cuoc; winTai++; }
                    else { loseTai++; }
                }
                else if (guess == "x" || guess == "xiu")
                {
                    if (outcome == "xiu") { isWin = true; delta = +cuoc; winXiu++; }
                    else { loseXiu++; }
                }
                else // guess == "5"
                {
                    if (outcome == "5") { isWin = true; delta = +cuoc * 3; winSo5++; } // trúng số 5 được gấp 3
                    else { loseSo5++; }
                }

                quy += delta;
                if (isWin) win++; else lose++;

                Console.WriteLine($"Xuc sac: {die_1} + {die_2} = {pair_of_dice} -> {(outcome == "tai" ? "TAI" : outcome == "xiu" ? "XIU" : "SO 5")}");
                Console.WriteLine($"Ban {(isWin ? "THANG" : "THUA")} {(delta > 0 ? "+" : "")}{delta}$ | Quy hien tai: {quy}$");

                // hết tiền thì dừng
                if (quy <= 0)
                {
                    Console.WriteLine("Ban da het tien. Game over!");
                    break;
                }

                // hỏi người chơi có tiếp tục
                Console.Write("\nDam choi nua khong? <c/k> ");
                string tl = Console.ReadLine();
                if (tl == null || tl.Trim().ToLower().Equals("k"))
                {
                    Console.WriteLine("Bye, hen gap lai");
                    break; // thoát khỏi do..while
                }

            } while (true);

            // report ở đây
            Console.WriteLine("\n=== BAO CAO TONG HOP ===");
            Console.WriteLine($"Tong van: {win + lose} | Thang: {win} | Thua: {lose}");
            Console.WriteLine($"- Tai:  thang {winTai}, thua {loseTai}");
            Console.WriteLine($"- Xiu:  thang {winXiu}, thua {loseXiu}");
            Console.WriteLine($"- So 5: thang {winSo5}, thua {loseSo5}");
            Console.WriteLine($"So du cuoi: {quy}$");
        }
    }
}
