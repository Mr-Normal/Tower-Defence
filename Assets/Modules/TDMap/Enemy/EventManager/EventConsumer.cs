using UnityEngine;

[RequireComponent (typeof(EventQueue))]
public class EventConsumer : MonoBehaviour
{
    private EventQueue _queue;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _queue = GetComponent<EventQueue>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        EventQueue.TimeEvent timeEvent = _queue.RemoveExpired();
        while (timeEvent != null)
        {
            timeEvent.action.Invoke();
            timeEvent = _queue.RemoveExpired();
        } 
    }
}
