using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PolygonHeadTrigger : MonoBehaviour
{
    private Conversation conversation;
    public TextAsset text;
    public Speaker speaker;
    void Start(){
        conversation = FindObjectOfType<Conversation>();
    }
    private void OnTriggerEnter(Collider other) {
        conversation.txt = text;
        conversation.StartConversation();
        Destroy(gameObject);
    }
}
