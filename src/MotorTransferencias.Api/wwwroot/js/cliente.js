// Portal Cliente: usa os ports P1 (transferir), P4 (consultar contas) e P10 (beneficiários) através da API.

let clienteId = null;
let contas = [];
let contaSelecionada = null;

let todasAsContas = [];   // GET /api/contas: para escolher o cliente e mostrar nomes em vez de IDs

function nomeDaConta(id) {
  const c = todasAsContas.find((x) => x.id === id);
  return c ? `${c.titulares[0]?.nome ?? ""} · ${c.iban}` : id;
}

// ---------- Entrar / sair ----------
async function prepararEntrada() {
  ({ dados: todasAsContas } = await api("GET", "/contas"));
  const clientes = new Map(todasAsContas.flatMap((c) => c.titulares.map((t) => [t.clienteId, t.nome])));
  document.getElementById("escolherCliente").innerHTML += [...clientes]
    .map(([id, nome]) => `<option value="${escapar(id)}">${escapar(nome)}</option>`).join("");

  // O link "Portal do cliente" da Consola abre esta página com ?cliente=<id>.
  const doLink = new URLSearchParams(location.search).get("cliente") ?? sessionStorage.getItem("clienteId");
  if (doLink) entrar(doLink);
}

document.getElementById("formEntrar").addEventListener("submit", (e) => {
  e.preventDefault();
  const id = document.getElementById("clienteId").value.trim() || document.getElementById("escolherCliente").value;
  if (id) entrar(id);
});

function entrar(id) {
  tentar(async () => {
    clienteId = id;
    await carregarContas();
    if (contas.length === 0) {
      clienteId = null;
      throw new Error("Não foram encontradas contas para este cliente.");
    }
    sessionStorage.setItem("clienteId", id);
    const titular = contas[0].titulares.find((t) => t.clienteId === id);
    document.getElementById("nomeCliente").textContent = titular ? "· " + titular.nome : "";
    document.getElementById("entrar").hidden = true;
    document.getElementById("area").hidden = false;
    document.getElementById("sair").hidden = false;
    await selecionarConta(contas[0].id);
  });
}

document.getElementById("sair").addEventListener("click", () => {
  sessionStorage.removeItem("clienteId");
  location.href = "cliente.html";
});

// ---------- UC03: as minhas contas ----------
async function carregarContas() {
  const { dados } = await api("GET", `/contas/cliente/${clienteId}`);
  contas = dados;
  desenharContas();

  // Sugestões no campo "Para": as outras contas (as do próprio cliente aparecem como "Minha conta").
  const sugestoes = new Map();
  todasAsContas.forEach((c) => sugestoes.set(c.id, nomeDaConta(c.id)));
  contas.forEach((c) => sugestoes.set(c.id, `Minha conta · ${c.iban}`));
  document.getElementById("destinosConhecidos").innerHTML = [...sugestoes]
    .map(([id, texto]) => `<option value="${escapar(id)}">${escapar(texto)}</option>`).join("");
}

function desenharContas() {
  document.getElementById("contas").innerHTML = contas.map((c) => `
    <button class="conta ${c.id === contaSelecionada ? "selecionada" : ""}" data-conta="${c.id}">
      <div class="mono">${escapar(c.iban)}</div>
      <div class="saldo">${formatarValor(c.saldo)}</div>
      ${estado(c.estado)}
    </button>`).join("");
}

document.getElementById("contas").addEventListener("click", (e) => {
  const botao = e.target.closest("[data-conta]");
  if (botao) tentar(() => selecionarConta(botao.dataset.conta));
});

async function selecionarConta(id) {
  contaSelecionada = id;
  desenharContas();
  const conta = contas.find((c) => c.id === id);
  document.getElementById("origem").textContent = conta.iban;
  await Promise.all([carregarMovimentos(), carregarBeneficiarios()]);
}

