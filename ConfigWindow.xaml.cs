using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using System;

namespace StrixBotAI
{
    public sealed partial class ConfigWindow : Page
    {
        public ConfigWindow()
        {
            // Inicializa componentes XAML
            this.InitializeComponent();
            ConfidenceSlider.ValueChanged += ConfidenceSlider_ValueChanged;
            SaveConfigButton.Click += SaveConfigButton_Click;
            UpdateConfidenceText();
        }

        private void ConfidenceSlider_ValueChanged(object sender, RangeBaseValueChangedEventArgs e)
        {
            UpdateConfidenceText();
        }

        private void UpdateConfidenceText()
        {
            ConfidenceValueText.Text = $"Confiança: {ConfidenceSlider.Value:F0}%";
        }

        private void SaveConfigButton_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Salvar configurações usando model/service
            // Fechar janela: depende de como é exibido
        }

        // Utilitário para abrir a janela de configurações como AppWindow
        public static void ShowAsWindow()
        {
            var window = new Microsoft.UI.Xaml.Window();
            var page = new ConfigWindow();
            window.Content = page;
            window.Activate();
        }
    }
}
