# PRD — Plataforma SaaS Multi-Loja "Direct-to-WhatsApp"

**Versão:** 2.0 (reposicionamento de app único para plataforma multi-tenant)
**Data:** 2026-12-14
**Documento anterior:** PRD 1.x (app único "Mantos do Futebol")

---

## 0. RESUMO EXECUTIVO

O produto deixa de ser **um** e-commerce para **um** lojista e passa a ser uma **plataforma SaaS** onde qualquer lojista cria a própria loja online, cadastra catálogo e recebe pedidos via WhatsApp, pagando uma **mensalidade**. A plataforma **nunca processa o pagamento das vendas das lojas** — ela organiza catálogo, carrinho e a intenção de compra, que é fechada por fora (Pix/combinação no WhatsApp). O único fluxo financeiro que a plataforma processa é a **própria assinatura** dos lojistas (via Asaas).

**Público-alvo:** qualquer lojista pequeno/médio que hoje vende por WhatsApp/Instagram, independente de segmento. O exemplo de camisas de futebol que originou o código é apenas um caso de uso — a plataforma é de propósito geral.

**Tese de mercado:** com a chegada gradual do split payment e da formalização automática da arrecadação no varejo (2027 em diante, expandindo até 2033), um canal direto, ágil e de baixa fricção — catálogo + Pix + negociação humana no WhatsApp — permanece atraente para o pequeno lojista. A plataforma vende **agilidade, autonomia e zero taxa de gateway sobre as vendas**, não evasão fiscal (a responsabilidade tributária e de emissão de nota é sempre do lojista).

**O que se reaproveita do app atual:** praticamente todo o "miolo" de uma loja (catálogo, estoque, carrinho, checkout `wa.me`, pedidos, CRM, categorias, banner, romaneio PDF, alerta de estoque). O app atual vira o **template de uma loja** dentro da plataforma.

**O que é novo:** multi-tenancy (isolamento por `tenant_id`), roteamento por subdomínio, onboarding self-service, módulo de assinatura/billing, um terceiro papel (Super-admin da plataforma), branding por loja e storage de imagens em object storage.

---

## 1. CONTEXTO & PROBLEMA

Pequenos lojistas de **qualquer segmento** (moda, calçados, suplementos, cosméticos, alimentos, acessórios, artigos esportivos, etc.) não têm plataforma própria para receber pedidos de forma organizada. O produto é genérico por design — nada nele é específico de um ramo. O processo hoje é manual (fotos soltas no WhatsApp, preço e disponibilidade caso a caso), resultando em:
- Sem controle de produtos vendidos e estoque.
- Lentidão para fechar vendas.
- Sem base estruturada de clientes/leads.
- Sem vitrine organizada.

Hoje existe uma solução que resolve isso — mas é **única, feita sob medida para um lojista**. Para atender outro lojista seria preciso duplicar e reconfigurar o sistema inteiro, o que não escala. Além disso, o avanço da formalização fiscal automática (split payment) aumenta a procura por canais de venda diretos e de baixa fricção.

**Problema a resolver:** entregar essa mesma solução como um **produto replicável e autoatendível**, em que o lojista se cadastra, monta a loja em minutos e paga por mês, sem desenvolvimento sob medida e sem a plataforma assumir risco financeiro das vendas.

---

## 2. SOLUÇÃO PROPOSTA

Plataforma SaaS multi-tenant com três camadas de valor:

1. **Storefront por loja (cliente final):** cada loja tem sua vitrine própria em um subdomínio (`minhaloja.plataforma.com.br`), com catálogo dinâmico, carrinho e checkout que gera um deep link de WhatsApp. O pagamento acontece fora do sistema.

2. **Painel do lojista (tenant):** backoffice isolado por loja — CRUD de catálogo, estoque, categorias, banners, gestão de pedidos, CRM, dashboard, romaneio PDF, branding e configurações (número de WhatsApp, limites).

3. **Painel da plataforma (super-admin):** gestão de todas as lojas, planos, assinaturas (Asaas), suspensão/reativação por inadimplência, moderação/abuso e métricas globais de negócio (MRR, churn, lojas ativas).

---

## 3. PERSONAS

