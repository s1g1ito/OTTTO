
using TMPro;
using UnityEngine;

public class ItemManager : MonoBehaviour
{
    public int itemCount = 0;
    public TMP_Text itemText;

    public GameObject puzzle;

    private void Start()
    {
        UpdateUI();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Item"))
        {
            itemCount++;
            UpdateUI();
            Destroy(other.gameObject);

            if (itemCount == 8 && puzzle != null)
            {
                puzzle.SetActive(true);
            }
        }
    }

    // パズルピースの取得数を初期化
    public void ResetItems()
    {
        itemCount = 0;

        // パズルを非表示にする
        if (puzzle != null)
        {
            puzzle.SetActive(false);
        }

        // UIを更新
        UpdateUI();

        Debug.Log("パズルピースを初期化しました");
    }

    // UIの更新
    public void UpdateUI()
    {
        if (itemText != null)
        {
            itemText.text = "Item: " + itemCount;
        }
    }
}
