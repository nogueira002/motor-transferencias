using MotorTransferencias.Dominio.Excecoes;

namespace MotorTransferencias.Aplicacao.Excecoes;

// Lançada quando o caso de uso não encontra o que lhe pediram (conta, transferência…).
// É um tipo especial de RegraNegocioException, para a API poder responder 404 Not Found
// em vez de 400 Bad Request. Fica na Aplicação porque é aqui que se vai buscar os dados
// aos repositórios; o domínio nunca "procura" nada.
public class NaoEncontradoException(string mensagem) : RegraNegocioException(mensagem);
