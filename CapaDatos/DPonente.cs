using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class DPonente
    {
        public List<Ponente> ListarTodo()
        {
            List<Ponente> ponentes = new List<Ponente>();
            try
            {
                using (var context = new GestionEventosAcademicosEntities1())
                {
                    ponentes = context.Ponente
                        .Where(c => c.Eliminado == false)
                        .ToList();
                }
                return ponentes;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return ponentes;

            }
        }
    }
}
