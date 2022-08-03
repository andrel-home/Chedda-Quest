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
    private IEnumerator speaking;
    private float talkingSpeed = 0.05f;
    private bool finishedTalking = true;
    public Speaker[] speakers;
    public AudioSource source;
    private float soundSpeed = 1f;
    private int currentSpeaker = 0;
    [SerializeField] Animator animator;
    public Image characterImage;
    public bool conversationOpen = false;
    

    public void StartConversation(){
        animator.SetTrigger("Open");
        conversationOpen = true;
        NextLine();
    }

    void EndConversation(){
        finishedTalking = true;
        conversationOpen = false;
        animator.SetTrigger("Close");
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

            if (conversationLine == conversationList.Count || finishedTalking) {
                EndConversation();
                return;
            }
            NextLine();
        }

        if(Input.GetKeyUp("space")){
            talkingSpeed = 0.05f;
            // soundSpeed = 1f;
        }

    }

    void NextLine(){
        finishedTalking = false;
        StartCoroutine(ConversationSpeak(speakers[currentSpeaker].voice));
        if (speaking != null){
            StopCoroutine(speaking);
        }
        List<string> characterList = new List<string>();
        foreach(char letter in conversationList[conversationLine].ToCharArray()) {
            characterList.Add(letter.ToString());
        }
        speaking = TypeOutText(characterList);
        chatBox.text = "";
        StartCoroutine(speaking);
        conversationLine += 1;
    }

    IEnumerator TypeOutText(List<string> text){
        yield return new WaitForSeconds(0.1f);
        string currentString = "";
        foreach(string letter in text){
            currentString += letter;
            chatBox.text = currentString;
            yield return new WaitForSeconds(talkingSpeed);
        }
        finishedTalking = true;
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
            source.pitch = soundSpeed;
            source.Play();
            while (source.isPlaying) {
                yield return new WaitForSeconds(0.1f);
            }
        }
    } 
}