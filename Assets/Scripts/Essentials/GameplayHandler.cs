using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GameplayHandler : MonoBehaviour
{
    public List<GameObject> PlotList = new List<GameObject>();
    public List<AIPlayer> aIPlayers = new List<AIPlayer>();
    public List<ResetPosition> resetPositions = new List<ResetPosition>();
    public List<GameObject> waveEnemies = new List<GameObject>();

    void Start()
    {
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
    }
    public void StartWave(bool value)
    {
        foreach (AIPlayer ai in aIPlayers)
        {
            if (ai != null)
            {
                ai.enabled = value;
                waveEnemies[0].SetActive(true);
            }
        }
    }
    public void DelteWave()
    {
        foreach (ResetPosition rp in resetPositions)
        {
            if (rp != null)
                rp.ResetPositionTroops();
        }
        Destroy(waveEnemies[0]);
        waveEnemies.RemoveAt(0);
    }
}
