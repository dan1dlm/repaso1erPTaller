
using System.Text.Json.Serialization;
using Microsoft.Net.Http.Headers;

public class Tarea
{
    private int Id;
    private string Titulo;
    private string Descripcion;
    private bool Estado;

    // Constructor vacío para deserialización
    public Tarea() { }

    // Constructor con parámetros para uso interno
    public Tarea(string titulo, string descripcion)
    {
        Titulo = titulo;
        Descripcion = descripcion;
        Estado = false;
    }
    

    public int idTarea
    {
        get => Id;
        set => Id = value;
    }

    public string tituloTarea
    {
        get => Titulo;
        set => Titulo = value;
    }

    public string descripcionTarea
    {
        get => Descripcion;
        set => Descripcion = value;
    }

    public bool estadoTarea
    {
        get => Estado;
        set => Estado = value;
    }
}