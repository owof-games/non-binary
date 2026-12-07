using UnityEngine;
using UnityAtoms;

public class ChangeLanguage : MonoBehaviour
{
    public LocalizationInfoVariable LocalizationInfoVariable;

    public StoryManager StoryManager;

    public TextAsset ItalianInkJSONAsset;

    public TextAsset EnglishInkJSONAsset;
    public TextAsset SpanishInkJSONAsset;
    public TextAsset RumenianInkJSONAsset;

    public void OnChooseLanguage(int languageNumber)
    {
        var currentValue = LocalizationInfoVariable.Value;
        switch (languageNumber)
        {
            case 1:
                currentValue.Current = LocalizationInfo.Languages.Italian;
                StoryManager.InkJSONAsset = ItalianInkJSONAsset;
                break;
            case 0:
                currentValue.Current = LocalizationInfo.Languages.English;
                StoryManager.InkJSONAsset = EnglishInkJSONAsset;
                break;
            case 2:
                currentValue.Current = LocalizationInfo.Languages.Spanish;
                StoryManager.InkJSONAsset = SpanishInkJSONAsset;
                break;
            case 3:
                currentValue.Current = LocalizationInfo.Languages.Rumenian;
                StoryManager.InkJSONAsset = RumenianInkJSONAsset;
                break;
            default:
                return;
        }
        LocalizationInfoVariable.Value = currentValue;
    }
}
