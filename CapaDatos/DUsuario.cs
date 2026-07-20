using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatos
{
    public class DUsuario
    {
        public List<Usuario> ListarTodo()
        {
            List<Usuario> usuarios = new List<Usuario>();
            try
            {
                using (var context = new GestionEventosAcademicosEntities1())
                {
                    usuarios = context.Usuario
                        .Where(u => u.Eliminado == false)
                        .ToList();
                }
                return usuarios;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return usuarios;

            }
        }
        public String Registrar(Usuario usuario)
        {
            try
            {
                using (var context = new GestionEventosAcademicosEntities1())
                {
                    context.Usuario.Add(usuario);
                    context.SaveChanges();
                }
                return "Registro Exitosamente";
            }
            catch (Exception ex)
            {

                return ex.ToString();
            }


        }
        public String EliminarLogico(Usuario usuario)
        {
            try
            {
                using (var context = new GestionEventosAcademicosEntities1())
                {
                    Usuario usuarioTemp = context.Usuario.Find(usuario.usuarioID);
                    usuarioTemp.Eliminado = true;
                    context.SaveChanges();

                }
                return "Eliminado Exitosamente";

            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        public String Modificar(Usuario usuario)
        {
            try
            {
                using (var context = new GestionEventosAcademicosEntities1())
                {
                    Usuario usuarioTemp = context.Usuario.Find(usuario.usuarioID);
                    usuarioTemp.codigoAsignado = usuario.codigoAsignado;
                    usuarioTemp.nombre = usuario.nombre;
                    usuarioTemp.apellido = usuario.apellido;
                    usuarioTemp.correoInstitucional = usuario.correoInstitucional;
                    usuarioTemp.contrasenia = usuario.contrasenia;
                    usuarioTemp.rolAcceso = usuario.rolAcceso;
                    usuarioTemp.carreraID = usuario.carreraID;
                    usuarioTemp.sedeID = usuario.sedeID;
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
