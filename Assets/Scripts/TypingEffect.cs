using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class TypingEffect : MonoBehaviour
{

        public float speed = 75f;

    public void Run(string textToType, TMP_Text textLabel)
    {
        StartCoroutine(TypeText(textToType, textLabel));
    }

    public IEnumerator TypeText(string textToType, TMP_Text textLabel)
    {
        
        float t = 0;
        int characterIndex = 0;

        while (characterIndex < textToType.Length)
        {
            t += Time.deltaTime * speed;
            characterIndex = Mathf.FloorToInt(t);
            characterIndex = Mathf.Clamp(characterIndex, 0, textToType.Length);

            textLabel.text = textToType.Substring(0, characterIndex);

            yield return null;
        }

        textLabel.text = textToType;
    }
}
