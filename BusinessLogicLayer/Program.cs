using BusinessLogicLayer.Exceptions;

namespace BusinessLogicLayer;

class Program
{
    static void Main(string[] args)
    {
        string username, password;
        
        username = "Jaspher";
        password = "1234";

        try
        {
            List<IUserManagement> userManager = new List<IUserManagement>
            {
                new Registration(username, password),
                new Login(username, password)
            };
            
            
            
        } catch (RegistrationException ex) 
        {
            Console.WriteLine("Ein Fehler ist aufgetreten: "  + ex.Message);
        } catch(LoginException ex)
        {
            Console.WriteLine("Ein Fehler ist aufgetreten: "+ ex.Message);
        }
    }
}