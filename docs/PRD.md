# PRD — Rateio de Confraternização

## 1. Visão geral

Aplicação SPA Blazor WebAssembly para organizar despesas de confraternizações de fim de ano, registrar presenças por dia, controlar despesas, contribuições e pagamentos, e calcular quanto cada pessoa ou responsável financeiro deve pagar ou receber. Deve funcionar offline após instalada, guardar os dados no IndexedDB do navegador e permitir importar/exportar JSON.

## 2. Problema e objetivo

Hoje o controle é feito em planilha, com diárias, compras, parcelas e acertos manuais. A aplicação deve reduzir cálculos manuais e tornar rastreável de onde vêm o total gasto, as cotas e os saldos. Patrocinadores e pessoas que pagam compras para o grupo podem ter crédito e receber reembolso se pagaram mais do que sua cota final.

## 3. Usuários e cenário

- Uma pessoa organizadora cadastra e administra o evento.
- Participantes podem comparecer em dias diferentes.
- Cada participante é cadastrado e rateado individualmente. Opcionalmente, um participante pode ter outro participante como responsável financeiro; ex.: Vitinho conta como uma pessoa, mas o pai Rodrigo responde pelo pagamento.
- Antes do evento, o organizador e pessoas que confirmaram ao menos um dia podem contribuir para formar caixa e pagar o sinal do local. Depois, participantes podem pagar diretamente compras de mercado, padaria etc.; esses pagamentos geram crédito para quem pagou.
- Há despesas gerais, como local e alimentação. Bebidas alcoólicas ficam fora do MVP.
- A planilha existente serve somente como referência. Ela reforça o cálculo por pessoa-dia e o registro de pagamentos e saldos.

## 4. Escopo do MVP

### 4.0 Configurações do evento

- Manter nome, duração em dias e organizador numa tela própria de configurações, separada do cadastro de participantes.
- Listar todos os eventos nessa tela; permitir selecionar e editar nome, duração e organizador em um pop-up.

### 4.1 Evento, participantes e responsável financeiro

- Criar/editar eventos com nome, período e moeda BRL.
- Cadastrar pessoas individualmente e registrar seus dias de participação.
- Exibir a lista de participantes como conteúdo principal; abrir formulários em pop-ups para incluir uma pessoa ou importar uma lista colada.
- Permitir editar o nome, a quantidade de dias e o responsável financeiro de cada participante. A lista pode ser mostrada na ordem de inclusão ou alfabeticamente; seletores e relatórios de responsáveis financeiros ficam em ordem alfabética.
- Ao cadastrar, Enter nos campos nome, dias ou responsável salva a pessoa e devolve o foco ao campo de nome.
- Ao excluir alguém responsável por outras pessoas, perguntar se deve excluir somente essa pessoa (removendo o vínculo financeiro dos demais) ou também todos os participantes vinculados. Bloquear a exclusão que apagaria histórico financeiro ou removeria o organizador sem substituição.
- Permitir selecionar um responsável financeiro entre as pessoas cadastradas para cada participante; sem seleção, a própria pessoa é responsável.
- Uma pessoa que já tenha responsável financeiro não pode ser escolhida como responsável de outra pessoa.
- Consolidar obrigações e créditos sob o responsável financeiro indicado, preservando a visualização individual das cotas.
- Facilitar o cadastro da lista de convidados com nome e quantidade de dias; gerar texto de lista para compartilhar.

### 4.2 Despesas

- Registrar valor, data do pagamento, descrição, fornecedor/estabelecimento, categoria, pagador e observações opcionais.
- Criar e editar lançamentos em pop-up, mantendo a lista de despesas visível na tela.
- Categorias gerais são rateadas por pessoa-dia.
- Cada lançamento tem um único critério de rateio no MVP. Compras mistas podem ser divididas em linhas/despesas distintas.
- Exibir totais por fornecedor, categoria e evento.

### 4.3 Caixa, contribuições e pagamentos

