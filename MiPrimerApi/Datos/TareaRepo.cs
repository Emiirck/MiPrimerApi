using MiPrimerAPI.Entidades;
using MiPrimerAPI.Modelos.Request;

namespace MiPrimerAPI.Datos
{
    public class TareaRepo 
    {
        private List<Tarea> _Tareas = [
        new Tarea()
        {
            Id = 1,
            Nombre = "Tarea 1",
            Estacompleta = true,
            Fecha = new DateTime(2025, 7, 16)
        },
        new Tarea()
        {
            Id = 2,
            Nombre = "Tarea 2",
            Estacompleta = false,
            Fecha = new DateTime(2025, 7, 20)
        }
    ];

        public List<Tarea> ObtenerTodas()
        {
            return _Tareas;
        }

        public Tarea? ConsultarPorId(int id)
        {
            var Tarea = _Tareas.FirstOrDefault(t => t.Id == id);
            return Tarea;
        }
        public List<Tarea> CrearTarea(Tarea tarea)
        {
            tarea.Id = _Tareas.Max(x => x.Id) + 1;
            _Tareas.Add(tarea);
            return _Tareas;
        }

        public List<Tarea> ActualizarTarea(int id, ActualizarTareaRequest request)
        {
            var tareaExistente = _Tareas.Find(x => x.Id == id);
            tareaExistente.Nombre = request.Nombres;
            tareaExistente.Descripcion = request.Descripcion;
            return _Tareas;
        }

        public List<Tarea> EliminarTarea (int id)
        {
            var tareaExistente = _Tareas.Find(x => x.Id == id);
            _Tareas.Remove(tareaExistente);
            return _Tareas;
        }
    }
}
