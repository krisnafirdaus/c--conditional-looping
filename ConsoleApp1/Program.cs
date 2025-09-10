// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");
// Console.WriteLine("===================");

// Console.Write("Masukkan umur Anda: ");
// string? inputUmur = Console.ReadLine();

int umur = 13;
char sim = 'B';

if (umur > 18)
{
    Console.WriteLine("Anda sudah dewasa!");
    Console.WriteLine("Anda sudah dewasa!");
}
else if (umur > 13)
{
    Console.WriteLine("Anda masih remaja.");
    Console.WriteLine("Anda masih remaja.");
}
else
{
    Console.WriteLine("Anda masih anak-anak.");
    Console.WriteLine("Anda masih anak-anak.");
}

// && (AND) true true = true
// && (AND) true false = false
// && (AND) false true = false
// && (AND) false false = false

// || (OR) true true = true
// || (OR) true false = true
// || (OR) false true = true
// || (OR) false false = false

// ! (NOT) true = false
// ! (NOT) false = true

if (umur > 17 && sim == 'A')
{
    Console.WriteLine("Boleh mengemudi");
}
else
{
    Console.WriteLine("Tidak boleh mengemudi");
}

// Swtich case
switch (sim)
{
    case 'A':
        Console.WriteLine("Sim A untuk mobil");
        break;
    case 'B':
        Console.WriteLine("Sim B untuk bus");
        break;
    case 'C':
        Console.WriteLine("Sim C untuk motor");
        break;
    default:
        Console.WriteLine("Sim tidak valid");
        break;
}

// looping
for (int i = 0; i < 5; i++)
{
    Console.WriteLine($"Perulangan ke-{i}");
}

// while loop
int j = 0;
while (j < 5)
{
    Console.WriteLine($"While loop ke-{j}");
    j++;
}

// do while loop
int k = 5;
do
{
    Console.WriteLine($"Do while loop ke-{k}");
    k++;
} while (k < 5);

// nested for loop
// mapping data

// contoh 3x3
// = {0,0} {0,1} {0,2}
for (int m = 0; m < 3; m++)
{
    for (int n = 0; n < 3; n++)
    {
        Console.WriteLine($"Nested loop m={m}, n={n}");
    }
}

// validasi input


// if (int.TryParse(inputUmur out int umur))
// {
//     if (umur >= 18)
//     {
//         Console.WriteLine("Anda sudah dewasa!");
//     }
//     else if (umur >= 13)
//     {
//         Console.WriteLine("Anda masih remaja.");
//     }
//     else
//     {
//         Console.WriteLine("Anda masih anak-anak.");
//     }
// }
// else
// {
//     Console.WriteLine("Input tidak valid!");
// }

// Console.WriteLine("\n===================");

// // Switch statement conditional
// Console.Write("Pilih hari (1-7): ");
// string? inputHari = Console.ReadLine();

// if (int.TryParse(inputHari, out int nomorHari))
// {
//     string namaHari = nomorHari switch
//     {
//         1 => "Senin",
//         2 => "Selasa", 
//         3 => "Rabu",
//         4 => "Kamis",
//         5 => "Jumat",
//         6 => "Sabtu",
//         7 => "Minggu",
//         _ => "Hari tidak valid"
//     };
    
//     Console.WriteLine($"Hari yang dipilih: {namaHari}");
    
//     // Nested conditional dalam switch
//     if (nomorHari >= 1 && nomorHari <= 5)
//     {
//         Console.WriteLine("Ini hari kerja.");
//     }
//     else if (nomorHari == 6 || nomorHari == 7)
//     {
//         Console.WriteLine("Ini hari libur!");
//     }
// }

// Console.WriteLine("\n===================");

// // Ternary operator
// Console.Write("Masukkan nilai (0-100): ");
// string? inputNilai = Console.ReadLine();

// if (double.TryParse(inputNilai, out double nilai))
// {
//     string grade = nilai >= 90 ? "A" :
//                    nilai >= 80 ? "B" :
//                    nilai >= 70 ? "C" :
//                    nilai >= 60 ? "D" : "F";
    
//     string status = grade == "F" ? "Tidak Lulus" : "Lulus";
    
//     Console.WriteLine($"Grade: {grade}");
//     Console.WriteLine($"Status: {status}");
// }

// Console.WriteLine("\n===================");

// // Multiple conditions dengan logical operators
// Console.Write("Masukkan suhu (Celsius): ");
// string? inputSuhu = Console.ReadLine();

// if (double.TryParse(inputSuhu, out double suhu))
// {
//     if (suhu < 0)
//     {
//         Console.WriteLine("Air membeku!");
//     }
//     else if (suhu >= 0 && suhu < 25)
//     {
//         Console.WriteLine("Cuaca dingin.");
//     }
//     else if (suhu >= 25 && suhu < 35)
//     {
//         Console.WriteLine("Cuaca hangat.");
//     }
//     else if (suhu >= 35)
//     {
//         Console.WriteLine("Cuaca panas!");
//     }
    
//     // Conditional dengan AND operator
//     if (suhu >= 20 && suhu <= 30)
//     {
//         Console.WriteLine("Suhu ideal untuk aktivitas outdoor.");
//     }
    
//     // Conditional dengan OR operator
//     if (suhu < 10 || suhu > 40)
//     {
//         Console.WriteLine("Kondisi cuaca ekstrem!");
//     }
// }
