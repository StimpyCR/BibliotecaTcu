using System.Security.Claims;
using AB;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
public class BibliotecaController(IAuthService auth, IBibliotecaService service, IAuditoriaService auditoria) : ControllerBase
{
    private ActionResult OkApi<T>(T data, string message = "Operación realizada correctamente.") => Ok(new ApiResponse<T>(true, message, data));
    private int UsuarioActual => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    [AllowAnonymous, HttpPost("api/auth/login")] public ActionResult Login(LoginRequest request) => OkApi(auth.Login(request), "Inicio de sesión correcto.");
    [Authorize, HttpPost("api/auth/logout")] public ActionResult Logout() => OkApi<object?>(null, "Sesión cerrada.");
    [Authorize(Roles="Administrador"),HttpPost("api/usuarios")] public ActionResult CrearUsuario(CrearUsuarioRequest r){var x=service.CrearUsuario(r);auditoria.Registrar(UsuarioActual,"CrearUsuario","Usuario",x.IdUsuario,null,x);return OkApi(x,"Usuario creado.");}
    [Authorize(Roles="Administrador"),HttpGet("api/usuarios")] public ActionResult Usuarios()=>OkApi(service.ListarUsuarios());
    [Authorize(Roles="Administrador"),HttpGet("api/usuarios/{id:int}")] public ActionResult Usuario(int id)=>OkApi(service.ObtenerUsuario(id));
    [Authorize(Roles="Administrador"),HttpPut("api/usuarios/{id:int}")] public ActionResult Usuario(int id,ActualizarUsuarioRequest r){var a=service.ObtenerUsuario(id);var x=service.ActualizarUsuario(id,r);auditoria.Registrar(UsuarioActual,"ModificarUsuario","Usuario",id,a,x);return OkApi(x,"Usuario actualizado.");}
    [Authorize(Roles="Administrador"),HttpDelete("api/usuarios/{id:int}")] public ActionResult Desactivar(int id){var a=service.ObtenerUsuario(id);service.DesactivarUsuario(id);auditoria.Registrar(UsuarioActual,"DesactivarUsuario","Usuario",id,a,new { estado="Inactivo" });return OkApi<object?>(null,"Usuario desactivado.");}
    [Authorize(Roles="Administrador"),HttpPatch("api/usuarios/{id:int}/activar")] public ActionResult ActivarUsuario(int id){var a=service.ObtenerUsuario(id);service.ActivarUsuario(id);auditoria.Registrar(UsuarioActual,"ModificarUsuario","Usuario",id,a,new { estado="Activo" });return OkApi<object?>(null,"Usuario activado.");}
    [Authorize,HttpPost("api/recursos")] public ActionResult Recursos(CrearRecursoRequest r){var x=service.CrearRecurso(r);auditoria.Registrar(UsuarioActual,"CrearRecurso","RecursoBibliografico",x.IdRecurso,null,x);return OkApi(x,"Recurso creado.");}
    [Authorize,HttpGet("api/recursos")] public ActionResult Recursos(string? q,int pagina=1,int tamano=20)=>OkApi(service.ListarRecursos(q,pagina,tamano));
    [Authorize,HttpGet("api/recursos/{id:int}")] public ActionResult Recurso(int id)=>OkApi(service.ObtenerRecurso(id));
    [Authorize,HttpPut("api/recursos/{id:int}")] public ActionResult ActualizarRecurso(int id,ActualizarRecursoRequest r){var a=service.ObtenerRecurso(id);var x=service.ActualizarRecurso(id,r);auditoria.Registrar(UsuarioActual,"ModificarRecurso","RecursoBibliografico",id,a,x);return OkApi(x,"Recurso actualizado.");}
    [Authorize,HttpDelete("api/recursos/{id:int}")] public ActionResult DesactivarRecurso(int id){var a=service.ObtenerRecurso(id);service.DesactivarRecurso(id);auditoria.Registrar(UsuarioActual,"DesactivarRecurso","RecursoBibliografico",id,a,new { estado="Inactivo" });return OkApi<object?>(null,"Recurso desactivado.");}
    [Authorize,HttpPatch("api/recursos/{id:int}/activar")] public ActionResult ActivarRecurso(int id){var a=service.ObtenerRecurso(id);service.ActivarRecurso(id);auditoria.Registrar(UsuarioActual,"ModificarRecurso","RecursoBibliografico",id,a,new { estado="Activo" });return OkApi<object?>(null,"Recurso activado.");}
    [Authorize,HttpGet("api/recursos/buscar/titulo")] public ActionResult BuscarTitulo(string q)=>OkApi(service.BuscarRecursos(q,false));
    [Authorize,HttpGet("api/recursos/buscar/autor")] public ActionResult BuscarAutor(string q)=>OkApi(service.BuscarRecursos(q,true));
    [Authorize,HttpGet("api/recursos/categoria/{id:int}")] public ActionResult PorCategoria(int id)=>OkApi(service.RecursosPorCategoria(id));
    [Authorize,HttpGet("api/categorias")] public ActionResult Categorias()=>OkApi(service.ListarCategorias());
    [Authorize(Roles="Administrador"),HttpGet("api/auditoria")] public ActionResult Auditoria(DateTime? fechaInicio,DateTime? fechaFin,string? tipo)=>OkApi(service.ObtenerAuditoria(fechaInicio,fechaFin,tipo));
    [Authorize,HttpGet("api/ejemplares/recurso/{id:int}")] public ActionResult Ejemplares(int id)=>OkApi(service.EjemplaresPorRecurso(id));
    [Authorize,HttpPost("api/ejemplares/recurso/{idRecurso:int}")] public ActionResult CrearEjemplar(int idRecurso,CrearEjemplarRequest r){var x=service.CrearEjemplar(idRecurso,r);auditoria.Registrar(UsuarioActual,"CrearEjemplar","Ejemplar",x.IdEjemplar,null,x);return OkApi(x,"Ejemplar creado.");}
    [Authorize,HttpPatch("api/ejemplares/{id:int}/estado")] public ActionResult EstadoEjemplar(int id,ActualizarEjemplarEstadoRequest r){var x=service.ActualizarEstadoEjemplar(id,r);auditoria.Registrar(UsuarioActual,"ModificarEjemplar","Ejemplar",id,null,x);return OkApi(x,"Estado actualizado.");}
    [Authorize,HttpPost("api/estudiantes")] public ActionResult Estudiantes(CrearEstudianteRequest r){var x=service.CrearEstudiante(r);auditoria.Registrar(UsuarioActual,"CrearEstudiante","Estudiante",x.IdEstudiante,null,x);return OkApi(x,"Estudiante creado.");}
    [Authorize,HttpGet("api/estudiantes")] public ActionResult Estudiantes(string? q,string? grado)=>OkApi(service.ListarEstudiantes(q,grado));
    [Authorize,HttpGet("api/estudiantes/{id:int}")] public ActionResult Estudiante(int id)=>OkApi(service.ObtenerEstudiante(id));
    [Authorize,HttpPut("api/estudiantes/{id:int}")] public ActionResult ActualizarEstudiante(int id,ActualizarEstudianteRequest r){var a=service.ObtenerEstudiante(id);var x=service.ActualizarEstudiante(id,r);auditoria.Registrar(UsuarioActual,"ModificarEstudiante","Estudiante",id,a,x);return OkApi(x,"Estudiante actualizado.");}
    [Authorize,HttpDelete("api/estudiantes/{id:int}")] public ActionResult DesactivarEstudiante(int id){var a=service.ObtenerEstudiante(id);service.DesactivarEstudiante(id);auditoria.Registrar(UsuarioActual,"DesactivarEstudiante","Estudiante",id,a,new { estado="Inactivo" });return OkApi<object?>(null,"Estudiante desactivado.");}
    [Authorize,HttpPatch("api/estudiantes/{id:int}/activar")] public ActionResult ActivarEstudiante(int id){var a=service.ObtenerEstudiante(id);service.ActivarEstudiante(id);auditoria.Registrar(UsuarioActual,"ModificarEstudiante","Estudiante",id,a,new { estado="Activo" });return OkApi<object?>(null,"Estudiante activado.");}
    [Authorize,HttpGet("api/estudiantes/buscar")] public ActionResult BuscarEstudiante(string q)=>OkApi(service.ListarEstudiantes(q,null));
    [Authorize,HttpGet("api/estudiantes/grado/{grado}")] public ActionResult EstudiantesGrado(string grado)=>OkApi(service.ListarEstudiantes(null,grado));
    [Authorize,HttpPost("api/prestamos")] public ActionResult Prestamos(CrearPrestamoRequest r){var x=service.CrearPrestamo(r,UsuarioActual);auditoria.Registrar(UsuarioActual,"CrearPrestamo","Prestamo",x.IdPrestamo,null,x);return OkApi(x,"Préstamo registrado.");}
    [Authorize,HttpGet("api/prestamos/{id:int}")] public ActionResult Prestamo(int id)=>OkApi(service.ObtenerPrestamo(id));
    [Authorize,HttpGet("api/prestamos/estudiante/{id:int}")] public ActionResult PrestamosEstudiante(int id)=>OkApi(service.PrestamosPorEstudiante(id));
    [Authorize,HttpGet("api/prestamos/pendientes")] public ActionResult Pendientes(string filtro="TODOS")=>OkApi(service.PrestamosPendientes(filtro));
    [Authorize,HttpPatch("api/prestamos/{id:int}/devolver")] public ActionResult Devolver(int id,DevolverPrestamoRequest r){var a=service.ObtenerPrestamo(id);var x=service.DevolverPrestamo(id,r);auditoria.Registrar(UsuarioActual,"DevolverPrestamo","Prestamo",id,a,x);return OkApi(x,"Devolución registrada.");}
}
