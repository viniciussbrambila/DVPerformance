using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DVPerformance.Api.Migrations
{
    /// <inheritdoc />
    public partial class CriarTabelasIniciais : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "dicas_objetivo",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    objetivo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    texto = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dicas_objetivo", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "grupos_musculares",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nome = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    regiao = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    ordem_prioridade = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_grupos_musculares", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "usuarios",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nome_usuario = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    senha = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    perfil = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    catalogo_inicializado = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    ativo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuarios", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "alunos",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nome = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    sexo = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: false),
                    data_de_nascimento = table.Column<DateOnly>(type: "date", nullable: true),
                    experiencia = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    frequencia_semanal = table.Column<int>(type: "integer", nullable: false),
                    objetivo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    peso = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    altura = table.Column<decimal>(type: "numeric(4,2)", precision: 4, scale: 2, nullable: true),
                    data_cadastro = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    usuario_id = table.Column<int>(type: "integer", nullable: true),
                    ativo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_alunos", x => x.id);
                    table.ForeignKey(
                        name: "FK_alunos_usuarios_usuario_id",
                        column: x => x.usuario_id,
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "exercicios",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nome = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    grupo_muscular_id = table.Column<int>(type: "integer", nullable: false),
                    foco_muscular = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    nivel_minimo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "Iniciante"),
                    descricao = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    usuario_id = table.Column<int>(type: "integer", nullable: true),
                    ativo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_exercicios", x => x.id);
                    table.ForeignKey(
                        name: "FK_exercicios_grupos_musculares_grupo_muscular_id",
                        column: x => x.grupo_muscular_id,
                        principalTable: "grupos_musculares",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_exercicios_usuarios_usuario_id",
                        column: x => x.usuario_id,
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "maquinas",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nome = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    grupo_muscular_id = table.Column<int>(type: "integer", nullable: false),
                    foco_muscular = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    nivel_minimo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "Iniciante"),
                    descricao = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    usuario_id = table.Column<int>(type: "integer", nullable: true),
                    ativo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_maquinas", x => x.id);
                    table.ForeignKey(
                        name: "FK_maquinas_grupos_musculares_grupo_muscular_id",
                        column: x => x.grupo_muscular_id,
                        principalTable: "grupos_musculares",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_maquinas_usuarios_usuario_id",
                        column: x => x.usuario_id,
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "treinos",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    aluno_id = table.Column<int>(type: "integer", nullable: false),
                    usuario_id = table.Column<int>(type: "integer", nullable: true),
                    dica_objetivo_id = table.Column<int>(type: "integer", nullable: true),
                    segunda_dica_objetivo_id = table.Column<int>(type: "integer", nullable: true),
                    nome_plano = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    divisao = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    tempo_aerobico = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValue: "Rascunho"),
                    data_criacao = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ativo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_treinos", x => x.id);
                    table.CheckConstraint("ck_treinos_dicas_distintas", "\"dica_objetivo_id\" <> \"segunda_dica_objetivo_id\"");
                    table.ForeignKey(
                        name: "FK_treinos_alunos_aluno_id",
                        column: x => x.aluno_id,
                        principalTable: "alunos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_treinos_dicas_objetivo_dica_objetivo_id",
                        column: x => x.dica_objetivo_id,
                        principalTable: "dicas_objetivo",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_treinos_dicas_objetivo_segunda_dica_objetivo_id",
                        column: x => x.segunda_dica_objetivo_id,
                        principalTable: "dicas_objetivo",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_treinos_usuarios_usuario_id",
                        column: x => x.usuario_id,
                        principalTable: "usuarios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "itens_treino",
                columns: table => new
                {
                    id_item = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    treino_id = table.Column<int>(type: "integer", nullable: false),
                    divisao_treino = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ordem_exercicio = table.Column<int>(type: "integer", nullable: false),
                    exercicio_id = table.Column<int>(type: "integer", nullable: true),
                    maquina_id = table.Column<int>(type: "integer", nullable: true),
                    series = table.Column<int>(type: "integer", nullable: false),
                    repeticao = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    tempo_descanso = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    tempo_aerobico = table.Column<int>(type: "integer", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_itens_treino", x => x.id_item);
                    table.ForeignKey(
                        name: "FK_itens_treino_exercicios_exercicio_id",
                        column: x => x.exercicio_id,
                        principalTable: "exercicios",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_itens_treino_maquinas_maquina_id",
                        column: x => x.maquina_id,
                        principalTable: "maquinas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_itens_treino_treinos_treino_id",
                        column: x => x.treino_id,
                        principalTable: "treinos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "dicas_objetivo",
                columns: new[] { "id", "objetivo", "texto" },
                values: new object[,]
                {
                    { 1, "Hipertrofia", "Segure a descida do peso com controle em cada repetição. Não deixe o peso despencar: controlar a volta força o músculo a trabalhar o dobro e gera muito mais resultado." },
                    { 2, "Hipertrofia", "Tente aumentar um pouco o peso ou fazer 1 ou 2 repetições a mais com o passar das semanas, mas só suba a carga quando conseguir fazer o movimento completo e bem feito." },
                    { 3, "Hipertrofia", "Respeite o tempo de descanso marcado na ficha. Descansar o tempo certo recupera sua energia para você conseguir pegar firme na próxima série." },
                    { 4, "Hipertrofia", "O músculo cresce quando você descansa, não durante o treino. Procure dormir de 7 a 9 horas por noite para seu corpo se recuperar e construir massa muscular." },
                    { 5, "Hipertrofia", "Inclua boas fontes de proteína nas suas refeições ao longo do dia e beba bastante água: é disso que seu corpo precisa para construir músculos." },
                    { 6, "Hipertrofia", "Treine até sentir que o músculo realmente cansou nas últimas repetições, mas sem roubar no movimento ou dar impulsos com o corpo para levantar o peso." },
                    { 7, "Hipertrofia", "Foque no músculo que está treinando em vez de apenas mover o peso no automático. Sinta ele alongar e contrair bem a cada repetição." },
                    { 8, "Hipertrofia", "Faça o cardio depois da musculação no ritmo moderado indicado na ficha. Isso melhora seu fôlego e ajuda o corpo a absorver melhor os nutrientes sem atrapalhar o ganho de massa." },
                    { 9, "Hipertrofia", "Nunca pule o aquecimento antes de pegar pesado. Fazer 1 ou 2 séries leves prepara suas articulações, evita lesões e melhora sua força no treino." },
                    { 10, "Hipertrofia", "Mais vale treinar bem toda semana do que fazer um treino exagerado e faltar nos outros dias. A regularidade é o que traz resultados visíveis." },
                    { 11, "Hipertrofia", "Anote os pesos que você usa nos exercícios principais. Assim você acompanha sua evolução de verdade e sabe exatamente quando está na hora de aumentar a carga." },
                    { 12, "Hipertrofia", "Não treine o mesmo músculo em dias seguidos. Siga a divisão da sua ficha para dar o descanso necessário para o músculo crescer mais forte." },
                    { 13, "Emagrecimento", "Fique de olho no relógio e respeite os descansos curtos da ficha. Isso mantém seus batimentos acelerados e faz você gastar muito mais calorias no treino." },
                    { 14, "Emagrecimento", "Musculação também emagrece! Manter e ganhar músculos deixa seu metabolismo mais acelerado até em repouso e ajuda a evitar a flacidez enquanto você perde peso." },
                    { 15, "Emagrecimento", "Fazer o cardio logo após a musculação turbina a queima de gordura, já que seu corpo já gastou a energia rápida durante os exercícios com peso." },
                    { 16, "Emagrecimento", "Mexa-se mais fora da academia: troque o elevador pela escada, caminhe sempre que puder e evite ficar sentado por horas. Esses pequenos hábitos fazem muita diferença na balança." },
                    { 17, "Emagrecimento", "Beba bastante água ao longo do dia e durante o treino. Além de melhorar sua disposição, a água ajuda o metabolismo a funcionar bem e controla a sensação de fome." },
                    { 18, "Emagrecimento", "Não pegue leve demais nos pesos só porque quer emagrecer. Treinar com intensidade mostra ao seu corpo que ele precisa queimar gordura, e não os seus músculos." },
                    { 19, "Emagrecimento", "O treino anda junto com a alimentação: prefira comidas naturais, frutas, verduras e boas proteínas no dia a dia, sem precisar passar fome com dietas radicais." },
                    { 20, "Emagrecimento", "Dormir bem ajuda a emagrecer: noites mal dormidas aumentam o estresse e a vontade de comer doces e besteiras no dia seguinte, além de tirarem sua energia para treinar." },
                    { 21, "Emagrecimento", "Cuidado para não exagerar na comida achando que 'já queimou tudo na academia'. É o equilíbrio diário entre treino e alimentação que transforma seu corpo." },
                    { 22, "Emagrecimento", "Não se prenda só ao número da balança! Observe como suas roupas estão vestindo, suas medidas e sua disposição, pois você pode estar trocando gordura por músculo." },
                    { 23, "Emagrecimento", "Capriche nos exercícios que trabalham vários músculos ao mesmo tempo (como agachamento, leg press e puxadas). Eles exigem mais do corpo e queimam muito mais calorias." },
                    { 24, "Emagrecimento", "Nos dias de preguiça, vá treinar mesmo assim, nem que seja em um ritmo mais leve. Manter o hábito ativo vale muito mais do que esperar pelo dia perfeito." },
                    { 25, "Força", "No treino de força, o descanso maior entre as séries é obrigatório. Espere o tempo completo marcado na ficha para recuperar totalmente a energia antes de levantar pesado de novo." },
                    { 26, "Força", "Trave bem o abdômen e respire fundo antes de iniciar cada repetição pesada. Um tronco firme protege sua coluna e ajuda você a empurrar ou puxar mais peso com segurança." },
                    { 27, "Força", "Antes de colocar sua carga máxima no primeiro exercício, faça algumas séries de aquecimento aumentando o peso aos poucos. Isso prepara seu corpo e suas articulações para o esforço." },
                    { 28, "Força", "Desça o peso com total controle e faça força para subir com firmeza e explosão. Essa intenção de velocidade ativa mais fibras musculares e aumenta sua força." },
                    { 29, "Força", "Técnica sempre vem antes do peso: se perceber que a postura entortou ou que você está forçando a coluna para subir a carga, pare a série e ajuste o peso." },
                    { 30, "Força", "Antes de começar o movimento, firme bem os pés no chão, encaixe os ombros e segure a barra com firmeza. Uma base estável evita desperdício de energia." },
                    { 31, "Força", "Não tenha pressa de dobrar os pesos. Aumentar de 1 kg em 1 kg ou 2 kg em 2 kg toda semana gera um ganho enorme de força sem machucar suas articulações." },
                    { 32, "Força", "Dê o seu máximo nos primeiros exercícios da ficha (como supino, agachamento e remadas), pois você ainda está descansado e são eles que constroem sua base de força." },
                    { 33, "Força", "Mantenha o cardio em ritmo leve, apenas como indicado na ficha. O objetivo aqui é cuidar do coração sem gastar a energia que você precisa para levantar cargas altas." },
                    { 34, "Força", "Faça exercícios de mobilidade para ombros, quadris e tornozelos. Articulações soltas e flexíveis permitem movimentos mais profundos, seguros e com muito mais força." },
                    { 35, "Força", "Respeite os dias de descanso da semana. Levantar cargas altas exige muito do corpo, e é no repouso que você realmente fica mais forte para o próximo treino." },
                    { 36, "Força", "Não vá treinar força em jejum ou desidratado. Alimente-se bem e beba água antes do treino para ter energia suficiente na hora de encarar os pesos maiores." },
                    { 37, "Resistência", "Mantenha um ritmo constante e respire sem prender o ar durante as séries longas. Segurar a respiração faz você cansar muito mais rápido." },
                    { 38, "Resistência", "Escolha um peso que permita completar todas as repetições altas da ficha mantendo a postura correta do começo ao fim, sem precisar parar no meio da série." },
                    { 39, "Resistência", "Respeite os intervalos curtos de descanso entre as séries. É exatamente treinar com o músculo ainda um pouco cansado que aumenta sua resistência física." },
                    { 40, "Resistência", "Beba água antes, durante e depois do treino. Em treinos longos e com muitas repetições, a falta de água derruba seu fôlego e sua energia rapidamente." },
                    { 41, "Resistência", "Faça o cardio contínuo após o treino no ritmo indicado na ficha. Ele fortalece seu coração, aumenta o fôlego e ajuda seu corpo a se recuperar mais rápido do cansaço." },
                    { 42, "Resistência", "Quando o músculo começar a queimar nas repetições finais, não encurte o movimento. Manter a amplitude completa mesmo cansado é o que desenvolve resistência de verdade." },
                    { 43, "Resistência", "Inclua carboidratos saudáveis na sua alimentação (como arroz, aveia, frutas e raízes). Eles são o combustível principal para aguentar treinos longos sem perder o ritmo." },
                    { 44, "Resistência", "Relaxe o pescoço e não tensione os ombros à toa durante os exercícios. Evitar tensão desnecessária economiza energia para você ir mais longe na série." },
                    { 45, "Resistência", "Você sabe que está evoluindo quando o mesmo treino começa a parecer mais fácil e sua respiração volta ao normal cada vez mais rápido entre uma série e outra." },
                    { 46, "Resistência", "Tire 5 minutinhos para fazer alongamentos leves ao final do treino. Isso alivia a rigidez muscular e deixa seu corpo mais solto para as próximas sessões da semana." },
                    { 47, "Resistência", "A regularidade é o segredo do fôlego: quanto mais constante você for na semana, mais rápido seu corpo se adapta e demora mais para cansar." },
                    { 48, "Resistência", "Nas últimas repetições, quando o cansaço bater, redobre a atenção na postura e mantenha o abdômen firme para não sobrecarregar a lombar." }
                });

            migrationBuilder.InsertData(
                table: "grupos_musculares",
                columns: new[] { "id", "nome", "ordem_prioridade", "regiao" },
                values: new object[,]
                {
                    { 1, "Peito", 1, "Membros Superiores" },
                    { 2, "Costas", 1, "Membros Superiores" },
                    { 3, "Quadríceps", 1, "Membros Inferiores" },
                    { 4, "Posterior de Coxa", 1, "Membros Inferiores" },
                    { 5, "Glúteos", 1, "Membros Inferiores" },
                    { 6, "Ombros", 2, "Membros Superiores" },
                    { 7, "Trapézio", 3, "Membros Superiores" },
                    { 8, "Adutores / Abdutores", 2, "Membros Inferiores" },
                    { 9, "Bíceps", 2, "Membros Superiores" },
                    { 10, "Tríceps", 2, "Membros Superiores" },
                    { 11, "Panturrilha", 3, "Membros Inferiores" },
                    { 12, "Antebraço", 4, "Membros Superiores" },
                    { 13, "Abdômen", 4, "Core / Tronco" },
                    { 14, "Lombar", 4, "Core / Tronco" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_alunos_usuario_id",
                table: "alunos",
                column: "usuario_id");

            migrationBuilder.CreateIndex(
                name: "IX_dicas_objetivo_objetivo",
                table: "dicas_objetivo",
                column: "objetivo");

            migrationBuilder.CreateIndex(
                name: "IX_exercicios_grupo_muscular_id",
                table: "exercicios",
                column: "grupo_muscular_id");

            migrationBuilder.CreateIndex(
                name: "IX_exercicios_usuario_id_ativo",
                table: "exercicios",
                columns: new[] { "usuario_id", "ativo" });

            migrationBuilder.CreateIndex(
                name: "IX_grupos_musculares_nome",
                table: "grupos_musculares",
                column: "nome",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_itens_treino_exercicio_id",
                table: "itens_treino",
                column: "exercicio_id");

            migrationBuilder.CreateIndex(
                name: "IX_itens_treino_maquina_id",
                table: "itens_treino",
                column: "maquina_id");

            migrationBuilder.CreateIndex(
                name: "IX_itens_treino_treino_id",
                table: "itens_treino",
                column: "treino_id");

            migrationBuilder.CreateIndex(
                name: "IX_maquinas_grupo_muscular_id",
                table: "maquinas",
                column: "grupo_muscular_id");

            migrationBuilder.CreateIndex(
                name: "IX_maquinas_usuario_id_ativo",
                table: "maquinas",
                columns: new[] { "usuario_id", "ativo" });

            migrationBuilder.CreateIndex(
                name: "IX_treinos_aluno_id",
                table: "treinos",
                column: "aluno_id");

            migrationBuilder.CreateIndex(
                name: "IX_treinos_dica_objetivo_id",
                table: "treinos",
                column: "dica_objetivo_id");

            migrationBuilder.CreateIndex(
                name: "IX_treinos_segunda_dica_objetivo_id",
                table: "treinos",
                column: "segunda_dica_objetivo_id");

            migrationBuilder.CreateIndex(
                name: "IX_treinos_usuario_id",
                table: "treinos",
                column: "usuario_id");

            migrationBuilder.CreateIndex(
                name: "IX_usuarios_nome_usuario",
                table: "usuarios",
                column: "nome_usuario",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "itens_treino");

            migrationBuilder.DropTable(
                name: "exercicios");

            migrationBuilder.DropTable(
                name: "maquinas");

            migrationBuilder.DropTable(
                name: "treinos");

            migrationBuilder.DropTable(
                name: "grupos_musculares");

            migrationBuilder.DropTable(
                name: "alunos");

            migrationBuilder.DropTable(
                name: "dicas_objetivo");

            migrationBuilder.DropTable(
                name: "usuarios");
        }
    }
}
