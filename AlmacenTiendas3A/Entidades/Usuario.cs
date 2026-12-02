namespace AlmacenTiendas3A.Entidades
{
    /// <summary>
    /// Usuario que accede al sistema. Corresponde a la tabla Usuario de BD_Tiendas3A.
    /// No incluye la contraseña: solo se usa para validar el acceso en la base de datos.
    /// </summary>
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string NomUsuario { get; set; }
        public string Rol { get; set; }
    }
}
