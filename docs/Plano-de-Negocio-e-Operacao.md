# Plano de Negócio & Operação — Plataforma SaaS Multi-Loja

**Data:** 2026-12-14
**Companheiro do documento:** `PRD.md` v2.0

> Os valores de preço de venda são **hipóteses para validar**, não números fechados. Os custos de infraestrutura são baseados em tarifas públicas atuais dos fornecedores (dez/2026) e servem de ordem de grandeza.

---

## 1. MODELO DE NEGÓCIO

**O que é:** SaaS B2B de assinatura mensal. O lojista paga para ter sua loja online + painel + CRM + checkout por WhatsApp. A plataforma **não** ganha percentual sobre as vendas das lojas (esse é justamente o apelo: zero taxa de gateway sobre a venda).

**Como a plataforma ganha:** mensalidade recorrente por loja (MRR), com planos escalonados por limites/recursos.

**Por que o momento ajuda:** com a formalização fiscal automática avançando no varejo (split payment a partir de 2027, expandindo gradualmente), o canal direto Pix + WhatsApp mantém o lojista ágil. A plataforma surfa essa preferência — **vendendo agilidade e autonomia, nunca evasão fiscal** (nota e imposto são responsabilidade do lojista).

**Vantagem de margem:** o custo de infra por loja é de poucos reais/mês, enquanto a mensalidade é dezenas de reais. A margem bruta de um SaaS assim fica tipicamente acima de 85–90%. O gargalo real não é custo de servidor — é **aquisição de clientes** e **seu tempo**.

---

## 2. CUSTO DE MANUTENÇÃO (quanto você vai gastar)

### 2.1 Componentes e tarifas de referência (dez/2026)

| Item | Fornecedor sugerido | Tarifa de referência |
|---|---|---|
| Servidor (API + front + Postgres no início) | VPS (Hetzner/Contabo/Brasil) | VPS pequeno entre ~€5 e ~€12/mês; o Hetzner subiu preços ~30–37% em 2026 |
| Object storage (imagens) | Cloudflare R2 | US$ 0,015 por GB-mês, **egress grátis**, 10 GB-mês grátis |
| DNS + CDN + SSL curinga | Cloudflare + Let's Encrypt | Plano free + SSL grátis |
| E-mail transacional | Brevo/Resend | Free tier no início; ~US$ 9–25/mês depois |
| Domínio | Registro.br | ~R$ 40–60/ano |
| Gateway de assinatura | Asaas | **Sem mensalidade/adesão**; ~R$ 1,99 por Pix/boleto recebido (promo ~R$ 0,99 nos 3 primeiros meses) e ~2,99% + R$ 0,49 no cartão à vista |
| Monitoramento/uptime | UptimeRobot/BetterStack | Free tier no início |

Observações relevantes:
- **R2 tem egress grátis** — isso importa muito, porque imagem de produto é o que mais consome banda. Armazenar, digamos, 20 GB de imagens custa na casa de poucos dólares/mês.
- **Asaas não cobra mensalidade**; seu custo com ele é por fatura recebida dos lojistas (um custo de receita que escala com o número de assinantes, não um custo fixo).
- A tarifa do Asaas incide sobre **a sua cobrança da mensalidade**, não sobre as vendas das lojas.

### 2.2 Custo estimado por fase

| Fase | Lojas ativas | Infra (fixo/mês) | Custo variável (Asaas) | Total aprox./mês |
|---|---|---|---|---|
| **Piloto** | 1–10 | 1 VPS + R2 + frees → ~R$ 100–200 | ~R$ 2/loja paga | ~R$ 120–220 |
| **Tração** | ~50 | VPS maior ou VPS + DB separado → ~R$ 300–600 | ~R$ 2/loja | ~R$ 400–700 |
| **Escala** | ~200–500 | API + DB gerenciado + storage + e-mail pago → ~R$ 1.000–2.500 | ~R$ 2/loja | ~R$ 1.400–3.500 |

