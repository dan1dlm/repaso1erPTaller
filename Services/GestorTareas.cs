using System.Security;

public class GestorTareas //logica del sistema
{
    private List<Tarea> ListadoTareas;

    private AccesoADatos ADatos;

    public GestorTareas(List<Tarea> listadoTareas)
    {
        ADatos = new AccesoADatos();
        this.ListadoTareas = listadoTareas;
    }
    public bool crearTarea(Tarea tareaNueva)
    {
        if (string.IsNullOrWhiteSpace(tareaNueva.tituloTarea) || string.IsNullOrWhiteSpace(tareaNueva.descripcionTarea))  //verifica si el titulo o la descripcion esta vacio
            return false;
            
        if (!ListadoTareas.Any(t => t.tituloTarea == tareaNueva.tituloTarea && t.descripcionTarea == tareaNueva.descripcionTarea))
        {
            int idNuevo = (ListadoTareas.Count > 0) ? ListadoTareas.Max(t => t.idTarea) + 1: 1;
            tareaNueva.idTarea = idNuevo;
            ListadoTareas.Add(tareaNueva);
            ADatos.Guardar(ListadoTareas, "nombreArchivo.json");

            return true;
        }

        return false;
    }

    public Tarea obtenerTarea(int id)
    {
        return ListadoTareas.FirstOrDefault(t => t.idTarea == id); //devuelve null si no se encuentra ninguna tarea con el id
    }

    public bool actualizarTarea(int id)
    {
        Tarea tareaActualizar = ListadoTareas.FirstOrDefault(t => t.idTarea == id);
        if (tareaActualizar != null)
        {
            tareaActualizar.estadoTarea = !tareaActualizar.estadoTarea;
            ADatos.Guardar(ListadoTareas, "nombreArchivo.json");
            return true;
        }

        return false;
    }

    public bool eliminarTarea(int id)
    {
        Tarea tareaEliminar = ListadoTareas.FirstOrDefault(t => t.idTarea == id);
        if (tareaEliminar != null)
        {
            ListadoTareas.Remove(tareaEliminar);
            ADatos.Guardar(ListadoTareas, "nombreArchivo.json");
            return true;
        }

        return false;
    }

    public List<Tarea> listarTodasLasTareas()
    {
        return new List<Tarea>(ListadoTareas);
    }
    public List<Tarea> listarTareasCompletadas()
    {
        return ListadoTareas.Where(t => t.estadoTarea == true).ToList(); //el metodo ToList ya devuelve una copia, por lo que no es necesario realizar un new
    }


}

// Implemente las siguientes Endpoints:
// ● Crear una nueva tarea.
// ● Obtener una tarea por id.
// ● Actualizar una tarea.
// ● Eliminar una tarea.
// ● Listar todas las tareas.
// ● Listar todas las tareas completadas.