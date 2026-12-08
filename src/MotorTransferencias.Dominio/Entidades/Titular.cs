using MotorTransferencias.Dominio.Enums;

namespace MotorTransferencias.Dominio.Entidades;

// Liga uma pessoa (Cliente) a uma conta: "este cliente é titular desta conta, como Principal ou Secundário".
public class Titular
{
    public Cliente Cliente { get; private set; }
    public TipoTitular Tipo { get; private set; }

    public Titular(Cliente cliente, TipoTitular tipo)
    {
        Cliente = cliente;
        Tipo = tipo;
    }
}
