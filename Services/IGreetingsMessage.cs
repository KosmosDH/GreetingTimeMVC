namespace GreetingTimeMVC.Services
{
    public interface IGreetingsMessage
    {
        public string GetWelcomeMessage(TimeSpan time);
        public string GetWelcomeMessage();

    }
}
