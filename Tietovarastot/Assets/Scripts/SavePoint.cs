using UnityEngine;

// Tallennuspiste: kun pelaaja menee triggerin sisään, pelin tilatieto
// (health, score ja sijainti) tallennetaan JSON-tiedostoon.
[RequireComponent(typeof(SphereCollider))]
public class SavePoint : MonoBehaviour
{
    private void Reset()
    {
        // Varmistetaan, että collider on triggeri
        GetComponent<SphereCollider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        Player player = other.GetComponent<Player>();
        if (player != null)
        {
            player.Save();
            Debug.Log("Peli tallennettu tallennuspisteessä!");
        }
    }
}