> Leitura: no piloto você gasta **quase nada** de infra (centenas de reais). Mesmo com centenas de lojas, o custo de servidor fica em poucos milhares/mês — muito abaixo do MRR correspondente. **O custo que escala de verdade é o seu tempo (dev + suporte) e o marketing.**

### 2.3 O custo invisível (e o maior): seu tempo
- Desenvolvimento inicial (meses de trabalho) — já é seu investimento afundado parcialmente, pois o app existe.
- Suporte a lojistas não-técnicos (onboarding, dúvidas) — cresce com a base.
- Operação (deploy, incidentes, backups, moderação de abuso).

Reserve essa conta: 1 pessoa consegue operar dezenas de lojas; a partir de ~100–200 lojas, suporte vira função dedicada.

---

## 3. PRECIFICAÇÃO (hipótese para validar)

Princípio: preço baixo o suficiente para o pequeno lojista pagar sem pensar muito, alto o suficiente para o LTV cobrir aquisição. Mensalidade de software para micro-varejo no Brasil costuma morar entre R$ 40 e R$ 200.

| Plano | Preço/mês (hipótese) | Inclui | Limites |
|---|---|---|---|
| **Starter** | R$ 49 | Vitrine + carrinho + checkout WhatsApp + pedidos + estoque | até ~30 produtos, sem banner, sem CRM, subdomínio |
| **Pro** | R$ 99 | Tudo do Starter + categorias + banner rotativo + CRM + dashboard | até ~300 produtos, banners |
| **Premium** | R$ 199 | Tudo do Pro + domínio próprio + múltiplos atendentes (fase futura) + prioridade de suporte | alto/ilimitado |

Alavancas de precificação:
- **Trial de 7–14 dias** (ou primeiro mês simbólico) para reduzir fricção de entrada.
- **Desconto anual** (ex. ~2 meses grátis no plano anual) — melhora caixa e reduz churn.
- **Âncora:** a maioria cai no Pro se o Starter for propositalmente enxuto (sem banner/CRM).
- Revisar preço após validar disposição a pagar com os 10–20 primeiros clientes.

---

## 4. UNIT ECONOMICS (a conta que decide o negócio)

Defina e acompanhe:
- **ARPU** (receita média por loja). Ex.: se a maioria for Pro, ~R$ 90.
- **Churn mensal** (% de lojas que cancelam). SaaS de micro-SMB costuma ter churn alto (3–7%/mês); mire reduzir com onboarding e valor recorrente.
- **LTV** ≈ ARPU ÷ churn. Ex.: R$ 90 ÷ 5% = **R$ 1.800** por loja.
- **CAC** (custo para adquirir uma loja). Orgânico/indicação ≈ baixo; tráfego pago ≈ dezenas a centenas de reais.
- **Regra de saúde:** LTV/CAC ≥ 3, e recuperar CAC em < 12 meses.
- **Margem bruta:** altíssima (infra ~R$ 2–5/loja vs. ARPU ~R$ 90) → a conta fecha fácil no custo; o desafio é **volume e retenção**.

**Break-even da operação:** como a infra é barata, o ponto de equilíbrio é essencialmente seus custos fixos pessoais/marketing. Ex.: se você precisa de R$ 5.000/mês para o projeto se pagar, isso são ~55 lojas no Pro. Metas em termos de **número de lojas** são mais úteis que em reais.

---

## 5. GO-TO-MARKET: COMO CONSEGUIR CLIENTES

### 5.1 Produto para todos, aquisição por ondas de segmento
A plataforma é **de propósito geral** — serve qualquer lojista. Mas "marketing para todo mundo" converte mal e joga você direto contra Nuvemshop, Loja Integrada e Shopify com uma mensagem genérica. A saída é dissociar as duas coisas:
- **Produto:** 100% genérico, sem travar segmento.
- **Aquisição:** entrar por **ondas de segmento** (uma "cunha" por vez — ex. salgadeiros/alimentos, depois moda, depois suplementos, depois acessórios), não num nicho permanente nem no mercado inteiro de uma vez.

