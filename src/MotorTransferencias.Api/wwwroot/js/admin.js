// Consola Backoffice: usa os ports P2 (pendentes), P3 (gerir contas) e P4 (consultar contas) através da API.

let contas = [];   // todas as contas (GET /api/contas), para mostrar nomes em vez de IDs

const titular = (c) => c.titulares[0]?.nome ?? "—";

function nomeDaConta(id) {
  const c = contas.find((x) => x.id === id);
  return c ? `${escapar(titular(c))}<br><span class="suave">${escapar(c.iban)}</span>` : escapar(id);
}

// ---------- Extra: todas as contas ----------
async function carregarContas() {
  ({ dados: contas } = await api("GET", "/contas"));
  const caixa = document.getElementById("todasContas");

  if (contas.length === 0) {
    caixa.innerHTML = `<p class="vazio">Ainda não há contas. Abre a primeira acima.</p>`;
    return;
  }

  caixa.innerHTML = `
    <table>
      <tr><th>Titular</th><th>IBAN</th><th>Estado</th><th class="num">Saldo</th><th></th></tr>
      ${contas.map((c) => `
        <tr>
          <td>${escapar(titular(c))}</td>
          <td class="mono">${escapar(c.iban)}</td>
          <td>${estado(c.estado)}</td>
          <td class="num">${formatarValor(c.saldo)}</td>
          <td><div class="acoes" style="justify-content: flex-end;">
            <button class="pequeno secundario" data-ver="${c.id}">Consultar</button>
            ${c.estado === "Bloqueada"
              ? `<button class="pequeno secundario" data-acao="desbloquear" data-conta="${c.id}">Desbloquear</button>`
              : `<button class="pequeno perigo" data-acao="bloquear" data-conta="${c.id}">Bloquear</button>`}
            <a class="pequeno" href="cliente.html?cliente=${encodeURIComponent(c.titulares[0]?.clienteId ?? "")}" target="_blank">Portal do cliente ↗</a>
          </div></td>
        </tr>`).join("")}
    </table>`;
}

document.getElementById("todasContas").addEventListener("click", (e) => {
  const { ver, acao, conta } = e.target.dataset;
  if (ver) {
    document.getElementById("contaId").value = ver;
    tentar(() => consultarConta(ver));
  }
  if (acao) tentar(() => bloquearOuDesbloquear(conta, acao));
});

document.getElementById("atualizarContas").addEventListener("click", () => tentar(carregarContas));

// ---------- UC08: bloquear / desbloquear ----------
async function bloquearOuDesbloquear(id, acao) {
  await api("POST", `/contas/${id}/${acao}`);   // 204
  mostrarMensagem(acao === "bloquear" ? "Conta bloqueada." : "Conta desbloqueada.", acao === "bloquear" ? "aviso" : "ok");
  await carregarContas();
  if (document.getElementById("contaId").value.trim() === id) await consultarConta(id);
}

// ---------- UC04 · UC05 · UC06: pendentes ----------
async function carregarPendentes() {
  const { dados } = await api("GET", "/transferencias/pendentes");
  const caixa = document.getElementById("pendentes");

  if (dados.length === 0) {
    caixa.innerHTML = `<p class="vazio">Não há transferências pendentes.</p>`;
    return;
  }

  caixa.innerHTML = `
    <table>
      <tr><th>Pedida em</th><th>Origem</th><th>Destino</th><th class="num">Valor</th><th></th></tr>
      ${dados.map((t) => `
        <tr>
          <td>${formatarData(t.dataTransferencia)}</td>
          <td class="mono">${nomeDaConta(t.contaOrigemId)}</td>
          <td class="mono">${nomeDaConta(t.contaDestinoId)}</td>
          <td class="num"><strong>${formatarValor(t.valor)}</strong></td>
          <td><div class="acoes" style="justify-content: flex-end;">
            <button class="pequeno" data-aprovar="${t.id}">Aprovar</button>
            <button class="pequeno perigo" data-rejeitar="${t.id}">Rejeitar</button>
          </div></td>
        </tr>`).join("")}
    </table>`;
}

document.getElementById("pendentes").addEventListener("click", (e) => {
  const { aprovar, rejeitar } = e.target.dataset;

  if (aprovar) tentar(async () => {
    // 200 = aprovada; 409 = já não é possível (ex.: o saldo mudou desde o pedido).
    await api("POST", `/transferencias/${aprovar}/aprovar`);
    mostrarMensagem("Transferência aprovada e executada.");
    await Promise.all([carregarPendentes(), carregarContas()]);
  });

  if (rejeitar) tentar(async () => {
    if (!confirm("Rejeitar esta transferência?")) return;
    await api("POST", `/transferencias/${rejeitar}/rejeitar`);
    mostrarMensagem("Transferência rejeitada.", "aviso");
    await carregarPendentes();
  });
});

document.getElementById("atualizarPendentes").addEventListener("click", () => tentar(carregarPendentes));

// ---------- UC07: abrir conta ----------
document.getElementById("formAbrir").addEventListener("submit", (e) => {
  e.preventDefault();
  tentar(async () => {
    const valor = (id) => document.getElementById(id).value.trim();
    const { dados: conta } = await api("POST", "/contas", {
      nome: valor("nome"), nif: valor("nif"), email: valor("email"), cc: valor("cc"),
      iban: valor("iban"), saldoInicial: Number(valor("saldoInicial")),
    });

    e.target.reset();
    mostrarMensagem(`Conta aberta para ${titular(conta)}.`);
    await carregarContas();
    document.getElementById("contaId").value = conta.id;
    await consultarConta(conta.id);
  });
});

// ---------- UC02: consultar uma conta ----------
async function consultarConta(id) {
  const { dados } = await api("GET", `/contas/${id}/saldo`);
  const conta = contas.find((c) => c.id === id);

  document.getElementById("detalheConta").innerHTML = `
    <p class="suave" style="margin-top: 16px;">${escapar(conta ? titular(conta) : "")} · <span class="mono">${escapar(dados.iban)}</span> ${conta ? estado(conta.estado) : ""}</p>
    <div class="saldo-grande">${formatarValor(dados.saldo)}</div>
    ${dados.movimentos.length === 0 ? `<p class="vazio">Sem movimentos.</p>` : `
    <table>
      <tr><th>Data</th><th>Descrição</th><th>Estado</th><th class="num">Valor</th></tr>
      ${dados.movimentos.map((t) => {
        const enviada = t.contaOrigemId === id;
        return `<tr>
          <td>${formatarData(t.dataTransferencia)}</td>
          <td>${enviada ? "Para" : "De"} ${nomeDaConta(enviada ? t.contaDestinoId : t.contaOrigemId)}</td>
          <td>${estado(t.estado)}</td>
          <td class="num ${enviada ? "saida" : "entrada"}">${enviada ? "−" : "+"}${formatarValor(t.valor)}</td>
        </tr>`;
      }).join("")}
    </table>`}`;
}

document.getElementById("formConsultar").addEventListener("submit", (e) => {
  e.preventDefault();
  tentar(() => consultarConta(document.getElementById("contaId").value.trim()));
});

// ---------- Arranque ----------
tentar(async () => {
  await carregarContas();     // primeiro as contas, para os pendentes mostrarem nomes
  await carregarPendentes();
});
