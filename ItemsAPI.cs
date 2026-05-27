using MelonLoader;

[assembly: MelonInfo(typeof(ItemsAPI.ItemsAPI), "ItemsAPI", "0.1.0", "Shlygly", null)]
[assembly: MelonGame("ReLUGames", "MIMESIS")]
[assembly: MelonColor(255, 0, 128, 0)]

#pragma warning disable CS1591
namespace ItemsAPI
{
    public class ItemsAPI : MelonMod
    {
        public static ItemsAPI Instance { get; private set; }

        public override void OnInitializeMelon()
        {
            Instance = this;
            LoggerInstance.Msg("API Ready to use !");
        }

        public static void Log(object msg)
        {
            if (msg is Exception)
                Instance.LoggerInstance.Error(msg);
            else
                Instance.LoggerInstance.Msg(msg);
        }
    }
}
#pragma warning restore CS1591