- Registrar contribuição recebida de uma pessoa para o caixa comum, com data, valor e observação; exemplo: arrecadação para o sinal da casa. A contribuição tem tela própria acessível pelo menu interno de Caixa.
- Registrar saída do caixa para pagar o fornecedor. A contribuição é entrada de caixa/crédito de quem contribuiu; a saída registra o custo da despesa. O custo entra uma única vez no rateio.
- Registrar despesas pagas diretamente por uma pessoa ao fornecedor. O valor é despesa do evento e gera crédito para quem pagou.
- Registrar pagamentos de acerto entre pessoas, sem contabilizá-los como nova despesa.
- Manter histórico de parcelas, contribuições, despesas e acertos, e exibir saldo do caixa.

### 4.4 Rateio e relatório

- Calcular cada cota geral proporcionalmente aos dias de participação.
- Arredondar em centavos e reconciliar o rateio para a soma das cotas corresponder exatamente ao total rateado.
- Apresentar despesas por fornecedor/categoria, cotas por participante, valores já pagos/contribuídos e saldos individuais.
- Consolidar saldo pelo responsável financeiro quando aplicável, com detalhes de quais integrantes compõem o saldo.
- Oferecer três visões/estratégias de acerto: somente listar saldos; sugerir transferências entre devedores e credores minimizando a quantidade de transferências; ou eleger o organizador como centralizador, arrecadando de quem deve e pagando quem tem crédito.
- Não executar transferências financeiras; apenas apresentar instruções/valores.

### 4.5 WhatsApp

- Gerar mensagens com texto pré-preenchido para lista de convidados/convite, notificações de despesas e relatório de rateio. Cada despesa compartilhada usa o formato `- data: valor (pessoa) - descrição;`.
- Abrir o link `wa.me` correspondente para revisão e envio pelo usuário no WhatsApp.
- Não enviar mensagens automaticamente. Permitir copiar o texto quando o link não puder ser aberto.

### 4.6 Offline, armazenamento e portabilidade

- PWA instalável, com telas e recursos essenciais disponíveis offline após carregamento inicial.
- Persistência local no IndexedDB; sem conta, backend ou sincronização no MVP.
- Exportar dados em JSON versionado.
- Importar JSON validado com duas opções: substituir dados existentes ou mesclar eventos. Mostrar prévia e confirmar resultado antes de gravar; não sobrescrever silenciosamente em caso de JSON inválido/incompatível.
- Avisar que os dados ficam no navegador/dispositivo e que exportar JSON é necessário para backup e transferência.

## 5. Regras de negócio propostas

1. Uma pessoa-dia é uma unidade de participação. A cota de cada despesa geral é proporcional aos dias de presença.
2. Pessoas são sempre entidades individuais no rateio; o responsável financeiro indicado serve para consolidar cobranças e créditos.
3. A relação de responsabilidade tem somente um nível: participantes com responsável financeiro próprio não podem responder por outras pessoas.
4. Pagamento direto ao fornecedor compõe o total gasto e gera crédito para quem pagou.
5. Contribuição para o caixa não é despesa: aumenta o saldo do caixa e gera crédito para quem contribuiu. Pagamento do fornecedor a partir do caixa registra a despesa e reduz o caixa.
6. Transferência de acerto entre participantes não altera o total de despesas do evento.
7. O saldo financeiro de um participante/responsável é o crédito por despesas pagas diretamente e contribuições ao caixa, menos as cotas devidas pelas pessoas sob sua responsabilidade, ajustado por acertos realizados.
8. Saldos credores recebem reembolso; saldos devedores precisam pagar. O plano de acerto não executa pagamentos.
9. Usar centavos inteiros para os cálculos monetários.
10. Impedir divisão por zero e sinalizar despesas sem participantes elegíveis.

## 6. Fluxo principal

1. Criar evento e definir período/dias.
2. Cadastrar pessoas, indicar responsáveis financeiros e registrar dias de participação.
3. Registrar contribuições ao caixa e/ou despesas, identificando pagador e fornecedor.
4. Registrar despesas de compras feitas diretamente por participantes e pagamentos/acertos recebidos.
5. Conferir relatório, cotas e saldos e escolher a estratégia de acerto.
6. Gerar texto/link de WhatsApp para lista, despesa ou rateio e enviar manualmente.
7. Exportar JSON de backup e consultar relatório mesmo offline.

## 7. Requisitos não funcionais

