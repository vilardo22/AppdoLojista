# Planner do Projeto — Plataforma SaaS Multi-Loja

**Data:** 2026-12-14
**Documentos base:** `PRD.md` v2.0 + `Plano-de-Negocio-e-Operacao.md`

> Como usar: as fases são sequenciais no **track de produto** (cada uma é um incremento entregável e testável, como no PRD §11). Os tracks **Jurídico**, **Marketing** e **Operação** rodam **em paralelo** e têm seu próprio cronograma mais abaixo. As estimativas em semanas assumem 1 dev focado; ajuste à sua realidade. `[ ]` = tarefa; o que estiver marcado como **(bloqueia X)** é caminho crítico.

---

## 1. VISÃO GERAL DOS TRACKS

| Track | O que cobre | Quando roda |
|---|---|---|
| **A. Produto/Código** | Backend .NET, frontend React, multi-tenancy, billing, trust & safety | Fases 0→8, sequencial |
| **B. Infra/DevOps** | Hospedagem, DNS/SSL, storage, CI/CD, backups, monitoramento | Começa na Fase 0, intensifica na 6 |
| **C. Jurídico/LGPD** | Termos, privacidade, DPA, takedown, parecer | Paralelo, fecha antes do lançamento |
| **D. Trust & Safety** | Avaliações, denúncias, moderação, denylist | Fase 5 (código) + processo contínuo |
| **E. Marketing/GTM** | Nicho, conteúdo, aquisição, lançamento | Paralelo, ramp a partir da Fase 3 |
| **F. Operação/Suporte** | Onboarding assistido, suporte, playbooks | Começa no piloto (Fase 7) |

---

## 2. FASE 0 — PREPARAÇÃO (Semana 0–1)

**Decisões de negócio (bloqueia tudo)**
- [ ] Fechar preços finais dos 3 planos + duração do trial.
- [ ] Escolher a **1ª onda de segmento** para aquisição (produto é geral; a cunha é só de marketing) e os 10 lojistas-alvo do piloto.
- [ ] Definir nome/marca da plataforma + comprar domínio.

**Contas e ferramentas**
- [ ] Criar conta **Asaas** e estudar API de assinatura + webhooks. **(bloqueia Fase 4)**
- [ ] Criar conta **Cloudflare** (DNS, CDN, R2). **(bloqueia Fase 2 e 6)**
- [ ] Provisionar **VPS** inicial + repositório Git + gestor de segredos.
- [ ] Conta de e-mail transacional (Brevo/Resend) — sandbox por ora.

**Setup de engenharia**
- [ ] Esqueleto do repositório (.NET 8 Web API N-Tier + React/Vite + Tailwind).
- [ ] Postgres local + banco de teste isolado.
- [ ] CI básico (build + testes a cada push).
- [ ] Padrões de código, branch strategy, convenção de commits.

**Entregável:** ambiente de dev rodando "hello world" do front consumindo a API; contas criadas.

---

## 3. FASE 1 — FUNDAÇÃO MULTI-TENANT (Semana 1–3) — **CAMINHO CRÍTICO**

- [ ] Modelar entidades base com `tenant_id` + migrations Code-First (EF Core).
- [ ] Implementar **global query filter** por `tenant_id`. **(base de segurança — bloqueia tudo)**
- [ ] Middleware que resolve o tenant pelo **subdomínio** e injeta no contexto da request.
- [ ] Resolução de tenant por **claim do JWT** nas rotas autenticadas.
- [ ] Seed/migração do app atual como a "loja piloto" dentro do modelo.
- [ ] Testes de isolamento: loja A nunca lê/escreve dado da loja B. **(obrigatório antes de avançar)**

**Entregável:** API multi-tenant com uma loja migrada, isolamento provado por teste.

---

## 4. FASE 2 — LOJA TENANT-SCOPED (Semana 3–6)

