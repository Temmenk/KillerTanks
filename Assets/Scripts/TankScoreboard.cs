using UnityEngine;
using Unity.Netcode;
using TMPro;
using System.Text;

public class TankScoreboard : NetworkBehaviour
{
    public static TankScoreboard Instance;
    public NetcodeTankCrew[] tanks;
    public TMP_Text scoreboardText, winnerText;
    public int killsToWin = 10;
    private NetworkList<int> kills;
    private NetworkVariable<int> winner = new(-1);
    public static bool MatchFinished => Instance != null && Instance.IsSpawned && Instance.winner.Value >= 0;
    void Awake() { Instance = this; kills = new NetworkList<int>(); }
    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            kills.Clear();
            for (int i = 0; tanks != null && i < tanks.Length; i++) kills.Add(0);
        }
    }
    public void AwardKill(ulong tankID)
    {
        if (!IsServer || !IsSpawned || MatchFinished || tanks == null) return;
        for (int i = 0; i < tanks.Length && i < kills.Count; i++)
        {
            if (tanks[i] == null || !tanks[i].IsSpawned || tanks[i].NetworkObjectId != tankID) continue;
            kills[i] = kills[i] + 1;
            if (kills[i] >= killsToWin) winner.Value = i;
            break;
        }
    }
    string PlayerName(ulong id) => id == ulong.MaxValue ? "EMPTY" : "Player " + id;
    void Update()
    {
        if (!IsSpawned || tanks == null) return;
        var text = new StringBuilder();
        for (int i = 0; i < tanks.Length && i < kills.Count; i++)
        {
            var tank = tanks[i];
            if (tank == null) continue;
            text.AppendLine($"TANK {i + 1}   {kills[i]} / {killsToWin}");
            text.AppendLine("Commander: " + PlayerName(tank.commanderID.Value));
            text.AppendLine("Gunner: " + PlayerName(tank.gunnerID.Value));
            text.AppendLine("Driver: " + PlayerName(tank.driverID.Value));
            text.AppendLine();
        }
        if (scoreboardText != null) scoreboardText.text = text.ToString();
        if (winnerText != null) winnerText.text = winner.Value < 0 ? "" : $"TANK {winner.Value + 1} WINS!";
    }
    public override void OnDestroy()
    {
        if (Instance == this) Instance = null;
        base.OnDestroy();
    }
}