### 3.1 Super-admin (Dono da Plataforma) — **NOVO**
Você/sua equipe. Gerencia o catálogo de lojas, planos e preços, acompanha cobrança e inadimplência, suspende/reativa lojas, modera abuso (lojas ilícitas, violação de marca) e lê métricas de SaaS (MRR, churn, conversão de trial).

### 3.2 Lojista (Admin da Loja / Tenant)
O dono do negócio. Cria a loja no onboarding, alimenta catálogo/fotos/preços/estoque, define branding (logo, nome, cor, número de WhatsApp), gerencia pedidos (Pendente → Concluído/Cancelado/Expirado), usa CRM para remarketing e lê o dashboard da própria loja. **Não enxerga dados de nenhuma outra loja.**

### 3.3 Cliente (Comprador / Torcedor)
Consumidor final de uma loja específica. Navega pela vitrine daquela loja, monta o carrinho, identifica-se com nome + CPF/CNPJ + telefone + endereço, engatilha a criação do pedido e é redirecionado ao WhatsApp do lojista. Consulta "Meus Pedidos" **dentro daquela loja**.

---

## 4. REQUISITOS FUNCIONAIS

### 4.1 Plataforma (Super-admin)

**Gestão de Lojas (Tenants)**
- Listagem de todas as lojas com status (trial, ativa, inadimplente, suspensa, cancelada), plano, data de criação, MRR.
- Ver detalhes de uma loja, suspender/reativar manualmente, forçar cancelamento.
- Impersonar (login assistido) uma loja para suporte — com registro de auditoria.

**Gestão de Planos**
- CRUD de planos (nome, preço mensal, limites: nº de produtos, nº de banners, categorias on/off, CRM on/off, domínio próprio on/off, nº de atendentes).
- Ativar/desativar planos sem quebrar assinaturas existentes.

**Billing & Assinaturas (ver 4.3)**
- Painel de cobranças, inadimplência, histórico de pagamentos (dados vindos do Asaas via webhook).

**Moderação & Abuso (ver 4.6)**
- Fila de denúncias com triagem por severidade (categorias críticas — drogas/armas — no topo).
- Auto-flag por volume de denúncias; **suspensão é sempre decisão humana** (salvo ilegalidade gritante).
- Sinalizar/suspender loja por conteúdo ilícito ou violação de marca (notice-and-takedown).
- Gestão da denylist de palavras-chave proibidas.
- Moderação de avaliações (ocultar review com PII/difamação/abuso).

**Métricas Globais (SaaS Analytics)**
- MRR, nº de lojas ativas, churn mensal, conversão de trial → pago, ticket médio por plano.

### 4.2 Onboarding Self-Service (criação de loja)

- Cadastro do lojista: e-mail + senha (hash BCrypt), nome, CPF/CNPJ do responsável, telefone.
- Escolha do **subdomínio** (slug único, validado: minúsculas, sem acento, `a-z0-9-`, reservados bloqueados: `www`, `admin`, `api`, `app`, etc.).
- Escolha do plano + início do **trial** (ex. 7–14 dias) ou cadastro de pagamento imediato.
- Configuração mínima guiada: nome da loja, logo, cor primária, número de WhatsApp de destino.
- Loja provisionada e no ar ao final (subdomínio resolvendo).

### 4.3 Billing / Assinatura (via Asaas) — **NOVO**

- Integração com Asaas para **cobrança recorrente** (Pix, boleto, cartão).
- Estados da assinatura: `TRIALING` → `ACTIVE` → `PAST_DUE` (falha de pagamento) → `SUSPENDED` → `CANCELLED`.
- **Webhook** do Asaas atualiza o estado da assinatura (pagamento confirmado, falhou, estornado).
- **Suspensão automática**: loja em `SUSPENDED` sai do ar para o público (storefront exibe "loja temporariamente indisponível"); painel do lojista fica em modo leitura + CTA de regularização.
- **Dunning**: régua de avisos (e-mail) em D+1, D+3, D+7 após falha, antes de suspender.
- Upgrade/downgrade de plano com proration (ou troca no próximo ciclo — decisão de produto).
- Autoatendimento: lojista atualiza forma de pagamento e vê faturas.

### 4.4 Módulo do Lojista (Painel da Loja — tenant-scoped)

