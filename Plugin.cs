using BepInEx;

namespace DanyaMod
{
    [BepInPlugin("com.danya.loool", "Danya Mod", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        private void Awake()
        {
            for (int i = 0; i < 100; i++)
            {
                Logger.LogInfo("даня ты пес ебаный ХЭЫАВХЭЖАВЫХЖЭЫАВХЖЭ");
            }
        }
    }
}
