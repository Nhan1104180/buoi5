// lstStrings = ["apple","banana","orange","kiwi","mango","pineapple","grape","melon"]
List<string> lstStrings = new List<string> {"apple","banana","orange","kiwi","mango","pineapple","grape","melon"};


Console.WriteLine($@"{string.Join(",",lstStrings)}");
//Tính độ dài của mảng
Console.WriteLine($@"Độ dài của mảng là:{lstStrings.Count()}");

//In ra các chuỗi dài hơn 5 ký tự
Func<string> InCácChuỗiDàiHơn5KýTự = () =>
{
    string chuoi = "";
    string inchuoidaihon5kytu = "";
    for (int i = 0; i < lstStrings.Count(); i++)
    {
        chuoi = lstStrings[i];
        if (chuoi.Count() > 5)
        {
            inchuoidaihon5kytu += chuoi + ",";
        }
    }
    
    return inchuoidaihon5kytu;
};
Console.WriteLine($@"các chuỗi dài hơn 5 ký tự: {InCácChuỗiDàiHơn5KýTự()}");

//Tìm chuỗi dài nhất trong mảng
Func<string> ChuoiDaiMang = () =>
{
    string chuoidaimang = lstStrings[0];
    for (int i = 1; i < lstStrings.Count(); i++)
    {
        string chuoi = lstStrings[i];
        if (chuoidaimang.Count() < chuoi.Count())
        {
            chuoidaimang = chuoi;
        }
    }
    return chuoidaimang;
};
Console.WriteLine($@"chuỗi dài nhất trong mảng: {ChuoiDaiMang()}");

//In ra các chuỗi có chứa chữ 'a'
Func<string> InChuoiChuaA = () =>
{
    string inchuoichuaA = "";
    for (int i = 0; i < lstStrings.Count(); i++)
    {
        string chuoi = lstStrings[i];
        for (int j = 0; j < chuoi.Count(); j++)
        {
            if (chuoi[j] == 'a')
            {
                inchuoichuaA += chuoi + ',';
                break;
            }
        }
    }
    return inchuoichuaA;
};
Console.WriteLine($@"các chuỗi có chứa chữ 'a': {InChuoiChuaA()}");

//Tìm chuỗi bắt đầu bằng chữ 'm'
Func<string> ChuoiBatDauBangChuM = () =>
{
    string chuoibatdaubangchuM = "";
    for (int i = 0; i < lstStrings.Count(); i++)
    {
        string chuoi = lstStrings[i];
        if (chuoi[0] == 'm')
        {
            chuoibatdaubangchuM += chuoi + ",";
        }
    }
    return chuoibatdaubangchuM;
};
Console.WriteLine($@"chuỗi bắt đầu bằng chữ 'm': {ChuoiBatDauBangChuM()}");

//Đếm số chuỗi có độ dài nhỏ hơn 6 ký tự
Func<string> DemSoChuoiNhoHon6KyTu = () =>
{
    string demsochuoinhohon6kytu = "";
    for (int i = 0; i < lstStrings.Count(); i++)
    {
        string chuoi = lstStrings[i];
        if (chuoi.Count() < 6)
        {
            demsochuoinhohon6kytu += chuoi + ",";
        }
    }
    return demsochuoinhohon6kytu;
};
Console.WriteLine($@"chuỗi có độ dài nhỏ hơn 6 ký tự:{DemSoChuoiNhoHon6KyTu()}");

//In ra chuỗi dài thứ hai trong mảng
Func<string> ChuoiDaiThuHaiMang = () =>
{
    //Tìm chuỗi dài nhất
    string chuoidaimang = lstStrings[0];
    int indexlon = 0;
    for (int i = 0; i < lstStrings.Count(); i++)
    {
        string chuoi = lstStrings[i];
        if (chuoidaimang.Count() < chuoi.Count())
        {
            indexlon = i;
        }
    }
    //Tìm Chuỗi dài thứ hai
    string chuoidaithuhaimang = "";
    for (int i = 0; i < lstStrings.Count(); i++)
    {
        //bỏ qua phần tử lớn nhất
        if (i == indexlon)
        {
            i++;
        }
        string chuoi = lstStrings[i];

        if (chuoidaithuhaimang.Count() < chuoi.Count())
        {
            chuoidaithuhaimang += chuoi ;
        }
    
    }
    return chuoidaithuhaimang;
};
Console.WriteLine($@"Chuỗi dài thứ hai:{ChuoiDaiThuHaiMang()}");

//Sắp xếp mảng theo thứ tự bảng chữ cái
Func<string> SapXepMang = () =>
{
    string sapxepmang = "";
    string tam = "";


    for (int i = 0; i < lstStrings.Count(); i++)
    {
        string chuoi = lstStrings[i];
        for (int j = i + 1; j < lstStrings.Count(); j++)
        {
            string chuoi2 = lstStrings[j];
            if (chuoi[0] > chuoi2[0])
            {
                tam = lstStrings[i];
                lstStrings[i] = lstStrings[j];
                lstStrings[j] = tam;
            }
        }
    }

    //In các thứ tự tăng dần
    for (int i = 0; i < lstStrings.Count; i++)
    {
        sapxepmang += lstStrings[i] + ",";
    }

    return sapxepmang;
};
Console.WriteLine($@"Sắp xếp mảng theo thứ tự bảng chữ cái:{SapXepMang()}");

//Chuyển tất cả các chuỗi thành chữ hoa
Func<string> ChuoiHoa = () =>
{
    string chuoihoa = "";
    for (int i = 0; i < lstStrings.Count(); i++)
    {
        string chuoi = lstStrings[i];
        chuoihoa += chuoi.ToUpper() + ",";
    }
    return chuoihoa;
};
Console.WriteLine($@"các chuỗi thành chữ hoa: {ChuoiHoa()}");

//Thay thế chuỗi "banana" bằng "pear"
Func<string> ThayTheChuoi = () =>
{
    string kq = "";
    for (int i = 0; i < lstStrings.Count(); i++)
    {
        if (lstStrings[i] == "banana")
        {
            lstStrings[i] = "pear";
        }
    }
    
     //Chuyển list sang chuỗi
    for(int i = 0; i < lstStrings.Count(); i++)
    {
        string chuoi = lstStrings[i];
        kq += chuoi + ",";
    }
    return kq;
};
Console.WriteLine($@"{ThayTheChuoi()}");