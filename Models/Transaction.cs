using System;

namespace FrutyPack;

public sealed class Transaction {
    public int Id_Transaccion { get; set; }
    public float Cantidad { get; set; }
    public DateOnly Fecha { get; set; } 
    public TimeOnly Hora { get; set; }

}