**Backend**
- [ ] Catálogo (produtos ativos, estoque, indicador de baixo estoque) por tenant.
- [ ] Carrinho → criação de pedido `PENDING` com **decremento atômico de estoque** (transação). **(ponto sensível de concorrência)**
- [ ] Geração do payload `wa.me` (URL-encode) e endpoint de pedido.
- [ ] Identificação do cliente sem senha (CPF/CNPJ + telefone + endereço), validação de dígitos, JWT de cliente.
- [ ] "Meus Pedidos" por cliente/loja.
- [ ] Job de expiração de `PENDING` → `EXPIRED` + libera estoque.
- [ ] Upload de imagem para **R2** com prefixo por tenant. **(depende de Fase 0 Cloudflare)**

**Frontend (storefront)**
- [ ] Vitrine mobile-first (resolve loja pelo subdomínio), carrinho (Zustand), checkout + redirect + reset.
- [ ] Filtro por categoria (chips) e banner rotativo.
- [ ] Tela de identificação + "Meus Pedidos".
- [ ] Tema por loja (logo, nome, cor primária) via config do tenant.

**Entregável:** uma loja completa funcionando ponta a ponta (navegar → carrinho → pedido → WhatsApp).

---

## 5. FASE 3 — PAINEL DO LOJISTA (Semana 6–9)

- [ ] Auth do lojista (e-mail + senha BCrypt, recuperação de senha).
- [ ] CRUD de produtos + upload + toggle ativo/inativo + estoque + alerta de baixo estoque.
- [ ] Categorias (criar no cadastro do produto + tela de gestão; `Restrict` + soft delete).
- [ ] CRUD de banners.
- [ ] Gestão de pedidos (data table + transições de status) + **romaneio PDF**.
- [ ] Dashboard da loja (mês corrente, ranking de mais vendidos).
- [ ] CRM (lista de clientes + atalho `wa.me`).
- [ ] Configurações (WhatsApp, horas de expiração, limite de estoque) + branding.

**Entregável:** lojista autônomo para operar a própria loja. **(a partir daqui o Track E/Marketing pode começar a captar beta.)**

---

## 6. FASE 4 — ONBOARDING + BILLING ASAAS (Semana 9–12) — **CAMINHO CRÍTICO**

**Onboarding self-service**
- [ ] Cadastro do lojista + escolha de subdomínio (validação + reservados bloqueados).
- [ ] Setup guiado (nome, logo, cor, WhatsApp) → loja no ar ao fim.
- [ ] Início de trial.

**Billing (Asaas)**
- [ ] Criar cliente + assinatura no Asaas; escolha de plano.
- [ ] **Webhook** de pagamento (validar assinatura/segredo + idempotência). **(ponto sensível de segurança)**
- [ ] Máquina de estados: `TRIALING → ACTIVE → PAST_DUE → SUSPENDED → CANCELLED`.
- [ ] **Suspensão automática** da loja (storefront fora do ar + painel em leitura).
- [ ] Régua de dunning (e-mails D+1/D+3/D+7).
- [ ] Gating de recursos por plano verificado no backend.
- [ ] Autoatendimento: trocar forma de pagamento, ver faturas.

**Entregável:** fluxo completo "visitante vira loja paga" sem intervenção manual.

---

## 7. FASE 5 — SUPER-ADMIN + TRUST & SAFETY (Semana 12–15)

**Super-admin**
- [ ] Auth do super-admin + **2FA**.
- [ ] Lista de lojas (status, plano, MRR) + detalhe + suspender/reativar/cancelar.
- [ ] CRUD de planos.
- [ ] Impersonação com log de auditoria.
- [ ] Métricas globais (MRR, lojas ativas, churn, conversão de trial).

**Trust & Safety (PRD §4.6)**
- [ ] Avaliações (compra verificada + resposta do lojista + agregados de nota).
- [ ] Denúncia pública rate-limited + captcha → fila de moderação.
- [ ] Triagem por severidade + auto-flag por volume (sem auto-suspensão).
- [ ] Denylist de palavras-chave (produto suspeito entra em revisão).
- [ ] Ações de moderação + log de auditoria.

**Entregável:** você consegue operar, cobrar, medir e moderar a plataforma inteira.

---

