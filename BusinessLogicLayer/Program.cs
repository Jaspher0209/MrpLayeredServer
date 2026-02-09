namespace BusinessLogicLayer;

class Program
{
    static void Main(string[] args)
    {
        string name, email, password;
        
        name = "Jaspher";
        email = "name@mail.com";
        password = "1234";

        try
        {
            List<IUserManagement> userManager = new List<IUserManagement>
            {
                new Registration(name, email, password),
                new Login(email, password)
            };
            
            if(userManager[0].ManageData())
                Console.WriteLine("Registration Success!");
            else
                Console.WriteLine("Registration Failed!");
            
        } catch (ArgumentException ae) 
        {
            Console.WriteLine("Ein Fehler ist aufgetreten: " + ae.Message);
        }
    }
}