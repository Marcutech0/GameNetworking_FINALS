using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class ApiManager : MonoBehaviour
{
    public string url = "https://localhost:7047/api/data";
    public PlayerController playerController;

    IEnumerator Start()
    {
        yield return GetPlayerData();
    }

    IEnumerator GetPlayerData()
    {
        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("[ApiManager] GET Error: " + request.error);
            }
            else
            {
                string json = request.downloadHandler.text;
                Debug.Log("[ApiManager] Raw JSON: " + json);

                PlayerData data = JsonUtility.FromJson<PlayerData>(json);

                playerController.health = data.playerHealth;
                playerController.score = data.score;
                playerController.UpdateUI();

                Vector3 newPos = new Vector3(data.playerPosition.X, data.playerPosition.Y, data.playerPosition.Z);
                playerController.transform.position = newPos;

                Debug.Log($"[ApiManager] Loaded player '{data.playerName}' with health {data.playerHealth}, score {data.score}, position {newPos}");
            }
        }
    }

    public IEnumerator SavePlayerData(PlayerData data)
    {
        string json = JsonUtility.ToJson(data);
        byte[] jsonToSend = new System.Text.UTF8Encoding().GetBytes(json);

        using (UnityWebRequest request = new UnityWebRequest(url, "POST"))
        {
            request.uploadHandler = new UploadHandlerRaw(jsonToSend);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError("[ApiManager] SAVE Error: " + request.error);
            }
            else
            {
                Debug.Log("[ApiManager] Player data saved successfully.");
            }
        }
    }

}
