using UnityEngine;

// Tilatieto, joka tallennetaan JSON-tiedostoon
[System.Serializable]
public class PlayerData
{
    public int health;
    public int score;
    public float[] position = new float[3];

    public PlayerData(Player player)
    {
        health = player.CurrentHealth;
        score = player.CurrentScore;

        Vector3 pos = player.transform.position;
        position[0] = pos.x;
        position[1] = pos.y;
        position[2] = pos.z;
    }
}
