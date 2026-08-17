using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class StatisticsMenu : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI totalKillsText;
    [SerializeField] TextMeshProUGUI mostKillsText;
    [SerializeField] TextMeshProUGUI totalWavesText;
    [SerializeField] TextMeshProUGUI highestWavesText;
    [SerializeField] TextMeshProUGUI totalGamesText;
    [SerializeField] TextMeshProUGUI timeEscapedText;

    private void Update()
    {
        totalKillsText.text = "Tổng số kill: " + GameManager.instance.gameData.totalKills;
        mostKillsText.text = "Số kill cao nhất: " + GameManager.instance.gameData.highestKillAmount;
        totalWavesText.text = "Tổng số wave: " + GameManager.instance.gameData.totalWaves;
        highestWavesText.text = "Wave cao nhất: " + GameManager.instance.gameData.highestWave;
        totalGamesText.text = "Tổng số ván: " + GameManager.instance.gameData.gamesPlayed;
        timeEscapedText.text = "Số lần thoát: " + GameManager.instance.gameData.totalWins;
    }
}
