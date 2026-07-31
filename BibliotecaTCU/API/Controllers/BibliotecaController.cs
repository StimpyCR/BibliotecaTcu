using System.Security.Claims;
using AB;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
public class BibliotecaController(IAuthService auth, IBibliotecaService service) : ControllerBase
{
    private ActionResult OkApi<T>(T data, string message="Operación realizada correctamente.") => Ok(new ApiResponse<T>(true,message,data));
    [AllowAnonymous, HttpPost("api/auth/login")] public ActionResult Login(LoginRequest request) => OkApi(auth.Login(request),"Inicio de sesión correcto.");
    [Authorize, HttpPost("api/auth/logout")] public ActionResult Logout() => OkApi<object?>(null,"Sesión cerrada. El cliente debe descartar el token.");
    [Authorize(Roles="Administrador"),HttpPost("api/usuarios")] public ActionResult Usuarios(CrearUsuarioRequest r)=>OkApi(service.CrearUsuario(r),"Usuario creado.");
    [Authorize(Roles="Administrador"),HttpGet("api/usuarios")] public ActionResult Usuarios()=>OkApi(service.ListarUsuarios());
    [Authorize(Roles="Administrador"),HttpGet("api/usuarios/{id:int}")] public ActionResult Usuario(int id)=>OkApi(service.ObtenerUsuario(id));
    [Authorize(Roles="Administrador"),HttpPut("api/usuarios/{id:int}")] public ActionResult Usuario(int id,ActualizarUsuarioRequest r)=>OkApi(service.ActualizarUsuario(id,r),"Usuario actualizado.");
    [Authorize(Roles="Administrador"),HttpDelete("api/usuarios/{id:int}")] public ActionResult Desactivar(int id){service.DesactivarUsuario(id);return OkApi<object?>(null,"Usuario desactivado.");}
    [Authorize,HttpPost("api/recursos")] public ActionResult Recursos(CrearRecursoRequest r)=>OkApi(service.CrearRecurso(r),"Recurso creado.");
    [Authorize,HttpGet("api/recursos")] public ActionResult Recursos(string? q,int pagina=1,int tamano=20)=>OkApi(service.ListarRecursos(q,pagina,tamano));
    [Authorize,HttpGet("api/recursos/{id:int}")] public ActionResult Recurso(int id)=>OkApi(service.ObtenerRecurso(id));
    [Authorize,HttpPut("api/recursos/{id:int}")] public ActionResult ActualizarRecurso(int id,ActualizarRecursoRequest r)=>OkApi(service.ActualizarRecurso(id,r),"Recurso actualizado.");
    [Authorize,HttpDelete("api/recursos/{id:int}")] public ActionResult DesactivarRecurso(int id){service.DesactivarRecurso(id);return OkApi<object?>(null,"Recurso desactivado.");}
    [Authorize,HttpGet("api/recursos/buscar/titulo")] public ActionResult BuscarTitulo(string q)=>OkApi(service.BuscarRecursos(q,false));
    [Authorize,HttpGet("api/recursos/buscar/autor")] public ActionResult BuscarAutor(string q)=>OkApi(service.BuscarRecursos(q,true));
    [Authorize,HttpGet("api/recursos/categoria/{id:int}")] public ActionResult PorCategoria(int id)=>OkApi(service.RecursosPorCategoria(id));
    [Authorize,HttpGet("api/ejemplares/recurso/{id:int}")] public ActionResult Ejemplares(int id)=>OkApi(service.EjemplaresPorRecurso(id));
    [Authorize,HttpPost("api/ejemplares/recurso/{idRecurso:int}")] public ActionResult CrearEjemplar(int idRecurso,CrearEjemplarRequest r)=>OkApi(service.CrearEjemplar(idRecurso,r),"Ejemplar creado.");
    [Authorize,HttpPatch("api/ejemplares/{id:int}/estado")] public ActionResult EstadoEjemplar(int id,ActualizarEjemplarEstadoRequest r)=>OkApi(service.ActualizarEstadoEjemplar(id,r),"Estado actualizado.");
    [Authorize,HttpPost("api/estudiantes")] public ActionResult Estudiantes(CrearEstudianteRequest r)=>OkApi(service.CrearEstudiante(r),"Estudiante creado.");
    [Authorize,HttpGet("api/estudiantes")] public ActionResult Estudiantes(string? q,string? grado)=>OkApi(service.ListarEstudiantes(q,grado));
    [Authorize,HttpGet("api/estudiantes/{id:int}")] public ActionResult Estudiante(int id)=>OkApi(service.ObtenerEstudiante(id));
    [Authorize,HttpPut("api/estudiantes/{id:int}")] public ActionResult ActualizarEstudiante(int id,ActualizarEstudianteRequest r)=>OkApi(service.ActualizarEstudiante(id,r),"Estudiante actualizado.");
    [Authorize,HttpDelete("api/estudiantes/{id:int}")] public ActionResult DesactivarEstudiante(int id){service.DesactivarEstudiante(id);return OkApi<object?>(null,"Estudiante desactivado.");}
    [Authorize,HttpGet("api/estudiantes/buscar")] public ActionResult BuscarEstudiante(string q)=>OkApi(service.ListarEstudiantes(q,null));
    [Authorize,HttpGet("api/estudiantes/grado/{grado}")] public ActionResult EstudiantesGrado(string grado)=>OkApi(service.ListarEstudiantes(null,grado));
    [Authorize,HttpPost("api/prestamos")] public ActionResult Prestamos(CrearPrestamoRequest r)=>OkApi(service.CrearPrestamo(r,int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!)),"Préstamo registrado.");
    [Authorize,HttpGet("api/prestamos/{id:int}")] public ActionResult Prestamo(int id)=>OkApi(service.ObtenerPrestamo(id));
    [Authorize,HttpGet("api/prestamos/estudiante/{id:int}")] public ActionResult PrestamosEstudiante(int id)=>OkApi(service.PrestamosPorEstudiante(id));
    [Authorize,HttpGet("api/prestamos/pendientes")] public ActionResult Pendientes(string filtro="TODOS")=>OkApi(service.PrestamosPendientes(filtro));
    [Authorize,HttpPatch("api/prestamos/{id:int}/devolver")] public ActionResult Devolver(int id,DevolverPrestamoRequest r)=>OkApi(service.DevolverPrestamo(id,r),"Devolución registrada.");
}
