namespace FrutyPack;

public sealed record User {
    public int Id_Usuario { get; set; }
    public string Correo { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Usuario { get; set; } = string.Empty;
    public byte Administrador { get; set; }
}