// Funções partilhadas pelo Portal Cliente e pela Consola Backoffice.
// Estas páginas são clientes HTTP como outro qualquer: só falam com a API
// (adapters A1/A2) e não sabem nada do domínio, dos casos de uso ou da base de dados.

// Faz um pedido à API e devolve o JSON (ou null quando não há corpo, ex.: 204).
// Se a API responder com erro, lança um Error com a mensagem que ela devolveu.
async function api(metodo, caminho, corpo) {
  const resposta = await fetch("/api" + caminho, {
    method: metodo,
    headers: corpo ? { "Content-Type": "application/json" } : {},
    body: corpo ? JSON.stringify(corpo) : undefined,
  });

  const texto = await resposta.text();
  const dados = texto ? JSON.parse(texto) : null;

  if (!resposta.ok) {
    throw new Error(mensagemDeErro(dados, resposta.status));
  }
  return { status: resposta.status, dados };
}

// A API devolve { erro } nas regras de negócio; o ASP.NET devolve { errors } quando o JSON é inválido.
function mensagemDeErro(dados, status) {
  if (dados?.erro) return dados.erro;
  if (dados?.errors) return Object.values(dados.errors).flat().join(" ");
  return `Erro ${status}.`;
}

const euros = new Intl.NumberFormat("pt-PT", { style: "currency", currency: "EUR" });
const formatarValor = (v) => euros.format(v);
const formatarData = (d) => new Date(d).toLocaleString("pt-PT", { dateStyle: "short", timeStyle: "short" });

// Evita que texto vindo da API seja interpretado como HTML.
function escapar(texto) {
  return String(texto ?? "").replace(/[&<>"']/g, (c) => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[c]));
}

const estado = (e) => `<span class="estado ${escapar(e)}">${escapar(e)}</span>`;

// Mensagem no canto do ecrã (ok / aviso / erro).
let temporizador;
function mostrarMensagem(texto, tipo = "ok") {
  const caixa = document.getElementById("mensagem");
  caixa.textContent = texto;
  caixa.className = tipo;
  caixa.style.display = "block";
  clearTimeout(temporizador);
  temporizador = setTimeout(() => (caixa.style.display = "none"), 5000);
}

// Corre uma ação e mostra o erro da API se falhar.
async function tentar(acao) {
  try { await acao(); } catch (e) { mostrarMensagem(e.message, "erro"); }
}

function copiar(texto) {
  navigator.clipboard?.writeText(texto);
  mostrarMensagem("Copiado: " + texto);
}
