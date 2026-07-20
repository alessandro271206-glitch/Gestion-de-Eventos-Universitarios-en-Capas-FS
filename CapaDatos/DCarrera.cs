using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class DCarrera
    {
        public List<Carrera> ListarTodo()
        {
            List<Carrera> carreras = new List<Carrera>();
            try
            {
                using (var context = new GestionEventosAcademicosEntities1())
                {
                    carreras = context.Carrera
                        .Where(c => c.Eliminado == false).Where(c=>c.carreraID<7)
                        .ToList();
                }
                return carreras;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return carreras;

            }
        }


    }
}
