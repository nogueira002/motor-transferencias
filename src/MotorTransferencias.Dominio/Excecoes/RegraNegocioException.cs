using System;

namespace MotorTransferencias.Dominio.Excecoes;

public class RegraNegocioException(string mensagem) : Exception(mensagem);
