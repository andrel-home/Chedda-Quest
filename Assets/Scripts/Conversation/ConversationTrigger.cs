using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConversationTrigger : MonoBehaviour
{
    [SerializeField] bool triggerOnce = false;
    [SerializeField] TextAsset conversationScript;
    [SerializeField] bool cutscene = false;
    [SerializeField] bool automaticTrigger = false;
    private Conversation conversation;
    void Start(){
        conversation = FindObjectOfType<Conversation>();
    }

    void OnTriggerStay(){
        bool triggered = !automaticTrigger && Input.GetKeyDown("e");
        if (triggered){
            if (conversation.conversationOpen) return;

            conversation.txt = conversationScript;
            conversation.cutscene = cutscene;
            conversation.StartConversation();

            if (triggerOnce) {
                Destroy(gameObject);
                return;
            }
        }
    }

    private void OnTriggerEnter(Collider other) {
        if (!automaticTrigger) return;

        if (conversation.conversationOpen) return;

        conversation.txt = conversationScript;
        conversation.cutscene = cutscene;
        conversation.StartConversation();

        if (triggerOnce) {
            Destroy(gameObject);
            return;
        }

    }
}
