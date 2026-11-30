import { API_BASE_URL, fetchAutenticado } from "../services/api";

const cache = new Map();
const requisicoesEmAndamento = new Map();

const TTL_PADRAO_MS = 60_000;

export function lerCache(chave) {
  return cache.get(chave)?.dados;
}

export function temCache(chave) {
  return cache.has(chave);
}

export function salvarCache(chave, dados) {
  cache.set(chave, {
    dados,
    atualizadoEm: Date.now(),
  });
  return dados;
}

function cacheEstaFresco(chave, ttlMs = TTL_PADRAO_MS) {
  const entrada = cache.get(chave);
  return Boolean(
    entrada && entrada.atualizadoEm > 0 && Date.now() - entrada.atualizadoEm < ttlMs,
  );
}

export function expirarCachePorPrefixo(prefixo) {
  for (const chave of requisicoesEmAndamento.keys()) {
    if (chave.startsWith(prefixo)) requisicoesEmAndamento.delete(chave);
  }
  for (const [chave, entrada] of cache.entries()) {
    if (chave.startsWith(prefixo)) {
      entrada.atualizadoEm = 0;
    }
  }
}

export function removerCachePorPrefixo(prefixo) {
  for (const chave of requisicoesEmAndamento.keys()) {
    if (chave.startsWith(prefixo)) requisicoesEmAndamento.delete(chave);
  }
  for (const chave of cache.keys()) {
    if (chave.startsWith(prefixo)) cache.delete(chave);
  }
}

export function atualizarItemEmListasCache(prefixo, idItem, parcialOuFn) {
  for (const [chave, entrada] of cache.entries()) {
    if (chave.startsWith(prefixo) && Array.isArray(entrada.dados)) {
      entrada.dados = entrada.dados.map((item) => {
        if (String(item?.id) !== String(idItem)) return item;
        return typeof parcialOuFn === "function"
          ? parcialOuFn(item)
          : { ...item, ...parcialOuFn };
      });
      entrada.atualizadoEm = 0;
    }
  }
}

export function removerCache(chave) {
  requisicoesEmAndamento.delete(chave);
  cache.delete(chave);
}

export function limparCacheSessao() {
  cache.clear();
  requisicoesEmAndamento.clear();
}

export async function buscarComCache(
  chave,
  buscarDaApi,
  { forcar = false, ttlMs = TTL_PADRAO_MS } = {},
) {
  if (!forcar && cacheEstaFresco(chave, ttlMs)) {
    return lerCache(chave);
  }

  if (!forcar && requisicoesEmAndamento.has(chave)) {
    return requisicoesEmAndamento.get(chave);
  }

  const promessa = (async () => {
    try {
      const dados = await buscarDaApi();
      return salvarCache(chave, dados);
    } finally {
      if (requisicoesEmAndamento.get(chave) === promessa) {
        requisicoesEmAndamento.delete(chave);
      }
    }
  })();

  requisicoesEmAndamento.set(chave, promessa);
  return promessa;
}

export function preCarregarSessao(usuarioId) {
  if (!usuarioId) return;

  const buscarJson = async (url) => {
    const resp = await fetchAutenticado(url, { cache: "no-store" });
    if (!resp.ok) throw new Error(`HTTP ${resp.status}`);
    return resp.json();
  };

  buscarComCache(`exercicios:${usuarioId}`, () =>
    buscarJson(`${API_BASE_URL}/exercicios?usuarioId=${usuarioId}`),
  ).catch(() => {});

  buscarComCache(`maquinas:${usuarioId}`, () =>
    buscarJson(`${API_BASE_URL}/maquinas?usuarioId=${usuarioId}`),
  ).catch(() => {});

  buscarComCache(`alunos:${usuarioId}`, () =>
    buscarJson(`${API_BASE_URL}/alunos?usuarioId=${usuarioId}`),
  ).catch(() => {});

  buscarComCache(`alunosSemTreino:${usuarioId}`, () =>
    buscarJson(`${API_BASE_URL}/alunos/sem-treino?usuarioId=${usuarioId}`),
  ).catch(() => {});

  buscarComCache(`planos:${usuarioId}`, async () => {
    const planos = await buscarJson(
      `${API_BASE_URL}/treinos?usuarioId=${usuarioId}`,
    );
    if (Array.isArray(planos)) {
      planos.forEach((p) => {
        if (p?.id != null) salvarCache(`planoDetalhe:${p.id}`, p);
      });
    }
    return planos;
  }).catch(() => {});
}
