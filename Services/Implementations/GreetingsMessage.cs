namespace GreetingTimeMVC.Services.Implementations
{
    public class GreetingsMessage : IGreetingsMessage
    {
        public string GetWelcomeMessage(TimeSpan time)
        {
            if (6 <= time.Hours && time.Hours < 12)
                return "Good morning!";
            if (12 <= time.Hours && time.Hours < 17)
                return "Good afternoon!";
            if (17 <= time.Hours && time.Hours < 22)
                return "Good evening!";
            return "Good night!";   
        }
        public string GetWelcomeMessage()
        {
           return GetWelcomeMessage(DateTime.Now.TimeOfDay);
        }
    }
}
