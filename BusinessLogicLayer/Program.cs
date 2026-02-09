using BusinessLogicLayer.Exceptions;

namespace BusinessLogicLayer;

class Program
{
    static void Main(string[] args)
    {
        string username, password;
        
        username = "";
        password = "1234";

        try
        {
            List<IUserManagement> userManager = new List<IUserManagement>
            {
                new Registration(username, password),
                new Login(username, password)
            };
            
            if(userManager[0].ManageData())
                Console.WriteLine("Registration Success!");
            else
                Console.WriteLine("Registration Failed!");
            
        } catch (RegistrationException ex) 
        {
            Console.WriteLine("Ein Fehler ist aufgetreten: "  + ex.Message);
        }
    }
}