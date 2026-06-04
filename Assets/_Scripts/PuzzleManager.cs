using UnityEngine;
using UnityEngine.UI;

public class PuzzleManager : MonoBehaviour
{
    [SerializeField] private Slot gemSlot;
    [SerializeField] private GameObject gemObject;
    [SerializeField] private Text hintText;

    private void Start()
    {
        if (gemSlot != null)
        {
            gemSlot.SetAvailable(false);
        }

        if (gemObject != null)
        {
            gemObject.SetActive(false);
        }

        SetHint("Перетащите ключ в первый слот, чтобы открыть дверь.");
    }

    public void OnKeyPlaced()
    {
        if (gemObject != null)
        {
            gemObject.SetActive(true);
        }

        if (gemSlot != null)
        {
            gemSlot.SetAvailable(true);
        }

        SetHint("Дверь открыта. Заберите самоцвет и перенесите его во второй слот.");
    }

    public void OnGemPlaced()
    {
        SetHint("Пазл решен: выход открыт.");
    }

    private void SetHint(string text)
    {
        if (hintText != null)
        {
            hintText.text = text;
        }
    }
}
