using Avalonia.Controls;

namespace FormularioInscripcion;

public partial class ControlCampo : UserControl
{
    public ControlCampo()
    {
        InitializeComponent();
    }

    public string? Etiqueta
    {
        get => TituloTextBlock.Text;
        set => TituloTextBlock.Text = value;
    }

    public string? Placeholder
    {
        get => CampoTextBox.PlaceholderText;
        set => CampoTextBox.PlaceholderText = value;
    }

    public string? Texto
    {
        get => CampoTextBox.Text;
        set => CampoTextBox.Text = value;
    }
}