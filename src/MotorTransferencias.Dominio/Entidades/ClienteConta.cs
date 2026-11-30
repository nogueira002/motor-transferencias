using System;
using MotorTransferencias.Dominio.Enums;

namespace MotorTransferencias.Dominio.Entidades;

public class ClienteConta
{
    public Cliente Cliente { get; private set; }
    public ClientePapel Papel { get; private set; }

    public ClienteConta(Cliente cliente, ClientePapel papel)
    {
        Cliente = cliente;
        Papel = papel;
    }
}