## 8. FASE 6 — INFRA DE PRODUÇÃO + HARDENING (Semana 15–17) — **CAMINHO CRÍTICO**

**Infra**
- [ ] Wildcard DNS (`*.dominio.com.br`) + **SSL curinga** (Let's Encrypt). **(bloqueia subdomínios em prod)**
- [ ] CDN na frente do storefront.
- [ ] Deploy de produção (API + front + Postgres; DB gerenciado se necessário).
- [ ] CI/CD completo (deploy automatizado).
- [ ] **Backups diários** (Postgres + bucket) com teste de restauração.
- [ ] Monitoramento (uptime, erros, alertas) + logs centralizados.
- [ ] Segredos fora do código.

**Hardening & testes**
- [ ] Rate limiting (identificação de cliente, criação de pedido, denúncia).
- [ ] Testes unitários da lógica crítica (estoque, expiração, gating).
- [ ] Testes de concorrência de estoque (banco de teste isolado).
- [ ] E2E (Playwright): cliente + lojista + super-admin + **isolamento entre tenants** + mobile.
- [ ] Revisão de segurança (uploads, webhook, JWT, query filters).

**Entregável:** ambiente de produção estável, testado e monitorado.

---

## 9. FASE 7 — BETA FECHADO / PILOTO (Semana 17–21)

- [ ] Onboard assistido dos 10 lojistas da 1ª onda de segmento (você monta a 1ª loja junto).
- [ ] Cobrança pode ser manual/simbólica no piloto para validar preço.
- [ ] Coletar feedback estruturado (ativação, fricção, pedidos recebidos).
- [ ] Medir o "aha moment" (1º pedido via WhatsApp) e otimizar o caminho até ele.
- [ ] Ajustar preço/planos conforme disposição a pagar observada.
- [ ] Corrigir bugs e lacunas de UX.

**Entregável:** 5–10 lojas reais operando, preço validado, backlog de ajustes priorizado.

---

## 10. FASE 8 — LANÇAMENTO PÚBLICO (Semana 21+)

- [ ] Billing automático ligado para todos.
- [ ] Landing page de aquisição no ar (track E).
- [ ] Programa de indicação ativo.
- [ ] Suporte e playbooks prontos (track F).
- [ ] Jurídico fechado (track C).
- [ ] Acompanhar métricas e iterar.

---

## 11. TRACK C — JURÍDICO / LGPD (paralelo; fechar antes da Fase 8)

- [ ] **Termos de Uso** (proibição de ilícitos/falsificação, regras de suspensão) — aceitos no onboarding.
- [ ] **Política de Privacidade** (coleta de CPF/CNPJ, telefone, endereço; base legal; direitos do titular).
- [ ] Definir papéis LGPD: plataforma = **operadora**, lojista = **controlador**.
- [ ] **DPA** (contrato de tratamento) com os lojistas.
- [ ] Processo documentado de **notice-and-takedown**.
- [ ] Fluxo de exclusão de dados a pedido do titular.
- [ ] **Parecer de advogado** sobre obrigações de remoção (Marco Civil + decisões do STF) e sobre o risco de marca/falsificação no nicho. **(não pular antes de produção)**

---

## 12. TRACK E — MARKETING & GTM (paralelo; ramp a partir da Fase 3)

### 12.1 Fundação (durante a Fase 3–4)
- [ ] Definir proposta de valor da 1ª onda ("sua loja de [segmento] pronta para vender no WhatsApp") — produto geral, mensagem focada.
- [ ] Identidade visual da plataforma + landing page (lista de espera no início).
- [ ] Perfis sociais (Instagram/TikTok) voltados à 1ª onda.
- [ ] Material de prova: montar 1–2 lojas-demo bonitas para mostrar.

### 12.2 Pré-lançamento (durante a Fase 5–7)
- [ ] Conteúdo curto recorrente ("monte sua loja em 5 min", "receba pedido no WhatsApp").
- [ ] Abordagem direta (outbound) aos 10 lojistas-alvo do piloto.
- [ ] Parcerias com distribuidores/fornecedores do nicho (eles indicam revendedores).
- [ ] Entrar em grupos de lojistas (WhatsApp/Telegram/Facebook).
- [ ] Coletar depoimentos dos pilotos.

### 12.3 Lançamento (Fase 8)
- [ ] Landing de conversão (trial) no ar + SEO por nicho.
- [ ] **Programa de indicação** (ex. 1 mês grátis por indicação convertida).
- [ ] Campanha de lançamento (orgânico + depoimentos dos pilotos).
- [ ] Onboarding em minutos como argumento central.

### 12.4 Pós-lançamento (contínuo)
- [ ] Tráfego pago **só depois** de conhecer CAC e conversão do trial.
- [ ] E-mails de valor + relatório mensal "você recebeu X pedidos".
- [ ] Abrir as próximas ondas de segmento (moda, suplementos, alimentos, acessórios...), sem fechar a porta para quem chegar de qualquer ramo.
- [ ] Acompanhar funil: visitante → trial → pago → retido.

---

## 13. TRACK F — OPERAÇÃO & SUPORTE (começa no piloto)

- [ ] Canal de suporte (WhatsApp/e-mail) + FAQ.
- [ ] Playbook de onboarding assistido.
- [ ] Playbook de incidentes (banco fora, vazamento, pico de erro).
- [ ] Playbook de moderação (como tratar denúncia, quando suspender, como responder titular de marca).
- [ ] Rotina de métricas (painel super-admin revisado semanalmente).

---

## 14. CRONOGRAMA CONSOLIDADO (estimativa, 1 dev focado)

| Fase | Semanas | Track principal |
|---|---|---|
| 0 — Preparação | 0–1 | A/B |
| 1 — Fundação multi-tenant | 1–3 | A **(crítico)** |
| 2 — Loja tenant-scoped | 3–6 | A |
| 3 — Painel do lojista | 6–9 | A · Marketing começa |
| 4 — Onboarding + Billing | 9–12 | A **(crítico)** |
| 5 — Super-admin + Trust & Safety | 12–15 | A/D |
| 6 — Infra + hardening | 15–17 | B **(crítico)** |
| 7 — Beta/piloto | 17–21 | A/E/F |
| 8 — Lançamento | 21+ | todos |
| Jurídico/LGPD | paralelo | C — fechar até a 8 |

**Caminho crítico:** Fase 0 (contas) → Fase 1 (multi-tenancy) → Fase 4 (billing) → Fase 6 (infra/SSL curinga) → Lançamento. Atrasos aqui atrasam tudo.

> Realidade: ~5 meses de build + ~1 mês de piloto é um alvo saudável para um dev dedicado. Meio período ou solo com interrupções pode dobrar. Prefira cortar escopo (empurrar open items) a atrasar o piloto.

---

## 15. RISCOS DO PLANO

| Risco | Mitigação |
|---|---|
| Multi-tenancy mal feito (vazamento entre lojas) | Priorizar e testar Fase 1 à exaustão antes de avançar |
| Billing/webhook frágil | Idempotência + validação de assinatura + ambiente sandbox do Asaas |
| Escopo inchar e atrasar piloto | Congelar MVP; tudo novo vai para open items |
| Jurídico deixado para o fim | Começar track C já na Fase 3 |
| Marketing só no lançamento | Captar lista de espera e pilotos desde a Fase 3 |
| Suporte vira gargalo | Onboarding self-service + FAQ antes de escalar |

---

## 16. CHECKLIST MESTRE (resumo de ir/não-ir para o lançamento)

- [ ] Isolamento entre tenants provado por teste E2E.
- [ ] Fluxo visitante → loja paga 100% automático (Asaas).
- [ ] Suspensão automática por inadimplência funcionando.
- [ ] Super-admin opera, mede e modera.
- [ ] Trust & Safety ligado (avaliação, denúncia, denylist, moderação).
- [ ] SSL curinga + backups + monitoramento em produção.
- [ ] Termos + Privacidade + parecer jurídico fechados.
- [ ] 5–10 pilotos reais ativos e preço validado.
- [ ] Landing + indicação + suporte prontos.