// ---------- UC02: saldo e movimentos ----------
async function carregarMovimentos() {
  const { dados } = await api("GET", `/contas/${contaSelecionada}/saldo`);
  document.getElementById("saldo").textContent = formatarValor(dados.saldo);
  document.getElementById("ibanSelecionado").textContent = dados.iban;

  const caixa = document.getElementById("movimentos");
  if (dados.movimentos.length === 0) {
    caixa.innerHTML = `<p class="vazio">Ainda não há movimentos.</p>`;
    return;
  }

  caixa.innerHTML = `
    <table>
      <tr><th>Data</th><th>Descrição</th><th>Estado</th><th class="num">Valor</th></tr>
      ${dados.movimentos.map((t) => {
        const enviada = t.contaOrigemId === contaSelecionada;
        const outra = enviada ? t.contaDestinoId : t.contaOrigemId;
        return `
          <tr>
            <td>${formatarData(t.dataTransferencia)}</td>
            <td>${enviada ? "Para" : "De"} ${escapar(nomeDaConta(outra))}</td>
            <td>${estado(t.estado)}</td>
            <td class="num ${enviada ? "saida" : "entrada"}">${enviada ? "−" : "+"}${formatarValor(t.valor)}</td>
          </tr>`;
      }).join("")}
    </table>`;
}

// ---------- UC01: transferir ----------
document.getElementById("formTransferir").addEventListener("submit", (e) => {
  e.preventDefault();
  tentar(async () => {
    const { status } = await api("POST", "/transferencias", {
      contaOrigemId: contaSelecionada,
      contaDestinoId: document.getElementById("destino").value.trim(),
      valor: Number(document.getElementById("valor").value),
    });

    // 201 = concluída na hora; 202 = aceite, mas pendente de aprovação (RN05).
    if (status === 202) mostrarMensagem("Transferência pendente: aguarda aprovação do banco.", "aviso");
    else mostrarMensagem("Transferência concluída.");

    e.target.reset();
    await carregarContas();
    await carregarMovimentos();
  });
});

// ---------- Extra: beneficiários favoritos ----------
async function carregarBeneficiarios() {
  const { dados } = await api("GET", `/contas/${contaSelecionada}/beneficiarios`);
  const caixa = document.getElementById("beneficiarios");

  if (dados.length === 0) {
    caixa.innerHTML = `<p class="vazio">Esta conta ainda não tem favoritos.</p>`;
    return;
  }

  caixa.innerHTML = `
    <table>
      <tr><th>Nome</th><th>IBAN</th><th></th></tr>
      ${dados.map((b) => `
        <tr>
          <td>${escapar(b.nome)}</td>
          <td class="mono">${escapar(b.iban)}</td>
          <td><div class="acoes" style="justify-content: flex-end;">
            <button class="pequeno secundario" data-copiar="${escapar(b.iban)}">Copiar IBAN</button>
            <button class="pequeno perigo" data-remover="${b.id}">Remover</button>
          </div></td>
        </tr>`).join("")}
    </table>`;
}

document.getElementById("beneficiarios").addEventListener("click", (e) => {
  if (e.target.dataset.copiar) copiar(e.target.dataset.copiar);
  const id = e.target.dataset.remover;
  if (id) tentar(async () => {
    await api("DELETE", `/contas/${contaSelecionada}/beneficiarios/${id}`);
    mostrarMensagem("Favorito removido.", "aviso");
    await carregarBeneficiarios();
  });
});

document.getElementById("formBeneficiario").addEventListener("submit", (e) => {
  e.preventDefault();
  tentar(async () => {
    await api("POST", `/contas/${contaSelecionada}/beneficiarios`, {
      nome: document.getElementById("nomeBenef").value.trim(),
      iban: document.getElementById("ibanBenef").value.trim(),
    });
    e.target.reset();
    mostrarMensagem("Favorito adicionado.");
    await carregarBeneficiarios();
  });
});

// ---------- Arranque ----------
tentar(prepararEntrada);
