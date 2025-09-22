namespace DependencyInjectionExample
{
    /// <summary>
    /// ClassRoom class demonstrating Constructor Dependency Injection
    /// </summary>
    public class ClassRoom
    {
        public IOgretmen Teacher { get; private set; }

        /// <summary>
        /// Constructor Injection - Teacher dependency is injected through constructor
        /// </summary>
        /// <param name="teacher">Teacher instance implementing IOgretmen interface</param>
        public ClassRoom(IOgretmen teacher)
        {
            Teacher = teacher ?? throw new ArgumentNullException(nameof(teacher));
        }

        /// <summary>
        /// Gets teacher information by calling Teacher's GetInfo method
        /// </summary>
        /// <returns>Teacher information</returns>
        public string GetTeacherInfo()
        {
            return Teacher.GetInfo();
        }
    }
}
