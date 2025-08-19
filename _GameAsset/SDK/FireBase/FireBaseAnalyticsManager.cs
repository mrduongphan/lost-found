using System;
using UnityEngine;
using Sirenix.OdinInspector;
using Firebase.Analytics;

namespace LSCore.SDK
{
    public class FireBaseAnalyticsManager : MonoBehaviour
    {
        [SerializeField] float checkpointInterval = 60;
        [ReadOnly] public float playtimes;
        [ReadOnly] public int checkpoint;
        private void Awake()
        {
        }

       
        public void LogEvent(string nameEvent)
        {
#if !UNITY_EDITOR
    if (!SDKCaller.I.IsFirebaseInit)
        return;
    FirebaseAnalytics.LogEvent(nameEvent);
#else
            Debug.Log($"<color=yellow>{nameEvent}</color>");
#endif
        }

        public void LogEvent(string nameEvent, string parameterKey, string parameterValue)
        {
            if (!SDKCaller.I.IsFirebaseInit)
                return;
#if !UNITY_EDITOR
    FirebaseAnalytics.LogEvent(nameEvent, parameterKey, parameterValue);
#else
            Debug.Log($"<color=yellow>{ nameEvent} - {parameterKey}: {parameterValue}</color>");
#endif
        }

        public void LogEvent(string nameEvent, Parameter parameters)
        {
            if (!SDKCaller.I.IsFirebaseInit)
                return;
#if !UNITY_EDITOR
    FirebaseAnalytics.LogEvent(nameEvent, parameters);
#else
            Debug.Log($"<color=yellow>{nameEvent} - Parameter: {parameters}</color>");
#endif
        }

        public void LogEvent(string nameEvent, Parameter[] parameters)
        {
            if (!SDKCaller.I.IsFirebaseInit)
                return;
#if !UNITY_EDITOR
    FirebaseAnalytics.LogEvent( nameEvent, parameters);
#else
            Debug.Log($"<color=yellow>{nameEvent} - Parameters: {parameters.Length}</color>");
#endif
        }

        public void CheckPointEvent()
        {
            playtimes += Time.unscaledDeltaTime;

            float checkPointTime = checkpoint * checkpointInterval + checkpointInterval;

            //Old checkpoint event
            //if (playtimes >= checkPointTime && checkpoint < 60)
            //{
            //    string eventName = checkpoint + 1 >= 10 ? $"checkpoint_{checkpoint + 1}" : $"checkpoint_0{checkpoint + 1}";

            //    LogEvent(eventName);
            //    Debug.Log($"<color=yellow>{eventName}</color>");
            //    checkpoint++;
            //}

            //New checkpoint event
            if (playtimes >= checkPointTime && checkpoint <= 60)
            {
                checkpoint++;
                if (GameLauncher.Instance && checkpoint > GameLauncher.Instance.PlayerDataManager.Checkpoint)
                {
                    string eventName = checkpoint >= 10 ? $"checkpoint_{checkpoint}" : $"checkpoint_0{checkpoint}";
                    //LogEvent(eventName);
                    //SDKCaller.I?.LogEvent(eventName);

                    GameLauncher.Instance.PlayerDataManager.Checkpoint = checkpoint;
                    GameLauncher.Instance.SaveData();
                }
            }
        }
        public void HighScoreEvent(int score, int milestone, int maxScore)
        {
            int eventScore;
            if (score < maxScore)
            {
                eventScore = milestone * (score / milestone);
            }
            else
            {
                eventScore = maxScore;
            }
            LogEvent($"score_{eventScore}");
        }
    }
}

