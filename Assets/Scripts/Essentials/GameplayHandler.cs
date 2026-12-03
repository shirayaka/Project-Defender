using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;


public class GameplayHandler : MonoBehaviour
{
    public List<GameObject> PlotList = new List<GameObject>();
    public List<AIPlayer> aIPlayers = new List<AIPlayer>();
    public List<ResetPosition> resetPositions = new List<ResetPosition>();
    public List<GameObject> waveEnemies = new List<GameObject>();
    [SerializeField] private TextMeshProUGUI textPhase;
    //[SerializeField] private TextMeshProUGUI textCompletedPhase;
    private int currentPhase = 1;
    [SerializeField] private PlayerManager playerManager;
    [SerializeField] private GameObject UIFailed;
    [SerializeField] private GameObject UISuccess;
    [SerializeField] private Button buttonPlay;
    private int currentGold = 0;
    private bool allTroopsOffTriggered = false;

    void Start()
    {
        textPhase.text = "PHASE " + currentPhase;
        GameObject[] plots = GameObject.FindGameObjectsWithTag("Plot");
        foreach (GameObject plot in plots)
            RefreshPlots();

    }
    void Update()
    {
        if (allTroopsOffTriggered) return;
        // Troops Player Mati
        if (AreAllTroopsStateFalse())
        {
            allTroopsOffTriggered = true;
            OnAllTroopsOff();
        }
        // Wave Enemy Mati
        if (AreAllEnemyStateFalse())
        {
            allTroopsOffTriggered = true;
            OnAllEnemyOff();
        }
    }
    bool AreAllTroopsStateFalse()
    {
        bool foundAny = false;

        foreach (GameObject plot in PlotList)
        {
            if (plot == null) continue;

            AIPlayer[] players = plot.GetComponentsInChildren<AIPlayer>(true);

            foreach (AIPlayer ai in players)
            {
                foundAny = true;

                if (ai.troopsState)
                    return false;
            }
        }
        return foundAny;
    }
    bool AreAllEnemyStateFalse()
    {
        if (waveEnemies.Count == 0 || waveEnemies[0] == null) return false;

        bool foundAny = false;

        AIPlayer[] players = waveEnemies[0].GetComponentsInChildren<AIPlayer>(true);
        Debug.Log(waveEnemies[0].name + " | jumlah AIPlayer: " + players.Length);

        foreach (AIPlayer ai in players)
        {
            foundAny = true;
            Debug.Log("  " + ai.name + " troopsState = " + ai.troopsState);

            if (ai.troopsState)
                return false;
        }
        return foundAny;
    }

    void OnAllTroopsOff()
    {
        UIFailed.SetActive(true);
    }
    void OnAllEnemyOff()
    {
        UISuccess.SetActive(true);
    }
    public void RefreshPlots()
    {
        PlotList.Clear();
        aIPlayers.Clear();
        resetPositions.Clear();

        GameObject[] plots = GameObject.FindGameObjectsWithTag("Plot");
        foreach (GameObject plot in plots)
        {
            PlotList.Add(plot);

            AIPlayer[] ais = plot.GetComponentsInChildren<AIPlayer>(true);
            foreach (AIPlayer ai in ais)
            {
                if (!aIPlayers.Contains(ai))
                    aIPlayers.Add(ai);
            }

            ResetPosition[] rps = plot.GetComponentsInChildren<ResetPosition>(true);
            foreach (ResetPosition rp in rps)
            {
                if (!resetPositions.Contains(rp))
                    resetPositions.Add(rp);
            }
        }
        foreach (GameObject wave in waveEnemies)
        {
            ResetPosition[] rpwave = wave.GetComponentsInChildren<ResetPosition>(true);
            foreach (ResetPosition rp in rpwave)
            {
                if (!resetPositions.Contains(rp))
                    resetPositions.Add(rp);
            }
        }
    }
    public void StartWave(bool value)
    {
        foreach (AIPlayer ai in aIPlayers)
        {
            if (ai != null)
            {
                ai.enabled = value;
                waveEnemies[0].SetActive(true);
                currentGold = playerManager.PlayerGold;
            }
        }
        foreach (GameObject waveEnemy in waveEnemies)
        {
            if (waveEnemy == null) continue;

            foreach (AIPlayer ai in waveEnemy.GetComponentsInChildren<AIPlayer>(true))
            {
                ai.enabled = true;
            }
        }
        OnWaveStart();
    }
    public void DeleteWave()
    {
        allTroopsOffTriggered = false;
        if (waveEnemies.Count == 0) return;

        GameObject finished = waveEnemies[0];
        waveEnemies.RemoveAt(0);
        Destroy(finished);

        RefreshPlots();
        currentPhase++;
        textPhase.text = "PHASE " + currentPhase;

        foreach (ResetPosition rp in resetPositions)
        {
            if (rp == null) continue;

            rp.ResetPositionTroops();

            SquadBehaviour squad = rp.transform.parent.GetComponent<SquadBehaviour>();
            if (squad != null)
                squad.SquadCheck();
        }
        OnWaveDone();
    }
    public void RestartPhase()
    {
        allTroopsOffTriggered = false;
        foreach (ResetPosition rp in resetPositions)
        {
            if (rp != null)
                rp.ResetPositionTroops();
        }
        playerManager.PlayerGold = currentGold;
        OnWaveDone();
    }
    public void OnWaveStart()
    {
        foreach (GameObject plot in PlotList)
        {
            plot.GetComponent<Image>().enabled = false;
        }
    }
    public void OnWaveDone()
    {
        buttonPlay.gameObject.SetActive(true);
        foreach (GameObject plot in PlotList)
        {
            plot.GetComponent<Image>().enabled = true;
        }
    }
}