Tudo abaixo é **estritamente isolado por `tenant_id`**.

**Branding da Loja — NOVO**
- Logo (upload), nome da loja, cor primária. Tema-padrão aplicado quando não configurado.
- Número de WhatsApp de destino dos pedidos (sem necessidade de deploy).

**Catálogo (CRUD de Produtos)**
- Criar/Ler/Atualizar/Deletar (ou inativar) produtos.
- Upload de imagens (object storage, prefixo por tenant). Validação: JPG/PNG/WEBP, máx. 5MB.
- Toggle Ativo/Inativo.
- Controle de estoque numérico (`stock_quantity`), decrementado na criação do pedido e restaurado em cancelamento/expiração.
- Alerta de baixo estoque (limite por produto ou global configurável).
- **Categorias:** cada produto pertence a uma categoria (opcional). Criar categoria no próprio formulário do produto; tela dedicada para renomear/inativar. Categoria com produtos vinculados não pode ser excluída, só inativada.
- **Limite de produtos conforme o plano** (gating).

**Banners da Home**
- CRUD de banners com upload de imagem, título (texto alternativo), ordem, link opcional, toggle ativo/inativo.
- Alterações valem imediatamente. **Limite de banners conforme o plano.**

**Gestão de Pedidos**
- Data table de pedidos da loja, ordenada por `created_at DESC`.
- Workflow manual: `PENDING` → `COMPLETED` ou `CANCELLED`; expiração automática para `EXPIRED`.
- **Romaneio de separação (PDF):** `GET /api/orders/{id}/document` com itens, quantidades, cliente (CPF/CNPJ + telefone + endereço) e caixas de conferência.

**Dashboard (da própria loja)**
- Métricas do mês corrente; ranking de produtos mais vendidos (volume e faturamento) a partir de pedidos concluídos.

**CRM**
- Base de clientes da loja (nome, telefone) com atalhos `wa.me/` por linha para remarketing. **Gating por plano.**

**Configurações**
- Número de WhatsApp, limite de horas para expiração de pedidos, limite padrão de baixo estoque.

### 4.5 Módulo do Cliente (Storefront — por subdomínio)

**Identificação sem senha**
- Cliente se identifica com **nome + CPF/CNPJ + telefone + endereço** no checkout (sem cadastro/senha).
- CPF/CNPJ validado por dígitos verificadores; é o identificador persistente do cliente **dentro daquela loja** (mantém CRM e "Meus Pedidos").
- Sem OTP nesta fase (trade-off aceito; ver Open Items).
- JWT emitido na identificação, usado em `/api/orders` e `/api/orders/mine`.

**Vitrine e Catálogo**
- Lista apenas produtos `is_active = true` **da loja do subdomínio**.
- Imagem, título, descrição curta, preço formatado, indicador de estoque.
- Estoque zerado = sinalizado como indisponível (não some, mas não entra no carrinho).
- **Banner rotativo** (carrossel, autoplay pausável, indicadores, link opcional; some se não houver banner ativo).
- **Filtro por categoria** (chips; "Todas" como padrão; barra omitida se só houver uma categoria ativa).

**Carrinho**
- Estado no front-end (adicionar/remover/alterar quantidade).
- Validação de quantidade contra estoque.
- Cálculo dinâmico do total.

**Checkout + Deep Link WhatsApp**
- POST cria o pedido (`PENDING`), decrementa estoque reservado, vincula itens.
- Payload URL-encoded para `https://wa.me/{numero_loja}?text={mensagem}` com nome do cliente, ID do pedido, itens (qtd + preço), total e endereço.
- Redirecionamento automático + reset do carrinho.
- Expiração automática de `PENDING` não confirmados após intervalo configurável (libera estoque).

**Meus Pedidos**
- Histórico do cliente **naquela loja** (status + itens).

**Avaliar a loja**
- Em um pedido **concluído** (`COMPLETED`), o cliente pode deixar nota 1–5 + comentário opcional (uma avaliação por pedido).
- Para evitar que o lojista fuja de nota ruim nunca concluindo o pedido, a avaliação também é liberada em pedidos `PENDING` há mais de X dias (configurável).

