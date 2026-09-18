using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class GameController : MonoBehaviour
{
    public Image[] cupSlots;

    public TMP_Text orderText;
    public TMP_Text timerText;
    public TMP_Text scoreText;
    public TMP_Text feedbackText;
    public GameObject flavorButtonPanel;
    public Button serveButton;

    public GameObject endGamePanel;
    public TMP_Text finalScoreText;

    public float totalGameTime = 120f;
    public int pointsCorrect = 10;
    public int pointsWrong = 5;

    public FlavorColor[] flavorColors;

    [System.Serializable]
    public struct FlavorColor
    {
        public string name;
        public Color color;
    }

    public int[][] splitPatterns =
    {
        new int[] { 4 },
        new int[] { 3, 1 },
        new int[] { 2, 2 },
        new int[] { 2, 1, 1 },
        new int[] { 1, 1, 1, 1 }
    };

    public struct FlavorAmount
    {
        public string flavor;
        public int slots;

        public FlavorAmount(string flavor, int slots)
        {
            this.flavor = flavor;
            this.slots = slots;
        }
    }

    public Color[] startingColors;
    public string[] filledSlots = new string[4];
    public int filledCount = 0;

    public FlavorAmount[] currentOrder;
    public int customersServed = 0;
    public int score = 0;
    public float timeRemaining;
    public bool timerRunning = false;
    public bool inputLocked = false;

    public void Start()
    {
        startingColors = new Color[cupSlots.Length];
        for (int i = 0; i < cupSlots.Length; i++)
            startingColors[i] = cupSlots[i].color;

        endGamePanel.SetActive(false);
        score = 0;
        UpdateScoreText();

        timeRemaining = totalGameTime;
        timerRunning = true;

        NextCustomer();
    }

    public void Update()
    {
        if (!timerRunning) return;

        timeRemaining -= Time.deltaTime;
        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            timerRunning = false;
            CancelInvoke(nameof(NextCustomer));
            EndGame();
        }

        timerText.text = Mathf.CeilToInt(timeRemaining).ToString();
    }

    public void NextCustomer()
    {
        if (!timerRunning) return;

        customersServed++;
        inputLocked = false;
        feedbackText.text = "";

        currentOrder = GenerateRandomOrder();
        orderText.text = BuildOrderDisplayText(currentOrder);

        ResetCup();
        flavorButtonPanel.SetActive(true);
        serveButton.interactable = true;
    }

    public FlavorAmount[] GenerateRandomOrder()
    {
        int[] pattern = splitPatterns[Random.Range(0, splitPatterns.Length)];

        var pool = new List<string>();
        for (int i = 0; i < flavorColors.Length; i++)
            pool.Add(flavorColors[i].name);

        var order = new FlavorAmount[pattern.Length];
        for (int i = 0; i < pattern.Length; i++)
        {
            int pick = Random.Range(0, pool.Count);
            order[i] = new FlavorAmount(pool[pick], pattern[i]);
            pool.RemoveAt(pick);
        }

        return order;
    }

    public string BuildOrderDisplayText(FlavorAmount[] order)
    {
        string result = "CUSTOMER ORDER\n";
        for (int i = 0; i < order.Length; i++)
        {
            result += order[i].slots + "/4 " + order[i].flavor;
            if (i < order.Length - 1) result += "\n";
        }
        return result;
    }

    public void OnFlavorPressed(string flavor)
    {
        if (inputLocked) return;
        if (filledCount >= cupSlots.Length) return;

        cupSlots[filledCount].color = GetFlavorColor(flavor);
        filledSlots[filledCount] = flavor;
        filledCount++;
    }

    public void OnServePressed()
    {
        if (inputLocked) return;
        if (filledCount < 4)
        {
            feedbackText.text = "Fill the whole cup first!";
            return;
        }

        HandleResult(IsOrderCorrect(currentOrder));
    }

    public void HandleResult(bool wasCorrect)
    {
        inputLocked = true;
        serveButton.interactable = false;

        if (wasCorrect)
        {
            score += pointsCorrect;
            feedbackText.text = "Correct! +" + pointsCorrect;
        }
        else
        {
            score -= pointsWrong;
            feedbackText.text = "Wrong! -" + pointsWrong;
        }

        UpdateScoreText();
        Invoke(nameof(NextCustomer), 1f);
    }

    public bool IsOrderCorrect(FlavorAmount[] target)
    {
        if (filledCount != 4) return false;

        var counts = new Dictionary<string, int>();
        for (int i = 0; i < filledSlots.Length; i++)
        {
            string f = filledSlots[i];
            if (f == null) continue;
            if (!counts.ContainsKey(f)) counts[f] = 0;
            counts[f]++;
        }

        for (int i = 0; i < target.Length; i++)
        {
            FlavorAmount fa = target[i];
            if (!counts.ContainsKey(fa.flavor) || counts[fa.flavor] != fa.slots)
                return false;
        }

        return true;
    }

    public void ResetCup()
    {
        filledCount = 0;
        for (int i = 0; i < cupSlots.Length; i++)
        {
            cupSlots[i].color = startingColors[i];
            filledSlots[i] = null;
        }
    }

    public void UpdateScoreText()
    {
        scoreText.text = "Score: " + score;
    }

    public void EndGame()
    {
        timerRunning = false;
        CancelInvoke(nameof(NextCustomer));
        flavorButtonPanel.SetActive(false);
        serveButton.interactable = false;
        orderText.text = "";
        timerText.text = "";
        feedbackText.text = "";

        endGamePanel.SetActive(true);
        finalScoreText.text = "Final Score: " + score;
    }

    public Color GetFlavorColor(string flavor)
    {
        for (int i = 0; i < flavorColors.Length; i++)
        {
            if (flavorColors[i].name == flavor) return flavorColors[i].color;
        }
        return Color.white;
    }
}