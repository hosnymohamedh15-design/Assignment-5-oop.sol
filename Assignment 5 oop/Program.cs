namespace Assignment_5_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //#region 1-
            //ICircle circle = new Circle(5);
            //circle.DisplayShapeInfo();

            //IRectangle rectangle = new Rectangle(4, 6);
            //rectangle.DisplayShapeInfo();
            //#endregion
            //#region 2-
            //IAuthenticationService authService = new BasicAuthenticationService();
            //Console.Write("Enter Username: ");
            //string? username = Console.ReadLine();

            //Console.Write("Enter Password: ");
            //string? password = Console.ReadLine();
            //if (authService.AuthenticateUser(username, password))
            //{
            //    Console.WriteLine("Authentication successful!");
            //    Console.Write("Enter Role: ");
            //    string? role = Console.ReadLine();
            //    if (authService.AuthorizeUser(username, role))
            //    {
            //        Console.WriteLine("Authorization successful! Access granted.");
            //    }
            //    else
            //    {
            //        Console.WriteLine("Authorization failed! Access denied.");
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("Authentication failed! Invalid username or password.");

            //}
            //#endregion
            #region 3-
            //INotificationService email = new EmailNotificationService();
            //INotificationService sms = new SmsNotificationService();
            //INotificationService push = new PushNotificationService();

            //email.SendNotification("hosny@mail.com", "confirmed!");
            //sms.SendNotification("01147987069", "Your code is 1234");
            //push.SendNotification("User123", " message!"); 
            #endregion
        }
    }
}