**Denunciar**
- Botão de denúncia em loja e em produto, **aberto ao público** (visitante não precisa estar identificado), com rate limiting + captcha.
- Motivos: produto ilícito (drogas/armas/etc.), falsificação/violação de marca, golpe/fraude, conteúdo impróprio, outro. Campo livre opcional + contato opcional do denunciante.

### 4.6 Confiança & Moderação (Trust & Safety) — **NOVO**

**Avaliações (storefront + painel do lojista)**
- Média e contagem de avaliações exibidas na vitrine da loja.
- Lojista pode **responder** publicamente a cada avaliação.
- Avaliação pode ser denunciada e ocultada por moderação.

**Denúncias (fila no super-admin)**
- Toda denúncia vira registro `Report` roteado para a fila de moderação da plataforma.
- Triagem por severidade; categorias críticas priorizadas.
- Auto-flag quando o volume de denúncias de um alvo cruza um limite — **sem auto-suspensão** (evita derrubada de loja honesta por concorrente).
- Ações do super-admin: avisar lojista, ocultar produto, suspender loja, banir — tudo com log de auditoria.

**Prevenção proativa**
- **Termos de Uso** proibindo ilícitos, aceitos no onboarding.
- **Verificação mínima do lojista** no cadastro (CNPJ/identidade) para rastreabilidade.
- **Denylist de palavras-chave:** ao criar/editar produto, título/descrição com termo proibido entram em **revisão automática** antes de publicar.
- Log de auditoria de publicação (quem, quando, IP) e processo documentado de notice-and-takedown.

---

## 5. ESCOPO DO MVP

**Plataforma**
- Onboarding self-service (criar conta + loja + subdomínio + branding mínimo).
- Assinatura recorrente via Asaas com estados e suspensão automática por inadimplência.
- Painel super-admin: lista de lojas, planos, suspender/reativar, métricas básicas (MRR, lojas ativas, churn).
- Isolamento multi-tenant (`tenant_id` + global query filter).
- Roteamento por subdomínio.

**Loja (reaproveitado do app atual, tenant-scoped)**
- Catálogo dinâmico (só ativos; estoque sinalizado).
- Carrinho + checkout `wa.me` + reset.
- Pedidos (`PENDING` → `COMPLETED`/`CANCELLED`/`EXPIRED`) com reserva/liberação de estoque.
- Identificação do cliente sem senha (CPF/CNPJ + telefone + endereço).
- "Meus Pedidos".
- CRUD de catálogo, estoque, alerta de baixo estoque.
- Categorias (uma por produto, criada no cadastro) + filtro na vitrine.
- Banner rotativo gerenciável.
- Romaneio PDF.
- Dashboard da loja + CRM.
- Branding por loja (logo, nome, cor primária, número de WhatsApp).
- Imagens em object storage com prefixo por tenant.

**Confiança & Moderação**
- Avaliação de loja por compra verificada (pedido concluído) + resposta do lojista.
- Denúncia pública (rate-limited) de loja/produto + fila de moderação no super-admin.
- Auto-flag por volume (sem auto-suspensão) + denylist de palavras-chave no cadastro de produto.
- Verificação mínima do lojista no onboarding + log de auditoria + processo de takedown.

**Fora do MVP (fases futuras)**
- Domínio próprio por loja (SSL automático).
- Grade de tamanhos (P/M/G/GG) com estoque por variante.
- Múltiplos atendentes/WhatsApp por loja.
- OTP/verificação do cliente (SMS/WhatsApp).
- Busca por texto no catálogo.
- Cálculo de frete.
- Agendamento de banners (início/fim).
- Temas visuais completos (fontes/layouts).
- App mobile nativo.
- Conformidade LGPD aprofundada e DPA formal (iniciar básico já — ver Segurança).

---

## 6. STACK TÉCNICA

### Front-end
- **React.js + Vite**, **Tailwind CSS**, **Zustand** (carrinho), **Axios**.
- **Multi-tenant no front:** resolução da loja pelo subdomínio; tema (logo/cor) carregado por configuração do tenant.
- Separar app público (storefront), painel do lojista e painel super-admin (pode ser mesmo build com rotas/guards diferentes, ou builds separados).

