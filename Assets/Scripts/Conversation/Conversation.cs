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
    public AudioSource source;
    public int currentSpeaker = 0;
    [SerializeField] Animator animator;
    public Image characterImage;
    public bool conversationOpen = false;
    public bool cutscene = false;
    public bool autoProceed;
    private Player player;
    [SerializeField] List<Character> characters;

    void Start(){
        player = FindObjectOfType<Player>();
    }
    public void StartConversation(){
        autoProceed = !cutscene;
        player.inputEnabled = !cutscene;
        string text = txt.text;
        conversationList = new List<string>();
        conversationList.AddRange(text.Split("\n"));
        currentSpeaker = 0;
        conversationLine = 0;
        animator.SetTrigger("OpenConversation");
        conversationOpen = true;
        NextLine();
    }

    void EndConversation(){
        player.inputEnabled = true;
        finishedTalking = true;
        conversationOpen = false;
        animator.SetTrigger("CloseConversation");
    }

    // Start is called before the first frame update
    

    // Update is called once per frame
    void Update()
    {
        if (!conversationOpen) return;
        if (Input.GetKeyDown("space")) {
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
        // print(currentLine.Split('[', ']')[0]);
        // string command = currentLine.Split('[', ']')[0];
        // print(command);
        // if (command == null){
        //     print("Yes");
        //     conversationLine += 1;
        //     RunCommand(command);
        //     NextLine();
        //     return;
        // }
        string[] splitAtSpeaker = currentLine.Split(": ");
        string lineToSpeak = splitAtSpeaker[1];
        currentSpeaker = int.Parse(splitAtSpeaker[0]);

        finishedTalking = false;
        characterImage.sprite = characters[currentSpeaker].image;
        source.pitch = characters[currentSpeaker].speakerPitch;
        nameBox.text = $"{characters[currentSpeaker].name}:";
        StartCoroutine(ConversationSpeak(characters[currentSpeaker].voice));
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
        print(command);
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