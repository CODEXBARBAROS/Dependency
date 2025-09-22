namespace DependencyInjectionExample
{
    /// <summary>
    /// Teacher (Ogretmen) class implementing IOgretmen interface
    /// </summary>
    public class Teacher : IOgretmen
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public Teacher(string firstName, string lastName)
        {
            FirstName = firstName;
            LastName = lastName;
        }

        /// <summary>
        /// Returns teacher's full name information
        /// </summary>
        /// <returns>Teacher's first name and last name</returns>
        public string GetInfo()
        {
            return $"Öğretmen: {FirstName} {LastName}";
        }
    }
}
