
using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Netcode;

public class NetworkMapLoader : MonoBehaviour
{
    private bool mapLoadingStarted;

    public void LoadMapForEveryone()
    {
        NetworkManager nm = NetworkManager.Singleton;

        if (nm == null || !nm.IsServer)
        {
            Debug.LogWarning("Only the server can load the map.");
            return;
        }

        if (mapLoadingStarted)
            return;

        mapLoadingStarted = true;

        var status = nm.SceneManager.LoadScene(
            "Map_V1",
            LoadSceneMode.Additive
        );

        if (status != SceneEventProgressStatus.Started)
        {
            mapLoadingStarted = false;
            Debug.LogError("Failed to start network map loading: " + status);
        }
    }
}