Por que a cunha funciona mesmo com produto geral:
- Mensagem afiada por onda ("sua loja pronta para vender no WhatsApp" dita para **aquele** público converte muito mais que a genérica).
- Prova social concentrada: um lojista indica outro do mesmo ramo.
- Você reaproveita depoimentos, categorias-exemplo e material por segmento, acumulando acervo.

Ordem sugerida: escolher a 1ª onda por onde você tem acesso/rede (mais fácil fechar os 10 primeiros), provar o modelo, e abrir a próxima onda sem nunca fechar a porta para quem chegar de outro ramo.

### 5.2 Canais de aquisição (ordem de prioridade por custo/eficácia)
1. **Venda direta + indicação (o motor no começo):** aborde lojistas que já vendem por WhatsApp/Instagram. Ofereça migração assistida (você monta a primeira loja para ele). Programa de indicação (1 mês grátis por indicação convertida).
2. **Conteúdo + Instagram/TikTok:** vídeos curtos "como montar sua loja de camisas em 5 min e receber pedido no WhatsApp". O público-alvo vive nessas redes.
3. **Marketplaces de nicho / grupos:** grupos de lojistas (Facebook/WhatsApp/Telegram), feiras, fornecedores/distribuidores (parceria: o distribuidor indica a plataforma aos revendedores dele).
4. **SEO + landing por segmento:** uma landing por onda (ex. "plataforma de loja de [segmento] por WhatsApp"), não uma landing genérica só.
5. **Tráfego pago (depois de validar conversão):** só quando souber o CAC e a taxa de conversão do trial.

### 5.3 Ativação e retenção (onde o dinheiro vaza)
- **Onboarding em minutos** é feature de sobrevivência: loja no ar com produtos reais já no trial.
- **"Aha moment":** o primeiro pedido recebido via WhatsApp. Otimize tudo para o lojista chegar nisso rápido.
- **Reduzir churn:** dunning educado antes de suspender; e-mails de valor (dicas de venda); relatório mensal "você recebeu X pedidos este mês".

### 5.4 Roadmap de escala
1. **0→10 lojas (piloto, nicho):** cobrança pode ser manual/assistida; foco em aprender e ajustar preço.
2. **10→50:** billing Asaas automático, onboarding self-service maduro, indicação ativa.
3. **50→200:** marketing de conteúdo + pago com CAC conhecido; primeiros processos de suporte.
4. **200+:** generalizar nichos, plano Premium (domínio próprio), possivelmente time de suporte.

---

## 6. SEGURANÇA (fatores críticos de sucesso)

### 6.1 Isolamento entre lojas (o risco nº 1 de um multi-tenant)
- `tenant_id` em toda entidade + **global query filter** no EF Core como defesa primária.
- Todo JWT carrega `tenant_id`; recurso de outro tenant → 403.
- `IgnoreQueryFilters()` tratado como exceção auditada em code review.
- Teste E2E obrigatório: "loja A nunca vê/edita dado da loja B".
- Um único vazamento entre lojas é um incidente de confiança grave — priorize testes aqui.

### 6.2 Autenticação & acesso
- Lojista e super-admin: e-mail + senha (BCrypt). **2FA no super-admin** (acesso cross-tenant).
- JWT de vida curta + refresh token.
- Cliente sem senha (CPF/CNPJ + telefone): aceitável para o storefront, mas **rate limiting** em identificação e criação de pedido para evitar abuso/enumeração.
- Impersonação (login assistido para suporte) sempre registrada em log de auditoria.

### 6.3 Pagamentos (assinatura)
- Nunca armazene dados de cartão — delegue 100% ao Asaas (PCI por conta do gateway).
- **Valide a assinatura/segredo do webhook** do Asaas antes de mudar estado de assinatura (evita falsificação de "pagamento confirmado").
- Idempotência no processamento de webhooks (o mesmo evento pode chegar duas vezes).

### 6.4 Uploads
- Validar tipo real (não só extensão), tamanho (≤5MB), renomear com nome aleatório, servir de domínio/bucket sem execução de código. Prefixo por tenant no storage.

