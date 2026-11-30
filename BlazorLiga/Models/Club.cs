namespace BlazorLiga.Models;

public class Club
{
    public string Nombre { get; set; } = string.Empty;
    public string Imagen { get; set; } = string.Empty;
    public string Enlace { get; set; } = string.Empty;
}

public class InfoTorneo
{
    public string Nombre { get; set; } = string.Empty;
    public string Lugar { get; set; } = string.Empty;
    public string Puesto { get; set; } = string.Empty;
    public string Etiqueta { get; set; } = string.Empty;
}