- Interface responsiva em português do Brasil, com valores em R$.
- Cada tela principal deve ter uma rota Blazor própria e compartilhável, preservando o evento selecionado no link.
- Operação local/offline após primeiro carregamento e instalação da PWA.
- Persistência transacional IndexedDB e validação antes de alterações/importação.
- Importação resiliente a JSON inválido/incompatível, sem apagar dados existentes sem escolha explícita.
- Acessibilidade básica: navegação por teclado, rótulos e erros claros.

## 8. Backlog (fora do MVP)

- Rateio de bebidas alcoólicas por pessoa-dia somente entre consumidores.
- Importação/migração automática da planilha XLSX (serve somente de referência; JSON é o formato de portabilidade do MVP).
- Sincronização entre dispositivos, colaboração simultânea, autenticação e servidor.
- Integrações bancárias, pagamentos reais e envio automático de cobranças/mensagens.
- Anexar fotos/recibos, salvo priorização posterior.

## 9. Critérios de aceite

- É possível criar evento, cadastrar pessoas individualmente, indicar responsáveis financeiros e registrar dias de presença; cotas refletem pessoa-dia.
- Pessoas que já têm responsável financeiro não aparecem como opção para assumir outras pessoas.
- É possível corrigir nome, dias e responsável financeiro de uma pessoa já cadastrada.
- A lista de pessoas e a lista de despesas são as telas principais de seus menus; os formulários de inclusão em lote, cadastro individual e lançamento/edição de despesa abrem em pop-ups.
- Nome, duração e organizador do evento são configurados numa tela separada da lista de pessoas.
- Configurações lista todos os eventos e abre seus dados editáveis num pop-up.
- Resumo, Pessoas, Despesas, Caixa, Configurações e Importar/exportar têm rotas próprias, e a rota inclui o evento selecionado.
- O saldo consolidado do responsável inclui cotas/créditos das pessoas atribuídas e permite consultar os valores individuais.
- Contribuições ao caixa e pagamento posterior ao local podem ser registrados e reconciliados sem duplicar o gasto.
- Despesas pagas diretamente por participantes aparecem uma vez no total e geram o crédito correto ao pagador.
- Transferências/acertos não alteram o total de despesas.
- Relatório rastreia despesas, cotas, pagamentos e saldos por fornecedor/categoria e participante.
- É possível escolher saldos individuais, transferências minimizadas ou organizador centralizador.
- Mensagens de lista, despesas e rateio abrem texto pré-preenchido via `wa.me` para o usuário revisar e enviar.
- Importar JSON permite pré-visualizar e escolher mesclar ou substituir; exportar/reimportar preserva dados e relações.
- Após carregamento inicial, telas e dados essenciais ficam disponíveis offline em navegador compatível.

## 10. Decisões respondidas e ponto restante

1. **Responsável financeiro:** cada pessoa é cadastrada separadamente. Uma pessoa pode ser indicada como responsável financeiro de outra somente se não tiver responsável próprio; adolescentes contam normalmente no rateio, mas seus pagamentos podem ficar com o responsável indicado.
2. **Bebidas:** regra desejada para futuro é por pessoa-dia apenas entre consumidores; registrar no backlog e não incluir no MVP.
3. **Adiantamentos:** usar tanto pagamentos diretos de despesas quanto contribuições ao caixa. Sinal do local é arrecadado de organizador/confirmados e depois pago ao fornecedor.
4. **Importação JSON:** oferecer mesclar ou substituir com prévia.
5. **Acerto:** listar saldos e permitir escolha entre minimizar transferências ou centralizar no organizador.
6. **Planilha anterior:** somente referência; sem migração.
7. **WhatsApp:** integrar por links `wa.me` para lista/convidados, notificações de despesas e relatório de rateio; envio é ação manual do usuário.
8. **Dias de participação:** registrar somente a quantidade de dias por pessoa.

## 11. Decisões técnicas propostas

- Blazor WebAssembly publicado como arquivos estáticos, com service worker/PWA.
- Publicação automatizada no GitHub Pages por GitHub Actions, com suporte à base de projeto e fallback para as rotas SPA.
- IndexedDB encapsulado por serviço de persistência no cliente.
- Modelo de dados versionado para IndexedDB e JSON.
- Camada de domínio independente da UI para cota, arredondamento, caixa, saldos e consolidação por responsável financeiro.
- Relatórios e links de WhatsApp gerados localmente a partir dos dados persistidos.