### 6.5 LGPD (vira sério no multi-tenant)
- A plataforma é **operadora** de dados pessoais; cada lojista é **controlador**.
- Mínimo para começar: Política de Privacidade, Termos de Uso, consentimento no checkout, base legal, e capacidade de exclusão de dados a pedido.
- Evoluir para DPA (contrato de tratamento) com os lojistas antes de escalar.
- Coleta de CPF/CNPJ/telefone/endereço de muitos consumidores = responsabilidade real. Minimize dados e proteja acesso.

### 6.6 Marca e conteúdo ilícito (risco de toda plataforma hospedeira)
- Ao abrir para qualquer segmento, o risco se espalha: réplica/violação de marca (vestuário, eletrônicos, artigos esportivos), produtos proibidos (drogas, armas), fraude. Alguns ramos concentram mais risco que outros — pese isso ao escolher as ondas.
- Como plataforma hospedeira, proteja-se: Termos de Uso proibindo conteúdo ilícito/falsificado, **processo de notice-and-takedown**, e capacidade de **suspender loja** rapidamente.
- Verificação mínima do lojista no cadastro (CNPJ/identidade) reduz fraude e abuso.
- Não é sobre moralizar o lojista — é sobre não herdar o passivo jurídico dele.
- **Braço operacional (ver PRD 4.6):** denúncia pública rate-limited + fila de moderação, denylist de palavras-chave que segura produto suspeito antes de publicar, auto-flag por volume (sem auto-suspensão), e avaliações por compra verificada que dão sinal de reputação. Drogas/armas são categoria crítica priorizada.
- **Risco a vigiar:** o próprio sistema de denúncia pode ser usado como arma entre concorrentes — por isso suspensão é decisão humana, não automática.
- Parte legal (obrigações de remoção) envolve Marco Civil da Internet e decisões recentes do STF; **consulte advogado** antes de produção.

### 6.7 Infra & continuidade
- **Backups diários** do Postgres e do bucket, com teste de restauração.
- Monitoramento de uptime e erros; alertas.
- Segredos fora do código (variáveis de ambiente/secret manager).
- Plano de resposta a incidentes (quem faz o quê se o banco cair ou vazar).

---

## 7. PRINCIPAIS RISCOS & MITIGAÇÕES

| Risco | Impacto | Mitigação |
|---|---|---|
| Vazamento de dados entre lojas | Confiança/jurídico | Global query filter + testes de isolamento + auditoria |
| Churn alto de micro-SMB | Receita não cresce | Onboarding rápido, valor recorrente, desconto anual |
| Violação de marca nas lojas | Jurídico/reputação | Termos + takedown + verificação do lojista |
| LGPD mal tratada | Multa/reputação | Operadora/controlador claro, política, DPA, minimização |
| Dependência do WhatsApp (mudança de regras do `wa.me`) | Core do produto | Acompanhar políticas; ter plano B de contato |
| Inadimplência dos lojistas | MRR/caixa | Dunning + suspensão automática |
| Split payment chegar ao B2C antes do esperado | Narrativa de venda | Posicionar em agilidade/autonomia, não em fiscal |

---

## 8. MÉTRICAS A ACOMPANHAR (painel super-admin)

- **MRR** e crescimento mês a mês.
- **Lojas ativas** (por status: trial, ativa, inadimplente, suspensa).
- **Conversão trial → pago**.
- **Churn mensal** e **LTV/CAC**.
- **Ativação:** % de lojas que receberam o 1º pedido.
- **Receita por plano** (ticket médio / mix Starter-Pro-Premium).

---

## 9. CHECKLIST PARA COMEÇAR

- [ ] Fechar preços dos 3 planos e duração do trial.
- [ ] Abrir conta Asaas e mapear API de assinatura + webhooks.
- [ ] Reservar domínio + configurar wildcard DNS/SSL.
- [ ] Criar bucket R2 com estrutura de prefixo por tenant.
- [ ] Refatorar o app atual para multi-tenant (milestone 1 do PRD).
- [ ] Redigir Termos de Uso + Política de Privacidade (LGPD) e processo de takedown.
- [ ] Definir 10 lojistas-alvo do nicho para o piloto.
- [ ] Definir metas em nº de lojas (break-even operacional).
