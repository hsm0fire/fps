using Unity.Netcode;

// مساعد صغير: هل هذا الجهاز هو السيرفر (الـ Host)؟
public static class NetUtil
{
    public static bool IsServer =>
        NetworkManager.Singleton != null && NetworkManager.Singleton.IsServer;
}
