using System;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Networking.Transport.Relay;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;

// واجهة بسيطة بـ OnGUI: لا تحتاج Canvas ولا ربط أي شيء.
public class ConnectionUI : MonoBehaviour
{
    string joinCode = "";
    string hostCode = "";
    string status = "";
    bool busy;

    async void HostGame()
    {
        busy = true; status = "Creating room...";
        try
        {
            await SignIn();
            Allocation alloc = await RelayService.Instance.CreateAllocationAsync(1); // لاعب واحد إضافي
            NetworkManager.Singleton.GetComponent<UnityTransport>()
                .SetRelayServerData(AllocationUtils.ToRelayServerData(alloc, "dtls"));
            hostCode = await RelayService.Instance.GetJoinCodeAsync(alloc.AllocationId);
            bool started = NetworkManager.Singleton.StartHost();

if (started)
{
    NetworkMapLoader mapLoader =
        FindFirstObjectByType<NetworkMapLoader>();

    if (mapLoader != null)
    {
        mapLoader.LoadMapForEveryone();
    }
}
else
{
    status = "Failed to start Host.";
}
            status = "";
        }
        catch (Exception e) { status = "Failed: " + e.Message; Debug.LogException(e); }
        busy = false;
    }

    async void JoinGame()
    {
        if (string.IsNullOrWhiteSpace(joinCode)) { status = " Write the code"; return; }
        busy = true; status = "Joining...";
        try
        {
            await SignIn();
            JoinAllocation alloc = await RelayService.Instance.JoinAllocationAsync(joinCode.Trim().ToUpper());
            NetworkManager.Singleton.GetComponent<UnityTransport>()
                .SetRelayServerData(AllocationUtils.ToRelayServerData(alloc, "dtls"));
            NetworkManager.Singleton.StartClient();
            status = "";
        }
        catch (Exception e) { status = "Failed: " + e.Message; Debug.LogException(e); }
        busy = false;
    }

    static async System.Threading.Tasks.Task SignIn()
    {
        if (UnityServices.State != ServicesInitializationState.Initialized)
            await UnityServices.InitializeAsync();
        if (!AuthenticationService.Instance.IsSignedIn)
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
    }

    void OnGUI()
    {
        var nm = NetworkManager.Singleton;
        if (nm == null) return;

        GUI.matrix = Matrix4x4.Scale(Vector3.one * Mathf.Max(1f, Screen.height / 540f));

        // أثناء اللعب: يظهر الكود للمضيف فقط
        if (nm.IsListening)
        {
            if (nm.IsHost && hostCode != "")
                GUI.Label(new Rect(10, 10, 300, 25), "Room Code: " + hostCode);
            return;
        }

        GUILayout.BeginArea(new Rect(20, 20, 300, 300));
        GUI.enabled = !busy;
        if (GUILayout.Button("Host Game", GUILayout.Height(40))) HostGame();
        GUILayout.Space(10);
        GUILayout.Label("Room Code:");
        joinCode = GUILayout.TextField(joinCode, 12);
        if (GUILayout.Button("Join Game", GUILayout.Height(40))) JoinGame();
        GUI.enabled = true;
        GUILayout.Label(status);
        GUILayout.EndArea();
    }
}
