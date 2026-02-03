namespace PhoneDirectoryAssignment4._1
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            Person obj= new Person();
            obj.FirstName = "Amy";
            obj.LastName = "Scott";
            obj.EmailAddress = "test@test.com";
            obj.MobileNumber = "111-111-1111";

            PhoneDirectory.Contacts.Add(obj.FirstName, obj);


            Application.Run(new Form1());
        }
    }
}