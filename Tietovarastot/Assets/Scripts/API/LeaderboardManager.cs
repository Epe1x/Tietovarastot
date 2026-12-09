using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using TMPro;

public class LeaderboardManager : MonoBehaviour
{
    // Korvaa porttinumero oman palvelimen porttinumerolla
    public string url = "http://localhost:5069/leaderboard";
    public TMP_Text leaderboardText;

    public void GetLeaderboard()
    {
        StartCoroutine(GetLeaderboardCoroutine());
    }

    IEnumerator GetLeaderboardCoroutine()
    {
        using UnityWebRequest request = UnityWebRequest.Get(url);
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Virhe: " + request.error);
            if (leaderboardText != null)
                leaderboardText.text = "Virhe: " + request.error;
            yield break;
        }

        string json = request.downloadHandler.text;

        // Unity tarvitsee tämän tempun listalle
        string wrappedJson = "{\"scores\":" + json + "}";

        // Muuttaa JSON-tiedoston olioksi
        ScoreList list = JsonUtility.FromJson<ScoreList>(wrappedJson);
        ShowLeaderboard(list);
    }

    // Näyttää TOP 5 listan
    void ShowLeaderboard(ScoreList list)
    {
        leaderboardText.text = "TOP 5\n";
        for (int i = 0; i < list.scores.Length; i++)
        {
            var s = list.scores[i];
            leaderboardText.text += $"{i + 1}. {s.name} - {s.points}\n";
        }
    }
}
