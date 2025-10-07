public interface IAccesoADatos
{
    public abstract List<Tarea> Obtener(string archivo);
    public abstract void Guardar(List<Tarea> listadoTareas, string archivo);  
} 