// lstNumber = [20, 81, 97, 63, 72, 11, 20, 15, 33, 15, 41, 20]
List<int> listNumber = new List<int> {20, 81, 97, 63, 72, 11, 20, 15, 33, 15, 41, 20};

Console.WriteLine($@"{String.Join(",", listNumber)}");
//Tính tổng các số lớn hơn 50 trong danh sách
Func<int> TinhTongCacsoTren50 = () =>
{
    int Tong = 0;
    for (int i = 0; i < listNumber.Count(); i++)
    {
        if (listNumber[i] > 50)
        {
            Tong += listNumber[i];
        }
    }

    return Tong;
};
Console.WriteLine($@"Tổng các số trên 50:{TinhTongCacsoTren50()}");

//Đếm số phần tử lớn hơn 30
Func<int> DemSoPhanTuLonHon30 = () =>
{
    int dem = 0;
    for(int i =0;i < listNumber.Count(); i++)
    {
        if(listNumber[i] > 30)
        {
            dem += 1;
        }
    }
    return dem;
};
Console.WriteLine($@"Số phần tử lớn hơn 30 là {DemSoPhanTuLonHon30()}");

//Tìm số lớn nhất trong danh sách
Func<int> SoLonNhat = () =>
{
    int SoLonNhat = listNumber[0];
    for (int i = 1; i < listNumber.Count(); i++)
    {
        if (SoLonNhat < listNumber[i])
        {
            SoLonNhat = listNumber[i];
        }
        
    }

    return SoLonNhat;
};
Console.WriteLine($@"Số lớn nhất là {SoLonNhat()}");

//Tính trung bình cộng của các số lẻ
Func<double> TrungBinhCongCacSoLe = () =>
{
    double trungbinhcongsole ;
    int tongTrungBinh = 0;
    int demsole = 0;
    for (int i = 0; i < listNumber.Count(); i++)
    {
        if (listNumber[i] % 2 != 0)
        {
            tongTrungBinh += listNumber[i];
            demsole++;
        }
    }

    trungbinhcongsole = tongTrungBinh / demsole; 
    
    return trungbinhcongsole;
};
Console.WriteLine($@"trung bình cộng của các số lẻ là {TrungBinhCongCacSoLe()}");

//In ra các số chẵn trong danh sách
Func<string> InCacSoChan = () =>
{
    string Insochan = "";
    for (int i = 0; i < listNumber.Count(); i++)
    {
        if (listNumber[i] % 2 == 0)
        {
            Insochan +=  listNumber[i] + " ";
        }
    }

    return Insochan;
};
Console.WriteLine($@"In  các số chẵn là {InCacSoChan()}");

//Tìm vị trí đầu tiên của số 20 trong danh sách
Func<int> Timvitri = () =>
{
    int timvitri = 0;
    for (int i = 0; i < listNumber.Count(); i++)
    {
        if (listNumber[i] == 20)
        {
            timvitri = i;
            break;
        }
    }

    return timvitri;
};
Console.WriteLine($@"vị trí đầu tiên của số 20 trong danh sách là {Timvitri()}");

//Tìm số lượng phần tử bằng 15 trong danh sách
Func<int> Timsoluong = () =>
{
    int timsoluong = 0;
    for(int i = 0;i< listNumber.Count(); i++)
    {
        if(listNumber[i] == 15)
        {
            timsoluong++;
        }
    }
    return timsoluong;
};
Console.WriteLine($@"số lượng phần tử bằng 15 trong danh sách là {Timsoluong()}");

//Tính tổng các số nhỏ hơn 40
Func<int> TongCacSoNhoHon40 = () =>
{
    int tongcacsonhohon40 = 0;
    for (int i = 0; i < listNumber.Count(); i++)
    {
        if (listNumber[i] < 40)
        {
            tongcacsonhohon40 += listNumber[i];
        }
    }
    return tongcacsonhohon40;
};
Console.WriteLine($@"tổng các số nhỏ hơn 40 : {TongCacSoNhoHon40()}");

//Đếm số lượng các số chia hết cho 5
Func<int> DemSoLuongChiaHetCho5 = () =>
{
    int demsoluongchiahetcho5 = 0;
    for (int i = 0; i < listNumber.Count(); i++)
    {
        if (listNumber[i] % 5 == 0)
        {
            demsoluongchiahetcho5++;
        }
    }
    return demsoluongchiahetcho5;
};
Console.WriteLine($@"số lượng các số chia hết cho 5 : {DemSoLuongChiaHetCho5()}");

//Tạo danh sách mới chỉ chứa các số nhỏ hơn 50
Func<string> DanhSachChuaNhoHon50 = () =>
{
    string danhsachchuanhohon50 = "";
    for(int i =0;i < listNumber.Count(); i++)
    {
        if(listNumber[i] < 50)
        {
            danhsachchuanhohon50 += listNumber[i] + " ";
        }
    }
    return danhsachchuanhohon50;
};
Console.WriteLine($@"danh sách mới chỉ chứa các số nhỏ hơn 50: {DanhSachChuaNhoHon50()}");