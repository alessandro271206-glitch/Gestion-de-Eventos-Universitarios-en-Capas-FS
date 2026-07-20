using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class DAmbiente
    {
        public List<Ambiente> ListarTodo()
        {
            List<Ambiente> ambientes = new List<Ambiente>();
            try
            {
                using (var context = new GestionEventosAcademicosEntities1())
                {
                    ambientes = context.Ambiente
                        .Where(e => e.Eliminado == false)
                        .ToList();
                }
                return ambientes;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return ambientes;

            }
        }
        public String Registrar(Ambiente ambiente)
        {
            try
            {
                using (var context = new GestionEventosAcademicosEntities1())
                {
                    context.Ambiente.Add(ambiente);
                    context.SaveChanges();
                }
                return "Registro Exitosamente";
            }
            catch (Exception ex)
            {

                return ex.ToString();
            }
        }
        public String EliminarLogico(Ambiente ambiente)
        {
            try
            {
                using (var context = new GestionEventosAcademicosEntities1())
                {
                    Ambiente ambienteTemp = context.Ambiente.Find(ambiente.ambienteID);
                    ambienteTemp.Eliminado = true;
                    context.SaveChanges();

                }
                return "Eliminado Exitosamente";

            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        public String Modificar(Ambiente ambiente)
        {
            try
            {
                using (var context = new GestionEventosAcademicosEntities1())
                {
                    Ambiente ambienteTemp = context.Ambiente.Find(ambiente.ambienteID);
                    ambienteTemp.nombreAmbiente=ambiente.nombreAmbiente;
                    ambienteTemp.capacidadMaxima=ambiente.capacidadMaxima;
                    ambienteTemp.sedeID=ambiente.sedeID;

                    context.SaveChanges();

                }
                return "Modificado Exitosamente";

            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
