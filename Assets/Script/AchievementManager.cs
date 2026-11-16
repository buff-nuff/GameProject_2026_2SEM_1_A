using UnityEngine;
using TMPro;
using System.Collections;
using System;

public class AchievementManager : MonoBehaviour
{
    [Header("UI 연결")]
    [SerializeField] private GameObject achiementPanel;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private float displayTime = 3.0f;

    private int totalCollected;
    private bool firstItemUnlocked;
    private bool CollectorUnlocked;
    private bool healUnlocked;
    private bool dropUnlocked;
    private bool QeustUnlocked;
    private Coroutine popupRoutine;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(achiementPanel != null) achiementPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void UnLock(string title, string description)
    {
        if (popupRoutine != null)
        {
            StopCoroutine(popupRoutine);
            achiementPanel.SetActive(false);
        }

        popupRoutine = StartCoroutine(ShowPopup(title, description));
    }
    private IEnumerator ShowPopup(string title, string description)
    {
        if (achiementPanel != null || titleText == null || descriptionText == null)
        {
            Debug.Log("AchiementPanel의 UI가 연결 되어있지 않습니다.");
            yield break;
        }

        achiementPanel.SetActive(true);
        titleText.text = "업적 달성!\n" + title;
        descriptionText.text = description;

        yield return new WaitForSeconds(displayTime);

        achiementPanel.SetActive(false);
        popupRoutine = null;
    }
   
    public void ItemCollected(int amount)
    {
        totalCollected += amount;
        if (firstItemUnlocked == false)
        {
            firstItemUnlocked = true;
            UnLock("첫 수집", "처음으로 아이템을 획득했습니다.");
        }

        if (CollectorUnlocked == false && totalCollected >= 5)
        {
            CollectorUnlocked = true;
            UnLock("초보 수집가", "아이템을 총 5개 획득했습니다.");
        }
    }
    public void ItemUsed(string itemName)
    {
        if (healUnlocked) return;
        if (itemName == "물약" || itemName == "회복약" || itemName == "구급키트")
        {
            healUnlocked = true;
            UnLock("건강이 최고!", "회복 아이템을 처음 사용 하였습니다.");
        }
    }
    public void ItemDropped()
    {
        if (dropUnlocked) return;
        
        dropUnlocked = true;

        UnLock("과감한 정리", "아이템을 처음 버렸습니다.");
    }
    public void QuestCompleted()
    {
        if (QeustUnlocked) return;

        QeustUnlocked = true;

        UnLock("퀘스트 해결사", "퀘스트를 처음 클리어했습니다.");
    }
}
