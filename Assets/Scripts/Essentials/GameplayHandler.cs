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
    private int currentGold = 0;

    void Start()
    {
        textPhase.text = "PHASE " + currentPhase;
        GameObject[] plots = GameObject.FindGameObjectsWithTag("Plot");
        foreach (GameObject plot in plots)
            RefreshPlots();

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
    }
    public void DelteWave()
    {
        if (waveEnemies.Count == 0) return;

        GameObject finished = waveEnemies[0];
        waveEnemies.RemoveAt(0);
        Destroy(finished);

        RefreshPlots();
        currentPhase++;
        textPhase.text = "PHASE " + currentPhase;

        foreach (ResetPosition rp in resetPositions)
        {
            if (rp != null)
                rp.ResetPositionTroops();
        }
    }
    public void RestartPhase()
    {
        foreach (ResetPosition rp in resetPositions)
        {
            if (rp != null)
                rp.RestartPositionTroops();
        }
        playerManager.PlayerGold = currentGold;
    }
    public void RemoveTroopsOnDeath()
    {
        
    }
}
