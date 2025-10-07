using System.Text.Json;


public class AccesoADatos : IAccesoADatos
{
    public List<Tarea> Obtener(string archivo)
    {
        if (!File.Exists(archivo))
            return new List<Tarea>();

        string json = File.ReadAllText(archivo);

        if (string.IsNullOrWhiteSpace(json))
        {
            return new List<Tarea>();
        }
        return JsonSerializer.Deserialize<List<Tarea>>(json) ?? new List<Tarea>();
    }

    public void Guardar(List<Tarea> listaTareas, string archivo)
    {
        string json = JsonSerializer.Serialize(listaTareas);
        File.WriteAllText(archivo, json);
    }
}