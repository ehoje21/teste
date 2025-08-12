using System;

namespace StrixBotAI.Models
{
    public class RiskConfig
    {
        public decimal StopLoss { get; set; } = 80.0m;
        public decimal StopWin { get; set; } = 150.0m;
        public decimal MinBetAmount { get; set; } = 1.0m;
        public decimal MaxBetAmount { get; set; } = 100.0m;
        public decimal MaxBetPercentage { get; set; } = 5.0m;
        public int MaxHistorySize { get; set; } = 1000; // ? Adicionado para compatibilidade

        // Validações básicas
        public bool IsValid()
        {
            return MinBetAmount > 0 && MaxBetAmount >= MinBetAmount && StopLoss > 0 && StopWin > 0 && MaxBetPercentage > 0;
        }

        // Construtor que aceita BankConfig para conversão segura
        public RiskConfig() { }
        public RiskConfig(BankConfig bankConfig)
        {
            StopLoss = bankConfig.StopLoss;
            StopWin = bankConfig.StopWin;
            MinBetAmount = bankConfig.MinBetAmount;
            MaxBetAmount = bankConfig.MaxBetAmount;
            MaxBetPercentage = bankConfig.MaxBetPercentage;
            MaxHistorySize = 1000; // Valor padrão conservador
        }
    }
}
