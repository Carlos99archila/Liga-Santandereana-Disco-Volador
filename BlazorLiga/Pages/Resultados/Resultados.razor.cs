using Microsoft.AspNetCore.Components;
using BlazorLiga.Models;

namespace BlazorLiga.Pages.Resultados;

public partial class Resultados : ComponentBase
{
    private string opcionSeleccionada = "Mixto";

    private void Seleccionar(string opcion)
    {
        opcionSeleccionada = opcion;
    }

    private string GetButtonClass(string opcion)
    {
        return opcionSeleccionada == opcion
            ? "btn btn-sm btn-dark m-1"
            : "btn btn-sm btn-outline-dark m-1";
    }

    private readonly Dictionary<string, InfoTorneo> mix = new()
    {
        ["2025"] = new InfoTorneo
        {
            Nombre = "VI Torneo Nacional Interligas FECODV",
            Lugar = "Disputado en Bogotá",
            Puesto = "4.º puesto"
        },

        ["2024"] = new InfoTorneo
        {
            Nombre = "V Torneo Nacional Interligas FECODV",
            Lugar = "Disputado en Bogotá",
            Puesto = "5.º puesto"
        },

        ["2023"] = new InfoTorneo
        {
            Nombre = "IV Torneo Nacional Interligas FECODV",
            Lugar = "Disputado en Bogotá",
            Puesto = "2.º 🥈 puesto"
        },

        ["2022"] = new InfoTorneo
        {
            Nombre = "III Torneo Nacional Interligas FECODV",
            Lugar = "Disputado en Ibagué",
            Puesto = "4.º puesto"
        },

        ["2021"] = new InfoTorneo
        {
            Nombre = "II Torneo Nacional Interligas FECODV",
            Lugar = "Disputado en Medellín",
            Puesto = "F.º puesto"
        },

        ["2019"] = new InfoTorneo
        {
            Nombre = "I Torneo Nacional Interligas FECODV",
            Lugar = "Disputado en Cali",
            Puesto = "5.º puesto"
        }
    };

    private readonly Dictionary<string, InfoTorneo> masc = new()
    {
        ["2025"] = new InfoTorneo
        {
            Nombre = "VI Torneo Nacional Interligas FECODV",
            Lugar = "Disputado en Bogotá",
            Puesto = "#.º puesto"
        },

        ["2024"] = new InfoTorneo
        {
            Nombre = "V Torneo Nacional Interligas FECODV",
            Lugar = "Disputado en Bogotá",
            Puesto = "#.º puesto"
        },

        ["2023"] = new InfoTorneo
        {
            Nombre = "IV Torneo Nacional Interligas FECODV",
            Lugar = "Disputado en Bogotá",
            Puesto = "#.º 🥈 puesto"
        },

        ["2022"] = new InfoTorneo
        {
            Nombre = "III Torneo Nacional Interligas FECODV",
            Lugar = "Disputado en Ibagué",
            Puesto = "#.º puesto"
        },

        ["2021"] = new InfoTorneo
        {
            Nombre = "II Torneo Nacional Interligas FECODV",
            Lugar = "Disputado en Medellín",
            Puesto = "#.º puesto"
        },

        ["2019"] = new InfoTorneo
        {
            Nombre = "I Torneo Nacional Interligas FECODV",
            Lugar = "Disputado en Cali",
            Puesto = "#.º puesto"
        }
    };
}