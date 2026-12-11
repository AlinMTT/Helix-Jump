using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerScript : MonoBehaviour
{
    [SerializeField] private Vector3 jumpForce = new Vector3(0, 5f, 0);

    private Rigidbody rb;
    private bool hasCollide = false;

    public TextMeshProUGUI LevelText;
    public TextMeshProUGUI BestLevelText;

    private static int level = 1;
    private static int bestLevel = 1;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        // Încărcăm cel mai bun nivel salvat pe dispozitiv (implicit 1)
        bestLevel = PlayerPrefs.GetInt("BestLevel", 1);

        // Actualizăm BestLevel dacă nivelul curent l-a depășit
        if (level > bestLevel)
        {
            bestLevel = level;
            PlayerPrefs.SetInt("BestLevel", bestLevel);
            PlayerPrefs.Save();
        }

        // Actualizăm interfața grafica la începutul scenei
        UpdateUI();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!hasCollide)
        {
            // Verificăm dacă bila a atins o platformă roșie/periculoasă
            if (collision.gameObject.CompareTag("badPlatform"))
            {
                level = 1; // Resetăm nivelul la 1
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
                return;
            }

            // Verificăm dacă bila a atins platforma de final
            if (collision.gameObject.name == "PlatformFinishPrefab")
            {
                level++; // Creștem nivelul
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
                return;
            }

            // Daca este o platforma normala, facem saritura
            hasCollide = true;
            rb.linearVelocity = Vector3.zero;
            rb.AddForce(jumpForce, ForceMode.Impulse);

            // Apelam numele corect al Coroutine-ului
            StartCoroutine(ResetCollision());
        }
    }

    IEnumerator ResetCollision()
    {
        yield return new WaitForSeconds(0.1f);
        hasCollide = false;
    }

    private void UpdateUI()
    {
        if (LevelText != null) LevelText.text = "Level: " + level;
        if (BestLevelText != null) BestLevelText.text = "BestLevel: " + bestLevel;
    }
}