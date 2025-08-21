// StatsDisplay.cs
// This script updates the UI Text elements with stats from the agent.

using UnityEngine;
using UnityEngine.UI; // Required for UI elements

public class StatsDisplay : MonoBehaviour
{
    public Text EpisodeText;
    public Text TimerText;

    // Updates the episode count text
    public void UpdateEpisode(int episode)
    {
        EpisodeText.text = "Attempt: " + episode;
    }

    // Updates the timer text
    public void UpdateTimer(float time)
    {
        TimerText.text = "Time: " + time.ToString("F2");
    }
}
