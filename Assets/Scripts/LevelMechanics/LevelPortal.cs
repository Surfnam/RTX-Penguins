using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

[RequireComponent(typeof(Collider))]
public class LevelPortal : MonoBehaviour
{
    [Header("Destination")]
    [Tooltip("Exact scene name in File -> Build Settings")]
    public string targetSceneName;

    [Header("Level Exit Settings (Leave 0 if this is a Hub Portal)")]
    [Tooltip("0 = Hub Portal (no piece requirement) | 1 = Zoe's Exit | 2 = Aryan's Exit | 3 = Sarv's Exit | 4 = Anish's Exit")]
    public int levelCompletedIndex = 0;
    public int requiredPieces = 4;

    private bool isTransitioning = false;
    private int missingPiecesCount = 0;
    private float textAlpha = 0f;
    private GUIStyle warningStyle;

    private void Start()
    {
        warningStyle = new GUIStyle()
        {
            alignment = TextAnchor.UpperCenter,
            fontSize = 22,
            fontStyle = FontStyle.Bold,
            normal = { textColor = new Color32(25, 242, 102, 255) }
        };
    }

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Portal hit by: " + other.gameObject.name + " (Parent: " + other.transform.parent?.name + ")");
        if (isTransitioning || other.GetComponentInParent<PlayerController>() == null)
        {
            return;
        }

        if (levelCompletedIndex > 0)
        {
            PlayerPuzzlePiece playerPieces = other.GetComponentInParent<PlayerPuzzlePiece>();
            int currentPieces = playerPieces != null ? playerPieces.GetPieceCount() : 0;

            if (currentPieces < requiredPieces)
            {
                missingPiecesCount = requiredPieces - currentPieces;
                StopAllCoroutines();
                StartCoroutine(FadeWarningSequence());
                return;
            }

            if (levelCompletedIndex == 1 && GameProgression.storyStage < 2)
            {
                GameProgression.storyStage = 2;
            }
            else if (levelCompletedIndex == 2 && GameProgression.storyStage < 4)
            {
                GameProgression.storyStage = 4;
            }
            else if (levelCompletedIndex == 3 && GameProgression.storyStage < 6)
            {
                GameProgression.storyStage = 6;
            }
            else if (levelCompletedIndex == 4 && GameProgression.storyStage < 8)
            {
                GameProgression.storyStage = 8;
            }
        }

        Inventory inv = other.GetComponentInParent<Inventory>();
        GameProgression.SaveInventory(inv);

        isTransitioning = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(targetSceneName);
    }

    private IEnumerator FadeWarningSequence()
    {
        for (float t = 0f; t < 0.25f; t += Time.deltaTime)
        {
            textAlpha = Mathf.Lerp(0f, 1f, t / 0.25f);
            yield return null;
        }
        textAlpha = 1f;

        yield return new WaitForSeconds(2f);

        for (float t = 0f; t < 1f; t += Time.deltaTime)
        {
            textAlpha = Mathf.Lerp(1f, 0f, t / 1f);
            yield return null;
        }
        textAlpha = 0f;
    }

    private void OnGUI()
    {
        if (textAlpha > 0f)
        {
            Color original = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, textAlpha);
            Rect position = new Rect(0, 110f, Screen.width, 50f);
            GUI.Label(position, $"MISSING {missingPiecesCount} PUZZLE PIECE(S) TO ENTER", warningStyle);
            GUI.color = original;
        }
    }
}
