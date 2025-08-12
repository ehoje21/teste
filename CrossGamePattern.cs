using System;

namespace StrixBotAI.Models
{
    /// <summary>
    /// ?? Resultado de uma operação no jogo
    /// </summary>
    public class CrossGamePattern
    {
        public string PatternName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Confidence { get; set; }
        public bool IsActive { get; set; }
        public DateTime DetectedAt { get; set; } = DateTime.Now;
        public DateTime LastSeen { get; set; } = DateTime.Now;
        public int TimesDetected { get; set; }
        public decimal SuccessRate { get; set; }
        public string DisplayText => $"?? {PatternName}: {Confidence:F1}% | {SuccessRate:F1}% sucesso | {TimesDetected}x detectado";
    }
}
