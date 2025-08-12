using System;
using System.Collections.Generic;
using System.Linq;

namespace StrixBotAI.Trading
{
    using StrixGameOperation = StrixBotAI.Models.GameOperation;
    using StrixRiskConfig = StrixBotAI.Models.RiskConfig;

    public class AdvancedRiskManagement
    {
        private readonly List<StrixGameOperation> _operationHistory = new();
        private readonly Dictionary<string, RiskPattern> _riskPatterns = new();
        public StrixRiskConfig Config { get; set; }
        public RiskStats CurrentStats { get; private set; }

        public AdvancedRiskManagement(StrixRiskConfig config)
        {
            Config = config;
            CurrentStats = new RiskStats();
            InitializeRiskPatterns();
        }

        private void InitializeRiskPatterns()
        {
            // Risk patterns by game
            _riskPatterns["crash"] = new RiskPattern
            {
                Game = "crash",
                DangerousPatterns = new[] { "5+ consecutive losses", "80%+ loss rate" },
                SafePatterns = new[] { "70%+ win rate", "consistent profits" }
            };
            _riskPatterns["double"] = new RiskPattern
            {
                Game = "double",
                DangerousPatterns = new[] { "white sequence losses", "opposite color persistence" },
                SafePatterns = new[] { "color balance", "white timing" }
            };
        }

        private static bool AreOperationsSame(StrixGameOperation op1, StrixGameOperation op2)
        {
            var timestamp1 = op1?.Timestamp ?? default;
            var timestamp2 = op2?.Timestamp ?? default;

            return op1 != null && op2 != null
                && string.Equals(op1.Game, op2.Game)
                && timestamp1.Equals(timestamp2)
                && string.Equals(op1.ResultColor, op2.ResultColor);
        }

        /// <summary>
        /// Adds an operation to history, filtering duplicates by Game, Timestamp and ResultColor.
        /// Returns true if added, false if duplicate.
        /// </summary>
        public bool AddOperationComFiltro(StrixGameOperation operation)
        {
            if (operation == null) return false;

            bool isDuplicate = _operationHistory
                .Any(existingOp => AreOperationsSame(existingOp, operation));

            if (isDuplicate)
                return false;

            _operationHistory.Add(operation);

            // Limit history size
            if (_operationHistory.Count > Config.MaxHistorySize)
                _operationHistory.RemoveAt(0);

            return true;
        }
    }

    public class RiskAnalysis
    {
        // ...existing code...
    }

    public class StopDecision
    {
        // ...existing code...
    }

    public class RiskStats
    {
        // ...existing code...
    }

    public class RiskPattern
    {
        public string Game { get; set; } = "";
        public string[] DangerousPatterns { get; set; } = Array.Empty<string>();
        public string[] SafePatterns { get; set; } = Array.Empty<string>();
    }

    public enum RiskLevel
    {
        VERY_LOW = 1,
        LOW = 2,
        MEDIUM = 3,
        HIGH = 4,
        VERY_HIGH = 5,
        CRITICAL = 6
    }

    public enum StopType
    {
        Continue,
        StopLoss,
        StopWin,
        PercentageLoss,
        PercentageWin
    }
}
