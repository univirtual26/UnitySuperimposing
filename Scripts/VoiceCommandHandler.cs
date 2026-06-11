using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows.Speech;
using UnityEngine.UI;
 
public class VoiceCommandHandler : MonoBehaviour
{
    private KeywordRecognizer keywordRecognizer;
    private Dictionary<string, System.Action> voiceCommands;
 
    public PointCloudRenderer pointCloudRenderer; // Assegna dall’Inspector
    public Text feedbackText; // UI Text per il messaggio di feedback (assegnare nell’Inspector)
 
    void Start()
    {
        voiceCommands = new Dictionary<string, System.Action>();
        voiceCommands.Add("salva nuvola", SavePointCloudCommand);
 
        // ✅ Fix del tipo: da Keys a string[]
        keywordRecognizer = new KeywordRecognizer(new List<string>(voiceCommands.Keys).ToArray());
        keywordRecognizer.OnPhraseRecognized += OnPhraseRecognized;
        keywordRecognizer.Start();
    }
 
    void OnPhraseRecognized(PhraseRecognizedEventArgs args)
    {
        Debug.Log("Comando vocale riconosciuto: " + args.text);
        voiceCommands[args.text].Invoke();
    }
 
    void SavePointCloudCommand()
    {
        if (pointCloudRenderer != null)
        {
            pointCloudRenderer.SavePointCloud();
            ShowFeedback("Nuvola salvata!");
        }
        else
        {
            Debug.LogWarning("PointCloudRenderer non assegnato.");
            ShowFeedback("Errore: punto cloud mancante");
        }
    }
 
    void ShowFeedback(string message)
    {
        if (feedbackText != null)
        {
            feedbackText.text = message;
            CancelInvoke(nameof(ClearFeedback));
            Invoke(nameof(ClearFeedback), 2.5f); // Cancella il messaggio dopo 2.5 secondi
        }
    }
 
    void ClearFeedback()
    {
        feedbackText.text = "";
    }
 
    private void OnDestroy()
    {
        if (keywordRecognizer != null && keywordRecognizer.IsRunning)
        {
            keywordRecognizer.Stop();
            keywordRecognizer.Dispose();
        }
    }
}