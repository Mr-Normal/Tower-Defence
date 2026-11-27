using UnityEngine;
using System.Collections.Generic;
using Priority_Queue;

public class EventQueue : MonoBehaviour
{
    public int maxEventSize = 10000;
    private FastPriorityQueue<TimeEvent> eventQueue;
    public delegate void EnvokeDelegate();
    private void Awake()
    {
        eventQueue = new FastPriorityQueue<TimeEvent>(maxEventSize);
    }
    public TimeEvent Add(Timer timer, EnvokeDelegate envokeDelegate)
    {
        TimeEvent timeEvent = new TimeEvent(envokeDelegate, timer);
        eventQueue.Enqueue(timeEvent, timer.expiredTimeInSeconds);
        return timeEvent;
    }

    public void Remove(TimeEvent timeEvent) {
        if(timeEvent == null) return;
        eventQueue.Remove(timeEvent);
    }

    public TimeEvent RemoveExpired()
    {
        if (eventQueue.Count > 0 && eventQueue.First.Timer.IsFinished)
        {
            return eventQueue.Dequeue();
        }
        return null;
    }

    public class TimeEvent: FastPriorityQueueNode
    {
        public EnvokeDelegate action;
        private Timer timer;

        public Timer Timer
        {
            get { return new Timer(timer); }
        }

        public TimeEvent(EnvokeDelegate envoke, Timer timer)
        {
            this.action = envoke;
            this.timer = timer;
        }
    }
}
