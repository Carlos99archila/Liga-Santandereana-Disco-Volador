using Microsoft.AspNetCore.Components;
using BlazorLiga.Models;

namespace BlazorLiga.Pages.Resultados;

public partial class Resultados : ComponentBase
{
    private string modalidadSeleccionada = "Cesped";

    private string ramaSeleccionada = "Mixto";

    private void SeleccionarModalidad(string opcion)
    {
        modalidadSeleccionada = opcion;
        if (opcion == "Cesped") ramaSeleccionada = "Mixto";
    }

    private void SeleccionarRama(string opcion)
    {
        ramaSeleccionada = opcion;
    }

    private readonly Dictionary<string, InfoTorneo> mix = new()
    {
        ["2025"] = new InfoTorneo
        {
            Nombre = "VI Torneo Nacional Interligas FECODV",
            Lugar = "Disputado en Bogotá",
            Puesto = "4.º Puesto",
            Etiqueta = "2025"
        },

        ["2024"] = new InfoTorneo
        {
            Nombre = "V Torneo Nacional Interligas FECODV",
            Lugar = "Disputado en Bogotá",
            Puesto = "5.º Puesto",
            Etiqueta = "2024"
        },

        ["2023"] = new InfoTorneo
        {
            Nombre = "IV Torneo Nacional Interligas FECODV",
            Lugar = "Disputado en Bogotá",
            Puesto = "2.º Puesto",
            Etiqueta = "2023 🥈"
        },

        ["2022"] = new InfoTorneo
        {
            Nombre = "III Torneo Nacional Interligas FECODV",
            Lugar = "Disputado en Ibagué",
            Puesto = "4.º Puesto",
            Etiqueta = "2022"
        },

        ["2021"] = new InfoTorneo
        {
            Nombre = "II Torneo Nacional Interligas FECODV",
            Lugar = "Disputado en Medellín",
            Puesto = "F.º Puesto",
            Etiqueta = "2021"
        },

        ["2019"] = new InfoTorneo
        {
            Nombre = "I Torneo Nacional Interligas FECODV",
            Lugar = "Disputado en Cali",
            Puesto = "5.º Puesto",
            Etiqueta = "2019"
        }
    };

    private readonly Dictionary<string, InfoTorneo> masc = new()
    {
        ["2025"] = new InfoTorneo
        {
            Nombre = "VI Torneo Nacional Interligas FECODV",
            Lugar = "Disputado en Bogotá",
            Puesto = "#.º Puesto",
            Etiqueta = "2025"
        },

        ["2024"] = new InfoTorneo
        {
            Nombre = "V Torneo Nacional Interligas FECODV",
            Lugar = "Disputado en Bogotá",
            Puesto = "#.º Puesto",
            Etiqueta = "2024"
        },

        ["2023"] = new InfoTorneo
        {
            Nombre = "IV Torneo Nacional Interligas FECODV",
            Lugar = "Disputado en Bogotá",
            Puesto = "#.º Puesto",
            Etiqueta = "2023"
        },

        ["2022"] = new InfoTorneo
        {
            Nombre = "III Torneo Nacional Interligas FECODV",
            Lugar = "Disputado en Ibagué",
            Puesto = "#.º Puesto",
            Etiqueta = "2022"
        }
    };

    private readonly Dictionary<string, InfoTorneo> fem = new()
    {
        ["2025"] = new InfoTorneo
        {
            Nombre = "VI Torneo Nacional Interligas FECODV",
            Lugar = "Disputado en Bogotá",
            Puesto = "3.º Puesto",
            Etiqueta = "2025 🥉"
        },

        ["2024"] = new InfoTorneo
        {
            Nombre = "V Torneo Nacional Interligas FECODV",
            Lugar = "Disputado en Bogotá",
            Puesto = "4.º Puesto y Campeonas de Espíritu de juego",
            Etiqueta = "2024 🏅"
        },

        ["2023"] = new InfoTorneo
        {
            Nombre = "IV Torneo Nacional Interligas FECODV",
            Lugar = "Disputado en Bogotá",
            Puesto = "4.º Puesto",
            Etiqueta = "2023"
        },

        ["2022"] = new InfoTorneo
        {
            Nombre = "III Torneo Nacional Interligas FECODV",
            Lugar = "Disputado en Ibagué",
            Puesto = "5.º Puesto",
            Etiqueta = "2022"
        }
    };

    private readonly Dictionary<string, InfoTorneo> Junior = new()
    {
        ["2026"] = new InfoTorneo
        {
            Nombre = "VI Torneo Nacional Interligas FECODV",
            Lugar = "Disputado en",
            Puesto = "3.º Puesto",
            Etiqueta = "2026 🥉"
        },

        ["2025"] = new InfoTorneo
        {
            Nombre = "VI Torneo Nacional Interligas Junior FECODV",
            Lugar = "Disputado en ",
            Puesto = "2.º Puesto",
            Etiqueta = "2025 🥈"
        },

        ["2024"] = new InfoTorneo
        {
            Nombre = "V Torneo Nacional Interligas Junior FECODV",
            Lugar = "Disputado en Ibagué",
            Puesto = ".º Puesto",
            Etiqueta = "2024"
        },

        ["2023"] = new InfoTorneo
        {
            Nombre = "IV Torneo Nacional Interligas Junior FECODV",
            Lugar = "Disputado en ",
            Puesto = ".º Puesto",
            Etiqueta = "2023"
        },

        ["2022"] = new InfoTorneo
        {
            Nombre = "III Torneo Nacional Interligas Junior FECODV",
            Lugar = "Disputado en ",
            Puesto = ".º Puesto",
            Etiqueta = "2022"
        },

        ["2021"] = new InfoTorneo
        {
            Nombre = "I Torneo Nacional Interligas Junior FECODV",
            Lugar = "Disputado en Cali",
            Puesto = ".º Puesto",
            Etiqueta = "2021"
        }
    };

    private readonly Dictionary<string, InfoTorneo> playa = new()
    {
        ["2024"] = new InfoTorneo
        {
            Nombre = "II Torneo Nacional Interligas Playa FECODV",
            Lugar = "Disputado en Santa Marta",
            Puesto = "5.º Puesto",
            Etiqueta = "2024"
        },

        ["2023"] = new InfoTorneo
        {
            Nombre = "I Torneo Nacional Interligas Playa FECODV",
            Lugar = "Disputado en Santa Marta",
            Puesto = "3.º Puesto y Campeones de Espíritu de juego",
            Etiqueta = "2023 🥉🏅"
        },
    };

    private readonly Dictionary<string, InfoTorneo> juegosNacionales = new()
    {
        ["2021"] = new InfoTorneo
        {
            Nombre = "IV Juegos Deportivos Nacionales de Mar y Playa",
            Lugar = "Disputado en el Golfo de Morrosquillo, Tolú y Coveñas",
            Puesto = "4.º Puesto",
            Etiqueta = "2021"
        }
    };
}