using System.Data;
using AB;
using Microsoft.Data.SqlClient;

namespace AD;

/// <summary>Acceso parametrizado a la base de datos BibliotecaEducativa en SQL Server.</summary>
public sealed class SqlServerBibliotecaRepository(string connectionString) : IBibliotecaRepository
{
    private SqlConnection Connection() => new(connectionString);
    private static void Add(SqlCommand c, string name, object? value) => c.Parameters.AddWithValue(name, value ?? DBNull.Value);
    private T? One<T>(string sql, Action<SqlCommand>? parameters, Func<SqlDataReader, T> map) where T : class
    { using var c=Connection();using var cmd=new SqlCommand(sql,c);parameters?.Invoke(cmd);c.Open();using var r=cmd.ExecuteReader();return r.Read()?map(r):null; }
    private IEnumerable<T> Many<T>(string sql, Action<SqlCommand>? parameters, Func<SqlDataReader,T> map)
    { var items=new List<T>();using var c=Connection();using var cmd=new SqlCommand(sql,c);parameters?.Invoke(cmd);c.Open();using var r=cmd.ExecuteReader();while(r.Read())items.Add(map(r));return items; }
    private void Execute(string sql, Action<SqlCommand> parameters) { using var c=Connection();using var cmd=new SqlCommand(sql,c);parameters(cmd);c.Open();cmd.ExecuteNonQuery(); }
    private static Usuario User(SqlDataReader r) => new(){Id=r.GetInt32(0),Nombre=r.GetString(1),Apellidos=r.GetString(2),Correo=r.GetString(3),PasswordHash=r.GetString(4),IdRol=r.GetInt32(5),Activo=r.GetString(6)=="Activo"};
    private static Recurso Resource(SqlDataReader r) => new(){Id=r.GetInt32(0),Datos=new(r.GetString(1),r.GetString(2),r.GetString(3),r.IsDBNull(4)?null:r.GetString(4),r.GetInt32(5),r.GetInt32(6),r.IsDBNull(7)?null:r.GetString(7),r.IsDBNull(8)?null:r.GetString(8)),Activo=r.GetString(9)=="Activo"};
    private static Ejemplar Copy(SqlDataReader r) => new(){Id=r.GetInt32(0),IdRecurso=r.GetInt32(1),Codigo=r.GetString(2),Estado=r.GetString(3)};
    private static Estudiante Student(SqlDataReader r) => new(){Id=r.GetInt32(0),Datos=new(r.GetString(1),r.GetString(2),r.GetString(3),r.GetString(4),r.IsDBNull(5)?null:r.GetString(5)),Activo=r.GetString(6)=="Activo"};
    private static Prestamo Loan(SqlDataReader r) => new(){Id=r.GetInt32(0),IdEjemplar=r.GetInt32(1),IdEstudiante=r.GetInt32(2),IdUsuario=r.GetInt32(3),FechaPrestamo=r.GetDateTime(4),FechaEsperada=r.GetDateTime(5),FechaReal=r.IsDBNull(6)?null:r.GetDateTime(6),Estado=r.GetString(7)};
    public Usuario? UsuarioPorCorreo(string correo) => One("SELECT IdUsuario,Nombre,Apellidos,Correo,PasswordHash,IdRol,Estado FROM dbo.Usuario WHERE Correo=@correo",c=>Add(c,"@correo",correo),User);
    public Usuario? UsuarioPorId(int id) => One("SELECT IdUsuario,Nombre,Apellidos,Correo,PasswordHash,IdRol,Estado FROM dbo.Usuario WHERE IdUsuario=@id",c=>Add(c,"@id",id),User);
    public IEnumerable<Usuario> Usuarios() => Many("SELECT IdUsuario,Nombre,Apellidos,Correo,PasswordHash,IdRol,Estado FROM dbo.Usuario",null,User);
    public Usuario AgregarUsuario(Usuario x) { var id=Insert("INSERT dbo.Usuario(Nombre,Apellidos,Correo,PasswordHash,IdRol,Estado) OUTPUT INSERTED.IdUsuario VALUES(@n,@a,@c,@p,@r,@e)",c=>{Add(c,"@n",x.Nombre);Add(c,"@a",x.Apellidos);Add(c,"@c",x.Correo);Add(c,"@p",x.PasswordHash);Add(c,"@r",x.IdRol);Add(c,"@e",x.Activo?"Activo":"Inactivo");}); return UsuarioPorId(id)!; }
    public void GuardarUsuario(Usuario x)=>Execute("UPDATE dbo.Usuario SET Nombre=@n,Apellidos=@a,PasswordHash=@p,IdRol=@r,Estado=@e,FechaActualizacion=GETDATE() WHERE IdUsuario=@id",c=>{Add(c,"@n",x.Nombre);Add(c,"@a",x.Apellidos);Add(c,"@p",x.PasswordHash);Add(c,"@r",x.IdRol);Add(c,"@e",x.Activo?"Activo":"Inactivo");Add(c,"@id",x.Id);});
    public IEnumerable<Recurso> Recursos()=>Many("SELECT IdRecurso,CodigoInterno,Titulo,Autor,Editorial,AnoPublicacion,IdCategoria,Ubicacion,Descripcion,Estado FROM dbo.RecursoBibliografico",null,Resource);
    public Recurso? RecursoPorId(int id)=>One("SELECT IdRecurso,CodigoInterno,Titulo,Autor,Editorial,AnoPublicacion,IdCategoria,Ubicacion,Descripcion,Estado FROM dbo.RecursoBibliografico WHERE IdRecurso=@id",c=>Add(c,"@id",id),Resource);
    public Recurso AgregarRecurso(Recurso x) { var d=x.Datos;var id=Insert("INSERT dbo.RecursoBibliografico(CodigoInterno,Titulo,Autor,Editorial,AnoPublicacion,IdCategoria,Ubicacion,Descripcion,Estado) OUTPUT INSERTED.IdRecurso VALUES(@c,@t,@a,@e,@y,@cat,@u,@d,@s)",c=>{Add(c,"@c",d.CodigoInterno);Add(c,"@t",d.Titulo);Add(c,"@a",d.Autor);Add(c,"@e",d.Editorial);Add(c,"@y",d.AnoPublicacion);Add(c,"@cat",d.IdCategoria);Add(c,"@u",d.Ubicacion);Add(c,"@d",d.Descripcion);Add(c,"@s",x.Activo?"Activo":"Inactivo");});return RecursoPorId(id)!; }
    public void GuardarRecurso(Recurso x) { var d=x.Datos; Execute("UPDATE dbo.RecursoBibliografico SET Titulo=@t,Autor=@a,Editorial=@e,AnoPublicacion=@y,IdCategoria=@cat,Ubicacion=@u,Descripcion=@d,Estado=@s,FechaActualizacion=GETDATE() WHERE IdRecurso=@id",c=>{Add(c,"@t",d.Titulo);Add(c,"@a",d.Autor);Add(c,"@e",d.Editorial);Add(c,"@y",d.AnoPublicacion);Add(c,"@cat",d.IdCategoria);Add(c,"@u",d.Ubicacion);Add(c,"@d",d.Descripcion);Add(c,"@s",x.Activo?"Activo":"Inactivo");Add(c,"@id",x.Id);}); }
    public IEnumerable<Ejemplar> EjemplaresPorRecurso(int id)=>Many("SELECT IdEjemplar,IdRecurso,CodigoEjemplar,Estado FROM dbo.Ejemplar WHERE IdRecurso=@id",c=>Add(c,"@id",id),Copy);
    public Ejemplar? EjemplarPorId(int id)=>One("SELECT IdEjemplar,IdRecurso,CodigoEjemplar,Estado FROM dbo.Ejemplar WHERE IdEjemplar=@id",c=>Add(c,"@id",id),Copy);
    public Ejemplar? EjemplarPorCodigo(string codigo)=>One("SELECT IdEjemplar,IdRecurso,CodigoEjemplar,Estado FROM dbo.Ejemplar WHERE CodigoEjemplar=@codigo",c=>Add(c,"@codigo",codigo),Copy);
    public Ejemplar AgregarEjemplar(Ejemplar x) { var id=Insert("INSERT dbo.Ejemplar(IdRecurso,CodigoEjemplar,Estado) OUTPUT INSERTED.IdEjemplar VALUES(@recurso,@codigo,@estado)",c=>{Add(c,"@recurso",x.IdRecurso);Add(c,"@codigo",x.Codigo);Add(c,"@estado",x.Estado);});return EjemplarPorId(id)!; }
    public void GuardarEjemplar(Ejemplar x)=>Execute("UPDATE dbo.Ejemplar SET Estado=@e,FechaActualizacion=GETDATE() WHERE IdEjemplar=@id",c=>{Add(c,"@e",x.Estado);Add(c,"@id",x.Id);});
    public Estudiante? EstudiantePorId(int id)=>One("SELECT IdEstudiante,Identificacion,Nombre,Apellidos,Grado,Seccion,Estado FROM dbo.Estudiante WHERE IdEstudiante=@id",c=>Add(c,"@id",id),Student);
    public IEnumerable<Estudiante> Estudiantes()=>Many("SELECT IdEstudiante,Identificacion,Nombre,Apellidos,Grado,Seccion,Estado FROM dbo.Estudiante",null,Student);
    public Estudiante AgregarEstudiante(Estudiante x) {var d=x.Datos;var id=Insert("INSERT dbo.Estudiante(Identificacion,Nombre,Apellidos,Grado,Seccion,Estado) OUTPUT INSERTED.IdEstudiante VALUES(@i,@n,@a,@g,@s,@e)",c=>{Add(c,"@i",d.Identificacion);Add(c,"@n",d.Nombre);Add(c,"@a",d.Apellidos);Add(c,"@g",d.Grado);Add(c,"@s",d.Seccion);Add(c,"@e",x.Activo?"Activo":"Inactivo");});return EstudiantePorId(id)!;}
    public void GuardarEstudiante(Estudiante x) { var d=x.Datos; Execute("UPDATE dbo.Estudiante SET Nombre=@n,Apellidos=@a,Grado=@g,Seccion=@s,Estado=@e,FechaActualizacion=GETDATE() WHERE IdEstudiante=@id",c=>{Add(c,"@n",d.Nombre);Add(c,"@a",d.Apellidos);Add(c,"@g",d.Grado);Add(c,"@s",d.Seccion);Add(c,"@e",x.Activo?"Activo":"Inactivo");Add(c,"@id",x.Id);}); }
    public IEnumerable<Prestamo> Prestamos()=>Many("SELECT IdPrestamo,IdEjemplar,IdEstudiante,IdUsuario,FechaPrestamo,FechaDevolucionEsperada,FechaDevolucionReal,Estado FROM dbo.Prestamo",null,Loan);
    public Prestamo? PrestamoPorId(int id)=>One("SELECT IdPrestamo,IdEjemplar,IdEstudiante,IdUsuario,FechaPrestamo,FechaDevolucionEsperada,FechaDevolucionReal,Estado FROM dbo.Prestamo WHERE IdPrestamo=@id",c=>Add(c,"@id",id),Loan);
    public Prestamo AgregarPrestamo(Prestamo x) {var id=Insert("INSERT dbo.Prestamo(IdEjemplar,IdEstudiante,IdUsuario,FechaPrestamo,FechaDevolucionEsperada,FechaDevolucionReal,Estado) OUTPUT INSERTED.IdPrestamo VALUES(@e,@s,@u,@fp,@fe,@fr,@es)",c=>{Add(c,"@e",x.IdEjemplar);Add(c,"@s",x.IdEstudiante);Add(c,"@u",x.IdUsuario);Add(c,"@fp",x.FechaPrestamo);Add(c,"@fe",x.FechaEsperada);Add(c,"@fr",x.FechaReal);Add(c,"@es",x.Estado);});return PrestamoPorId(id)!;}
    public void GuardarPrestamo(Prestamo x)=>Execute("UPDATE dbo.Prestamo SET FechaDevolucionReal=@f,Estado=@e WHERE IdPrestamo=@id",c=>{Add(c,"@f",x.FechaReal);Add(c,"@e",x.Estado);Add(c,"@id",x.Id);});
    public IEnumerable<Categoria> Categorias()=>Many("SELECT IdCategoria,Nombre FROM dbo.Categoria ORDER BY Nombre",null,r=>new Categoria { Id=r.GetInt32(0),Nombre=r.GetString(1) });
    public IEnumerable<AuditoriaResponse> Auditoria(DateTime? fechaInicio, DateTime? fechaFin, string? tipo) => Many("""
        SELECT a.IdAuditoria,a.FechaHoraUTC,CONCAT(u.Nombre,' ',u.Apellidos),a.TipoTransaccion,a.TablaAfectada,a.IdRegistro,a.ValoresAnteriores,a.ValoresNuevos
        FROM dbo.AuditoriaTransaccion a INNER JOIN dbo.Usuario u ON u.IdUsuario=a.IdUsuario
        WHERE (@inicio IS NULL OR a.FechaHoraUTC>=@inicio) AND (@fin IS NULL OR a.FechaHoraUTC<DATEADD(day,1,@fin)) AND (@tipo IS NULL OR a.TipoTransaccion=@tipo)
        ORDER BY a.FechaHoraUTC DESC
        """,c=>{Add(c,"@inicio",fechaInicio);Add(c,"@fin",fechaFin);Add(c,"@tipo",string.IsNullOrWhiteSpace(tipo)?null:tipo);},r=>new AuditoriaResponse(Convert.ToInt32(r.GetInt64(0)),r.GetDateTime(1),r.GetString(2),r.GetString(3),r.GetString(4),r.GetInt32(5),r.IsDBNull(6)?null:r.GetString(6),r.IsDBNull(7)?null:r.GetString(7)));
    public void RegistrarAuditoria(int idUsuario,string tipo,string tabla,int idRegistro,string? anteriores,string? nuevos)=>Execute("INSERT dbo.AuditoriaTransaccion(IdUsuario,TipoTransaccion,TablaAfectada,IdRegistro,ValoresAnteriores,ValoresNuevos,FechaHoraUTC) VALUES(@usuario,@tipo,@tabla,@registro,@anteriores,@nuevos,GETUTCDATE())",c=>{Add(c,"@usuario",idUsuario);Add(c,"@tipo",tipo);Add(c,"@tabla",tabla);Add(c,"@registro",idRegistro);Add(c,"@anteriores",anteriores);Add(c,"@nuevos",nuevos);});
    private int Insert(string sql,Action<SqlCommand> parameters) {using var c=Connection();using var cmd=new SqlCommand(sql,c);parameters(cmd);c.Open();return Convert.ToInt32(cmd.ExecuteScalar());}
}
