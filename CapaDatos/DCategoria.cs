using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class DCategoria
    {
        public List<Categoria> ListarTodo()
        {
            List<Categoria> categorias = new List<Categoria>();
            try
            {
                using (var context = new GestionEventosAcademicosEntities1())
                {
                    categorias = context.Categoria
                        .Where(c => c.Eliminado == false)
                        .ToList();
                }
                return categorias;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return categorias;

            }
        }
    }
}
