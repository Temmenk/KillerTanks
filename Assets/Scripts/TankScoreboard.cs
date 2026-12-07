using UnityEngine;
using Photon.Pun;
using TMPro;
using System.Collections.Generic;
using System.Text;

public class TankScoreboard : MonoBehaviourPun
{
    public static TankScoreboard Instance;
    public TankCrew[] tanks;
    public TMP_Text scoreboardText;
    public TMP_Text winnerText;
    public int killsToWin = 10;

    private readonly Dictionary<int, int> kills = new();
    private int winnerID;
    public static bool MatchFinished => Instance != null && Instance.winnerID != 0;

    void Awake() { Instance = this; }
    void OnDestroy() { if (Instance == this) Instance = null; }

    public void AwardKill(int tankID)
    {
        if (!PhotonNetwork.IsMasterClient || MatchFinished) return;
        bool found = false;
        foreach (TankCrew tank in tanks)
            if (tank != null && tank.photonView.ViewID == tankID) found = true;
        if (!found) return;
        int score = GetKills(tankID) + 1;
        int winner = score >= killsToWin ? tankID : 0;
        SetScore(tankID, score, winner);
        photonView.RPC(nameof(SyncScore), RpcTarget.OthersBuffered, tankID, score, winner);
    }

    [PunRPC]
    void SyncScore(int tankID, int score, int winner, PhotonMessageInfo info)
    {
        if (info.Sender.IsMasterClient) SetScore(tankID, score, winner);
    }

    void SetScore(int tankID, int score, int winner)
    {
        kills[tankID] = score;
        if (winner != 0) winnerID = winner;
    }

    int GetKills(int tankID) => kills.TryGetValue(tankID, out int count) ? count : 0;

    string PlayerName(int id)
    {
        if (id < 0 || !PhotonNetwork.InRoom) return "EMPTY";
        var player = PhotonNetwork.CurrentRoom.GetPlayer(id);
        return player == null ? "EMPTY" : string.IsNullOrWhiteSpace(player.NickName)
            ? "Player " + id : player.NickName;
    }

    void Update()
    {
        if (!PhotonNetwork.InRoom) return;
        StringBuilder text = new StringBuilder();
        string winner = "";
        for (int i = 0; i < tanks.Length; i++)
        {
            TankCrew tank = tanks[i];
            if (tank == null) continue;
            int id = tank.photonView.ViewID;
            string name = "TANK " + (i + 1);
            text.AppendLine(name + "   " + GetKills(id) + " / " + killsToWin);
            text.AppendLine("Commander: " + PlayerName(tank.commanderID));
            text.AppendLine("Gunner: " + PlayerName(tank.gunnerID));
            text.AppendLine("Driver: " + PlayerName(tank.driverID));
            text.AppendLine();
            if (id == winnerID) winner = name + " WINS!";
        }
        if (scoreboardText != null) scoreboardText.text = text.ToString();
        if (winnerText != null) winnerText.text = winner;
    }
}
