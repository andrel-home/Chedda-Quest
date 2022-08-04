using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartTrigger : MonoBehaviour
{
    private Conversation conversation;
    void Start(){
        conversation = FindObjectOfType<Conversation>();
    }
    private void OnTriggerEnter(Collider other) {
        conversation.StartConversation();
        Destroy(gameObject);
    }
}
