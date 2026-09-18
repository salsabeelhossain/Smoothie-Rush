using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class TutorialController : MonoBehaviour
{
    public TMP_Text textLabel;
    public TypingEffect typingEffect;
    public Image[] cupSlots;
    public GameObject orderPanel;
    public TMP_Text orderText;
    public Button continueButton;
    public Button checkButton;
    public GameObject flavorButtonPanel;

    public FlavorColor[] flavorColors;

    [System.Serializable]
    public struct FlavorColor
    {
        public string name;
        public Color color;
    }

    public Color[] startingColors;

    public enum StepType { Dialogue, Interactive }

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

    public class Step
    {
        public StepType type;
        public string[] lines;
        public FlavorAmount[] target;
        public string orderDisplayText;

        public Step(string[] lines)
        {
            type = StepType.Dialogue;
            this.lines = lines;
        }

        public Step(FlavorAmount[] target, string orderDisplayText)
        {
            type = StepType.Interactive;
            this.target = target;
            this.orderDisplayText = orderDisplayText;
        }
    }

    public List<Step> steps = new List<Step>();
    public int stepIndex = 0;
    public int lineIndex = 0;

    public string[] filledSlots = new string[4];
    public int filledCount = 0;

    public void Start()
    {
        startingColors = new Color[cupSlots.Length];
        for (int i = 0; i < cupSlots.Length; i++)
            startingColors[i] = cupSlots[i].color;

        BuildSteps();
        RunCurrentStep();
    }

    public void BuildSteps()
    {
        steps.Add(new Step(new string[]
        {
            "hey! i'm Gojo, welcome to the smoothie shop!",
            "so here's how this place works.",
            "before you start taking orders, there's something you gotta learn first.",
            "smoothies here are all about fractions.",
            "don't stress though, i'll walk you through it."
        }));

        steps.Add(new Step(new string[]
        {
            "wait!! i didn't tell you to touch the cup yet, i need to give you the lesson first!!!",
            "don't worry, i promise it's not that hard.",
            "cup's empty right now but just picture it filled.",
            "now split it into four parts.",
            "if you fill just one of those four parts, that's one-fourth, or 1/4.",
            "fill two of them and that's two-fourths, or 2/4 or 1/2 if you wanna sound fancy.",
            "three parts filled is 3/4.",
            "all four and you're done, that's a full cup. 4/4 or just 1."
        }));

        steps.Add(new Step(new string[]
        {
            "here, try this one.",
            "half strawberry, half banana. go."
        }));
        steps.Add(new Step(
            new FlavorAmount[] { new FlavorAmount("Strawberry", 2), new FlavorAmount("Banana", 2) },
            "1/2 Strawberry\n1/2 Banana"
        ));
        steps.Add(new Step(new string[]
        {
            "see? not hard. you made your first smoothie!"
        }));

        steps.Add(new Step(new string[]
        {
            "alright let's actually make you think now.",
            "one fourth grape, one fourth kiwi, and one half orange."
        }));
        steps.Add(new Step(
            new FlavorAmount[] { new FlavorAmount("Grape", 1), new FlavorAmount("Kiwi", 1), new FlavorAmount("Orange", 2) },
            "1/4 Grape\n1/4 Kiwi\n1/2 Orange"
        ));
        steps.Add(new Step(new string[]
        {
            "nailed it! told you it wasn't that hard."
        }));

        steps.Add(new Step(new string[]
        {
            "one thing though, and I mean it.",
            "whatever's in that cup better add up to a whole smoothie.",
            "if it doesn't equal 1, you messed up somewhere."
        }));

        steps.Add(new Step(new string[]
        {
            "strawberry, kiwi, banana, grape, orange. that's your lineup.",
            "customers are gonna throw all kinds of combos at you.",
            "just read the order and do the math. you got this!",
            "ready or not?",
            "hit continue and find out."
        }));
    }

    public void RunCurrentStep()
    {
        Step step = steps[stepIndex];

        if (step.type == StepType.Dialogue)
        {
            orderPanel.SetActive(false);
            flavorButtonPanel.SetActive(false);
            checkButton.gameObject.SetActive(false);
            continueButton.gameObject.SetActive(true);

            lineIndex = 0;
            typingEffect.Run(step.lines[lineIndex], textLabel);
        }
        else
        {
            ResetCup();
            orderPanel.SetActive(true);
            orderText.text = "CUSTOMER ORDER\n" + step.orderDisplayText;
            flavorButtonPanel.SetActive(true);
            checkButton.gameObject.SetActive(true);
            continueButton.gameObject.SetActive(false);
        }
    }

    public void OnContinuePressed()
    {
        Step step = steps[stepIndex];

        if (step.type == StepType.Dialogue)
        {
            lineIndex++;
            if (lineIndex < step.lines.Length)
            {
                typingEffect.Run(step.lines[lineIndex], textLabel);
                return;
            }
        }

        if (stepIndex >= steps.Count - 1)
        {
            FindAnyObjectByType<SceneController>().changeScenes("StartGame");
            return;
        }

        stepIndex++;
        RunCurrentStep();
    }

    public void OnFlavorPressed(string flavor)
    {
        if (filledCount >= cupSlots.Length) return;

        cupSlots[filledCount].color = GetFlavorColor(flavor);
        filledSlots[filledCount] = flavor;
        filledCount++;
    }

    public void OnCheckPressed()
    {
        Step step = steps[stepIndex];
        if (step.type != StepType.Interactive) return;

        if (IsOrderCorrect(step.target))
        {
            typingEffect.Run("correct! nice job.", textLabel);
            stepIndex++;
            RunCurrentStep();
        }
        else
        {
            typingEffect.Run("not quite... check the order again and try filling the cup once more.", textLabel);
            ResetCup();
        }
    }

    public bool IsOrderCorrect(FlavorAmount[] target)
    {
        if (filledCount != 4) return false;

        for (int i = 0; i < target.Length; i++)
        {
            int count = 0;
            for (int j = 0; j < filledSlots.Length; j++)
            {
                if (filledSlots[j] == target[i].flavor) count++;
            }

            if (count != target[i].slots) return false;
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

    public Color GetFlavorColor(string flavor)
    {
        for (int i = 0; i < flavorColors.Length; i++)
        {
            if (flavorColors[i].name == flavor) return flavorColors[i].color;
        }
        return Color.white;
    }
}