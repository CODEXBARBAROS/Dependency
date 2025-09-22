namespace DependencyInjectionExample
{
    /// <summary>
    /// Base interface for Teacher (Ogretmen) class
    /// </summary>
    public interface IOgretmen
    {
        string FirstName { get; set; }
        string LastName { get; set; }
        string GetInfo();
    }
}
