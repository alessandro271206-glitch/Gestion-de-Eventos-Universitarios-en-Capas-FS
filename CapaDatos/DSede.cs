using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class DSede
    {
        public List<Sede> ListarTodo()
        {
            List<Sede> sedes = new List<Sede>();
            try
            {
                using (var context = new GestionEventosAcademicosEntities1())
                {
                    sedes = context.Sede
                        .Where(s => s.Eliminado == false).Where(s => s.sedeID < 5)
                        .ToList();
                }
                return sedes;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return sedes;

            }
        }
    }
}
