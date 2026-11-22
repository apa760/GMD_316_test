using UnityEngine;
using System.Collections.Generic;
using Unity.Services.Analytics;
using Unity.Services.Core;
using UnityEngine.UnityConsent;

public class AnalyticDataCollection : MonoBehaviour
{
    private SaveSystem saveSystem;
    private int playerDistanceScore; 
    private string enemyWhoKilledPlayer; 
    
    async void Start()
    {
        playerDistanceScore = 0; 
        enemyWhoKilledPlayer = null;
        saveSystem = GetComponent<SaveSystem>();

        await UnityServices.InitializeAsync();
        EndUserConsent.SetConsentState(new ConsentState
        {
            AnalyticsIntent = ConsentStatus.Granted,
            AdsIntent = ConsentStatus.Denied
        });

    }

    
    public void TrackScore(string notUsed) 
    { 
        playerDistanceScore = saveSystem.scoreManager.currentPoints;
        var evt = new CustomEvent("playerDistanceScore")
        {
            {"distanceScore", playerDistanceScore}
        };
        AnalyticsService.Instance.RecordEvent(evt);
    } 
    
    public void TrackEnemyWhoKilledPlayer(string enemyName) 
    { 
        enemyWhoKilledPlayer = enemyName;
        var evt = new CustomEvent("enemyWhoKilledPlayer")
        {
            {"enemyWhoKilledPlayer", enemyWhoKilledPlayer}
        };
        AnalyticsService.Instance.RecordEvent(evt);
    } 
    
    public void TrackQuitButton() 
    {
        Debug.Log("Track Quit Button", this);
        bool quitButtonPressed = true;
        var evt = new CustomEvent("quitButtonPressed")
        {
            {"quitButtonPressed", quitButtonPressed}
        };
        AnalyticsService.Instance.RecordEvent(evt);
    }
}
