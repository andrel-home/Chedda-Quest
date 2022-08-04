using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Conversation : MonoBehaviour
{
    public TextAsset txt;
    private List<string> conversationList; 
    private int conversationLine = 0;
    public TextMeshProUGUI chatBox;
    public TextMeshProUGUI nameBox;
    private IEnumerator speaking;
    private float talkingSpeed = 0.05f;
    private bool finishedTalking = true;
    public Speaker[] speakers;
    public AudioSource source;
    public int currentSpeaker = 1;
    [SerializeField] Animator animator;
    public Image characterImage;
    public bool conversationOpen = false;
    public bool autoProceed = false;

    public void StartConversation(){
        animator.SetTrigger("OpenConversation");
        conversationOpen = true;
        NextLine();
    }

    void EndConversation(){
        finishedTalking = true;
        conversationOpen = false;
        animator.SetTrigger("CloseConversation");
    }

    // Start is called before the first frame update
    void Start()
    {
        string text = txt.text;
        conversationList = new List<string>();
        conversationList.AddRange(text.Split("\n"));
    }
    

    // Update is called once per frame
    void Update()
    {
        if (!conversationOpen) return;
        if (Input.GetKeyDown("space")) {
            print("Next");
            talkingSpeed = 0.01f;
            // soundSpeed = 2f;
            if (autoProceed) return;
            NextLine();
        }

        if(Input.GetKeyUp("space")){
            talkingSpeed = 0.05f;
            // soundSpeed = 1f;
        }

    }

    void NextLine(){
        if (conversationLine == conversationList.Count && finishedTalking) {
            EndConversation();
            return;
        } else if (!finishedTalking){
            return;
        }
        string currentLine = conversationList[conversationLine];
        string command = currentLine.Split("[", "]");
        if (command){
            conversationLine += 1;
            RunCommand(command);
            NextLine();
            return;
        }
        string[] splitAtSpeaker = currentLine.Split(": ");
        string lineToSpeak = splitAtSpeaker[1];
        currentSpeaker = int.Parse(splitAtSpeaker[0]);

        finishedTalking = false;
        characterImage.sprite = speakers[currentSpeaker].image;
        source.pitch = speakers[currentSpeaker].speakerPitch;
        nameBox.text = $"{speakers[currentSpeaker].name}:";
        print(source.pitch);
        StartCoroutine(ConversationSpeak(speakers[currentSpeaker].voice));
        if (speaking != null){
            StopCoroutine(speaking);
        }
        List<string> characterList = new List<string>();
        foreach(char letter in lineToSpeak.ToCharArray()) {
            characterList.Add(letter.ToString());
        }
        speaking = TypeOutText(characterList);
        chatBox.text = "";
        StartCoroutine(speaking);
        conversationLine += 1;
    }

    IEnumerator TypeOutText(List<string> text){
        yield return new WaitForSeconds(0.3f);
        string currentString = "";
        foreach(string letter in text){
            currentString += letter;
            chatBox.text = currentString;
            yield return new WaitForSeconds(talkingSpeed);
        }
        finishedTalking = true;
        if (autoProceed){
            yield return new WaitForSeconds(1f);
            NextLine();
        }
    }

    void RunCommand(string command){
        if (command == "SWITCH") {
            return;
        }
    }

    public IEnumerator ConversationSpeak(AudioClip[] clips){
        while(!finishedTalking){
            int randomSound = Random.Range(0, clips.Length);
            source.clip = clips[randomSound];
            source.Play();
            while (source.isPlaying) {
                yield return new WaitForSeconds(0.1f);
            }
        }
    } 
}