using System;

namespace DependencyInjectionExample
{
    /// <summary>
    /// Main program demonstrating Dependency Injection with Teacher and ClassRoom classes
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Dependency Injection Örneği ===\n");

            // 1. Teacher nesnesi oluştur
            IOgretmen teacher = new Teacher("Ahmet", "Yılmaz");
            
            // 2. ClassRoom nesnesini Constructor Injection ile oluştur
            // Teacher bağımlılığı constructor aracılığıyla enjekte ediliyor
            ClassRoom classRoom = new ClassRoom(teacher);

            // 3. Öğretmen bilgilerini ekrana yazdır
            Console.WriteLine("Sınıf öğretmeni bilgileri:");
            Console.WriteLine(classRoom.GetTeacherInfo());

            Console.WriteLine("\n=== Başka bir örnek ===");

            // Farklı bir öğretmen ile başka bir sınıf oluştur
            IOgretmen teacher2 = new Teacher("Fatma", "Demir");
            ClassRoom classRoom2 = new ClassRoom(teacher2);
            
            Console.WriteLine("İkinci sınıf öğretmeni bilgileri:");
            Console.WriteLine(classRoom2.GetTeacherInfo());

            Console.WriteLine("\n=== Dependency Injection Avantajları ===");
            Console.WriteLine("- ClassRoom sınıfı Teacher sınıfına sıkı bağlı değil");
            Console.WriteLine("- IOgretmen interface'ini implement eden herhangi bir sınıf kullanılabilir");
            Console.WriteLine("- Daha esnek ve test edilebilir kod yapısı");
            Console.WriteLine("- Loose coupling (gevşek bağlılık) sağlanıyor");

            Console.WriteLine("\nProgram tamamlandı. Çıkmak için bir tuşa basın...");
            Console.ReadKey();
        }
    }
}