### Back-end
- **C# .NET 8 (Web API)**, arquitetura **N-Tier** (Controllers → Services → Repositories).
- **EF Core Code-First**.
- **Multi-tenancy:** middleware resolve `tenant_id` pelo subdomínio (ou claim do JWT no painel) e injeta no contexto da requisição; **global query filter** no EF Core garante que toda query de entidade tenant-scoped filtre por `tenant_id` automaticamente.
- **Auth JWT (Bearer):**
  - Cliente: sem senha (CPF/CNPJ + telefone), JWT com `tenant_id` e papel `customer`.
  - Lojista: e-mail + senha (BCrypt), JWT com `tenant_id` e papel `store_admin`.
  - Super-admin: e-mail + senha (BCrypt) + idealmente 2FA, papel `platform_admin` (sem `tenant_id` fixo).
- **Job de expiração:** worker agendado varre `PENDING` expirados por loja e libera estoque.
- **Integração Asaas:** criação de cliente/assinatura + consumo de webhooks de pagamento.

### Banco de Dados
- **PostgreSQL**. Modelo **shared schema + `tenant_id`** (uma base para todas as lojas).
- Banco de testes isolado para concorrência/E2E.

### Armazenamento de Arquivos
- **Object storage S3-compatível (Cloudflare R2 recomendado)**, chave com prefixo `tenant_{id}/products/...` e `tenant_{id}/banners/...`.
- Validação compartilhada: JPG/PNG/WEBP, máx. 5MB.
- Egress grátis (R2) reduz custo de banda das imagens.

