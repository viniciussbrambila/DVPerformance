import { useEffect, useState } from "react";
import { Alert, Box, Button, Chip, MenuItem, TextField, Typography } from "@mui/material";
import { buscarComCache, lerCache, temCache } from "../utils/cacheSessao";
import { normalizarTextoBusca } from "../utils/busca";
import { API_BASE_URL, fetchAutenticado } from "../services/api";

const CHAVE_CACHE = "focosMusculares";
const API_URL = `${API_BASE_URL}/exercicios/focos-musculares`;

export const OPCOES_NIVEL_MINIMO = [
  {
    valor: "Iniciante",
    rotulo: "Iniciante (Liberado para Iniciante, Intermediário e Avançado)",
    resumo: "Iniciante (Todos)",
    cor: "success",
  },
  {
    valor: "Intermediário",
    rotulo: "Intermediário (Apenas Intermediário e Avançado)",
    resumo: "Intermediário+",
    cor: "warning",
  },
  {
    valor: "Avançado",
    rotulo: "Avançado (Exclusivo para Avançado)",
    resumo: "Avançado",
    cor: "error",
  },
];

const NIVEL_EXPERIENCIA_ORDEM = {
  Iniciante: 1,
  "Intermediário": 2,
  "Avançado": 3,
};

export function normalizarNivelExperiencia(nivel) {
  const texto = normalizarTextoBusca(nivel).trim();
  if (texto === "iniciante") return "Iniciante";
  if (texto === "intermediario") return "Intermediário";
  if (texto === "avancado") return "Avançado";
  return "";
}

export function nivelPermitidoParaAluno(nivelItem, experienciaAluno) {
  const nivelAlunoNormalizado = normalizarNivelExperiencia(experienciaAluno);
  if (!nivelAlunoNormalizado) return true;
  const nivelItemNormalizado =
    normalizarNivelExperiencia(nivelItem) || "Iniciante";
  return (
    NIVEL_EXPERIENCIA_ORDEM[nivelItemNormalizado] <=
    NIVEL_EXPERIENCIA_ORDEM[nivelAlunoNormalizado]
  );
}

export function obterNiveisPermitidos(experienciaAluno) {
  return OPCOES_NIVEL_MINIMO.map((opcao) => opcao.valor).filter((nivel) =>
    nivelPermitidoParaAluno(nivel, experienciaAluno),
  );
}

export function useFocosMusculares() {
  const [focos, setFocos] = useState(() => lerCache(CHAVE_CACHE) || {});
  const [carregando, setCarregando] = useState(() => !temCache(CHAVE_CACHE));
  const [erro, setErro] = useState("");
  const [tentativa, setTentativa] = useState(0);

  useEffect(() => {
    let ativo = true;
    setCarregando(true);
    setErro("");

    buscarComCache(
      CHAVE_CACHE,
      async () => {
        const resposta = await fetchAutenticado(API_URL);
        if (!resposta.ok) throw new Error(`HTTP ${resposta.status}`);
        const dados = await resposta.json();
        if (
          !dados ||
          Array.isArray(dados) ||
          typeof dados !== "object" ||
          !Object.values(dados).every(
            (opcoes) =>
              Array.isArray(opcoes) &&
              opcoes.every(
                (opcao) =>
                  typeof opcao?.id === "string" &&
                  typeof opcao?.nome === "string",
              ),
          )
        ) {
          throw new Error("Catálogo de focos inválido.");
        }
        return dados;
      },
      { forcar: tentativa > 0 },
    )
      .then((dados) => {
        if (ativo) setFocos(dados);
      })
      .catch(() => {
        if (ativo) {
          setErro(
            "Não foi possível carregar os focos musculares. O foco atual será mantido.",
          );
        }
      })
      .finally(() => {
        if (ativo) setCarregando(false);
      });

    return () => {
      ativo = false;
    };
  }, [tentativa]);

  return {
    focos,
    carregando,
    erro,
    recarregar: () => setTentativa((anterior) => anterior + 1),
  };
}

export function FocoMuscularLabel({ grupo, value, nivelMinimo, catalogo }) {
  const nomeFoco = value
    ? catalogo.focos[grupo]?.find((opcao) => opcao.id === value)?.nome || value
    : null;
  const infoNivel =
    OPCOES_NIVEL_MINIMO.find((n) => n.valor === nivelMinimo) ||
    OPCOES_NIVEL_MINIMO[0];

  return (
    <Box sx={{ display: "flex", flexWrap: "wrap", alignItems: "center", gap: 0.75, mt: 0.25 }}>
      {nomeFoco && (
        <Typography variant="caption" color="text.secondary">
          Foco: {nomeFoco}
        </Typography>
      )}
      <Chip
        label={`Nível: ${infoNivel.resumo}`}
        size="small"
        color={infoNivel.cor}
        variant="outlined"
        sx={{ height: 20, fontSize: "0.7rem", fontWeight: 600 }}
      />
    </Box>
  );
}

export default function FocoMuscularSelect({
  grupo,
  value = "",
  onChange,
  catalogo,
  error = false,
  helperText = "",
}) {
  const { focos, carregando, erro, recarregar } = catalogo;
  const opcoes = (focos[grupo] || []).filter((opcao) => opcao.id !== "geral");
  const focoForaDasOpcoes =
    value && value !== "geral" && !opcoes.some((opcao) => opcao.id === value);

  const textoAjuda =
    helperText ||
    (!grupo
      ? "Selecione o grupo muscular primeiro para liberar os padrões de movimento."
      : carregando && opcoes.length === 0
        ? "Carregando padrões de movimento..."
        : "Obrigatório: escolha o padrão biomecânico do movimento para que ele encaixe na ordem e nas vagas corretas do treino.");

  return (
    <Box>
      <TextField
        fullWidth
        select
        label="Foco Muscular / Padrão de Movimento"
        value={value === "geral" ? "" : value}
        onChange={onChange}
        error={error}
        disabled={!grupo || (carregando && opcoes.length === 0)}
        slotProps={{
          select: { displayEmpty: true },
          inputLabel: { shrink: true },
        }}
        helperText={textoAjuda}
      >
        <MenuItem value="" disabled>
          {grupo
            ? "Selecione o padrão biomecânico do movimento..."
            : "Selecione o grupo muscular primeiro"}
        </MenuItem>
        {focoForaDasOpcoes && (
          <MenuItem value={value}>Foco salvo: {value}</MenuItem>
        )}
        {opcoes.map((opcao) => (
          <MenuItem key={opcao.id} value={opcao.id}>
            {opcao.nome}
          </MenuItem>
        ))}
      </TextField>
      {erro && (
        <Alert
          severity="warning"
          sx={{ mt: 1 }}
          action={
            <Button
              color="inherit"
              size="small"
              onClick={recarregar}
              disabled={carregando}
            >
              Tentar novamente
            </Button>
          }
        >
          {erro}
        </Alert>
      )}
    </Box>
  );
}
