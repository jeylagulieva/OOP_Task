class User : Person
{
    public override void ShowInfo()
    {
        Console.WriteLine("----- İstifadəçi məlumatları -----");
        Console.WriteLine($"Ad: {Name}");
        Console.WriteLine($"Email: {Email}");
        Console.WriteLine("Şifrə: ******");
    }
    public override void WelcomeMessage()
    {
        Console.WriteLine($"Xoş gəlmisiniz, {Name}! Qeydiyyat uğurla tamamlandı.");
    }
}
