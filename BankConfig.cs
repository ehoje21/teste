using System;

namespace StrixBotAI.Models
{
    public enum BankMode
    {
        Unified,
        Separated,
        Intelligent
    }

    public class BankConfig
    {
        public decimal InitialBank { get; set; } = 100.0m;
        public decimal CurrentBank { get; set; } = 100.0m;
        public decimal StopWin { get; set; } = 150.0m;
        public decimal StopLoss { get; set; } = 80.0m;
        public decimal MaxBetPercentage { get; set; } = 5.0m;
        public decimal MinBetAmount { get; set; } = 1.0m;
        public decimal MaxBetAmount { get; set; } = 50.0m;
        public bool AllowCrash { get; set; } = true;
        public bool AllowDouble { get; set; } = true;
        public BankMode Mode { get; set; } = BankMode.Intelligent;
    }

    /// <summary>
    /// ?? Resultado de uma operação no jogo
    /// </summary>
    public class GameOperation
    {
        public string Game { get; set; } = string.Empty; // "crash" ou "double"
        public string Action { get; set; } = string.Empty; // "BET", "CASHOUT", "WAIT"
        public decimal BetAmount { get; set; }
        public decimal ResultMultiplier { get; set; }
        public string ResultColor { get; set; } = string.Empty;
        public bool Won { get; set; }
        public decimal Profit { get; set; } // Pode ser negativo (loss)
        public DateTime Timestamp { get; set; }
        public string Strategy { get; set; } = string.Empty;
        public decimal Confidence { get; set; }

        public string ResultEmoji => Won ? "?" : "?";
        public string GameEmoji => Game?.ToLower() switch
        {
            "crash" => "??",
            "double" => "??",
            _ => "??"
        };

        public string DisplayText => $"{ResultEmoji} {GameEmoji} {Game.ToUpper()}: R$ {BetAmount:F2} ? {(Won ? "+" : "")}{Profit:F2} | {Strategy}";

        public override string ToString() => DisplayText;
    }
}