### Infra (sai de "pendência" para obrigatório)
- Hospedagem de API + front + Postgres (VPS no início; DB gerenciado conforme crescer).
- Wildcard DNS (`*.plataforma.com.br`) + SSL curinga (Let's Encrypt).
- CDN (Cloudflare) na frente do storefront.
- Backups diários do Postgres + do bucket.
- Monitoramento (uptime, erros) e logs.

---

## 7. MODELO DE DADOS (EF Core)

**Entidades novas / alteradas para multi-tenant:**

- **Tenant / Store** — `id`, `slug` (subdomínio, único), `name`, `logo_path`, `primary_color`, `whatsapp_number`, `status` (trial/active/past_due/suspended/cancelled), `plan_id`, `created_at`, **`avg_rating`** e **`rating_count`** (agregados denormalizados), **`verification_status`** (do lojista).
- **PlatformAdmin** — `id`, `email`, `password_hash`, `is_2fa_enabled`. (Sem `tenant_id`.)
- **Plan** — `id`, `name`, `monthly_price`, `max_products`, `max_banners`, `crm_enabled`, `categories_enabled`, `custom_domain_enabled`, `max_agents`, `is_active`.
- **Subscription** — `id`, `tenant_id`, `plan_id`, `asaas_subscription_id`, `status`, `current_period_end`, `trial_ends_at`.
- **Payment** (espelho do Asaas) — `id`, `tenant_id`, `subscription_id`, `asaas_payment_id`, `amount`, `status`, `due_date`, `paid_at`.

**Entidades da loja (todas ganham `tenant_id` + global query filter):**

- **User (cliente)** — `id`, **`tenant_id`**, `cpf_cnpj` (dígitos, identificador do cliente **por loja** → índice único composto `(tenant_id, cpf_cnpj)`), `name`, `phone`. `email`/`password_hash` deixam de existir no cliente (migrados para `StoreAdmin`).
- **StoreAdmin (lojista)** — `id`, `tenant_id`, `email`, `password_hash`, role `store_admin`.
- **Product** — `id`, `tenant_id`, `name`, `description`, `price`, `image_path`, `is_active`, `stock_quantity`, `low_stock_threshold`, `category_id` (nullable).
- **Category** — `id`, `tenant_id`, `name`, `is_active`. Índice único `(tenant_id, name)`. Exclusão com produtos vinculados: `Restrict`; soft delete via `is_active`.
- **Order** — `id`, `tenant_id`, `user_id`, `status`, `total`, `address`, `created_at`.
- **OrderItem** — `id`, `tenant_id`, `order_id`, `product_id`, `quantity`, `unit_price` (preço congelado no momento do pedido).
- **Banner** — `id`, `tenant_id`, `title`, `image_path`, `link_url`, `display_order`, `is_active`.
- **StoreSettings** — `tenant_id`, `whatsapp_number`, `order_expiration_hours`, `low_stock_threshold_default`, `review_unlock_days` (dias para liberar avaliação de pedido ainda `PENDING`).

**Entidades de Confiança & Moderação (NOVO):**

- **StoreReview** — `id`, `tenant_id`, `user_id`, `order_id` (compra verificada), `rating` (1–5), `comment` (nullable), `store_reply` (nullable), `status` (visible/hidden/pending), `created_at`. Índice único `(order_id)` → uma avaliação por pedido.
- **Report** — `id`, `target_type` (store/product/review), `target_id`, `tenant_id` (loja alvo), `reporter_user_id` (nullable — denúncia pública), `reporter_contact` (nullable), `reason_category` (ilicito/falsificacao/golpe/impróprio/outro), `description` (nullable), `status` (open/reviewing/actioned/dismissed), `created_at`, `resolved_by`, `resolution`, `reporter_ip`.
- **ProhibitedKeyword** — `id`, `term`, `severity`, `is_active`. (Global, não tenant-scoped.)

**Relacionamentos:**
- 1:N Tenant → (Users, StoreAdmins, Products, Categories, Orders, Banners).
- 1:N User → Orders; 1:N Order → OrderItems; N:1 OrderItem → Product.
- 1:N Category → Products (`category_id` nullable, `Restrict`).
- 1:1 Tenant → Subscription; 1:N Subscription → Payments.

> **Regra de ouro:** nenhuma entidade tenant-scoped é consultada sem `tenant_id`. O global query filter do EF Core é a defesa primária; code review deve tratar qualquer `IgnoreQueryFilters()` como exceção justificada.

---

## 8. REGRAS DE NEGÓCIO

**Multi-tenancy & isolamento**
1. Toda requisição ao storefront resolve o tenant pelo subdomínio; se o slug não existir ou a loja estiver `suspended`/`cancelled`, o público vê página de indisponibilidade.
2. Todo token JWT de lojista/cliente carrega `tenant_id`; qualquer requisição cujo `tenant_id` do recurso ≠ `tenant_id` do token é rejeitada (403).
3. O super-admin é o único papel sem `tenant_id` fixo e com acesso cross-tenant, sempre auditado.

**Assinatura & ciclo de vida da loja**
4. Loja nasce em `TRIALING`; ao fim do trial sem pagamento confirmado → `PAST_DUE` → régua de dunning → `SUSPENDED`.
5. Loja `SUSPENDED`: storefront fora do ar; painel do lojista em leitura + regularização. Reativa ao confirmar pagamento (webhook Asaas).
6. Gating por plano é verificado no back-end em toda ação de criação (produto, banner, categoria, atendente) — o front apenas espelha.
7. Downgrade que viola limites do novo plano (ex.: mais produtos que o permitido) exige o lojista ajustar antes, ou mantém o excedente inativo.

**Catálogo & estoque**
8. Produto só aparece na vitrine se `is_active = true` **e** pertencer ao tenant.
9. `stock_quantity = 0` → indisponível para carrinho, mas visível.
10. Criação de pedido decrementa estoque de forma **atômica** (transação); concorrência não pode vender além do disponível.
11. Cancelamento/expiração restaura o estoque reservado.
12. Preço do item é congelado em `OrderItem.unit_price` no momento do pedido.

**Pedidos & WhatsApp**
13. Checkout cria pedido `PENDING` antes de redirecionar ao WhatsApp.
14. Pedido `PENDING` sem confirmação expira após `order_expiration_hours` (config por loja) → `EXPIRED` + libera estoque.
15. Transições válidas: `PENDING → COMPLETED`, `PENDING → CANCELLED`, `PENDING → EXPIRED`. Pedido em estado final é imutável.
16. A plataforma **não** registra nem concilia o pagamento da venda; status é manual (lojista) ou automático (expiração).

**Identificação do cliente**
17. CPF/CNPJ validado por dígitos verificadores; único **por loja** (`(tenant_id, cpf_cnpj)`). O mesmo CPF pode existir em lojas diferentes como clientes independentes.
18. Sem verificação (OTP) nesta fase; dado não é segredo — risco aceito e registrado.

**Imagens**
19. Toda imagem é gravada sob o prefixo do tenant; nenhum caminho é compartilhado entre lojas.

**Confiança & moderação**
20. Avaliação só é permitida por cliente com pedido na loja: `COMPLETED`, ou `PENDING` há mais de `review_unlock_days`. Uma avaliação por pedido.
21. Denúncia é pública e rate-limited (por IP/identidade); registra IP e, se houver, contato do denunciante.
22. Volume de denúncias de um alvo apenas **auto-sinaliza** para a fila de moderação; nenhuma suspensão é automática por denúncia (exceto ilegalidade gritante acionada por humano).
23. Produto cujo título/descrição casa com a denylist entra em `pending` (revisão) e não vai ao ar até liberação.
24. Toda ação de moderação (ocultar, suspender, banir, impersonar) é registrada em log de auditoria.
25. `avg_rating`/`rating_count` da loja são recalculados a cada avaliação criada/ocultada.

---

## 9. DESIGN / LINGUAGEM VISUAL

- **Mobile-first**, clean/minimalista, foco nas imagens e preços (herança do app atual).
- **Tema por loja (MVP):** `logo`, `nome`, `primary_color` (cor de ação/CTA). Demais tokens derivam de um tema-base.
- **Tema-base padrão:** a paleta "Herança Mediterrânea" do app atual (laranja `#FF7622` sobre azul `#181C2E`, off-white `#F8F9FA`) vira o **default** de uma loja nova — não mais regra fixa da aplicação.
- **Painel super-admin:** identidade própria da plataforma (neutra), separada do tema das lojas.
- Componentes já especificados no app atual (Product Card, Banner Carousel 16:9, Category Chips, FAB do carrinho) seguem válidos por loja.

---

## 10. SEGURANÇA (resumo — detalhe no Plano de Operação)

- Isolamento por `tenant_id` + global query filter (defesa primária contra vazamento entre lojas).
- JWT curto + refresh; senhas BCrypt; 2FA no super-admin.
- Validação de uploads (tipo + tamanho + verificação de conteúdo), nomes aleatórios, sem execução.
- Webhook Asaas validado por assinatura/segredo.
- Rate limiting em identificação de cliente e criação de pedido (anti-abuso).
- LGPD: a plataforma é **operadora**; cada lojista é **controlador**. Política de privacidade, termos de uso, e base para DPA.
- Moderação: termos proíbem conteúdo ilícito e violação de marca; processo de takedown e suspensão.

---

## 11. PROCESSO DE CONSTRUÇÃO (milestones sugeridos)

1. **Fundação multi-tenant:** `tenant_id` em todas as entidades, global query filter, middleware de subdomínio, seed de uma loja (migração do app atual).
2. **Loja tenant-scoped:** portar catálogo, carrinho, pedidos, checkout WhatsApp, "Meus Pedidos" para o modelo isolado.
3. **Painel do lojista:** CRUD completo + categorias + banners + romaneio + dashboard + CRM + branding.
4. **Onboarding self-service:** criar conta/loja/subdomínio/branding.
5. **Billing Asaas:** assinatura, webhooks, estados, suspensão automática, dunning.
6. **Painel super-admin:** lojas, planos, moderação, métricas.
7. **Infra de produção:** wildcard DNS/SSL, storage R2, backups, monitoramento.
8. **Hardening & testes:** unitários (lógica crítica), concorrência de estoque, E2E (Playwright: cliente + lojista + super-admin + isolamento entre tenants + mobile), rate limiting.

Cada milestone é um incremento entregável e testável antes de avançar.

---

## 12. OPEN ITEMS (fases futuras)

- Domínio próprio por loja com SSL automático (ACME on-demand).
- Grade de tamanhos com estoque por variante (remodela Product/OrderItem e o decremento atômico).
- OTP/verificação do cliente (SMS/WhatsApp).
- Busca por texto; cálculo de frete; agendamento de banners.
- Múltiplos atendentes/WhatsApp por loja.
- Temas visuais completos.
- Provedor de e-mail transacional de produção (dunning, recuperação de senha).
- Conformidade LGPD aprofundada + DPA formal com lojistas.
- Limite prático de tamanho da URL do WhatsApp para carrinhos grandes.
- App mobile nativo / PWA instalável.
