using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoadTrigger : MonoBehaviour
{
    [Header("Settings")]
    public string nameOfSceneToLoad;

    // Fonction utilisable depuis UnityEvent
    public void LoadScene()
    {
        if (!string.IsNullOrEmpty(nameOfSceneToLoad))
        {
            SceneManager.LoadScene(nameOfSceneToLoad);
        }
        else
        {
            Debug.LogWarning("⚠️ Aucun nom de scène défini dans LevelLoadTrigger !");
        }
    }

    // Ancien fonctionnement automatique
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            LoadScene();
        }
    }
}
