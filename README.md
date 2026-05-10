# 📦 Gerenciamento de Pedidos API

API REST desenvolvida em **.NET 8** para gerenciamento de pedidos, com foco em organização, clareza de código e aplicação de boas práticas.

---

## 🚀 Tecnologias utilizadas

* ASP.NET Core Web API
* Entity Framework Core (InMemory)
* AutoMapper
* FluentValidation
* xUnit (testes)
* FluentAssertions
* Logging com ILogger

---

## 🧠 Arquitetura

A aplicação segue uma **arquitetura em camadas**, separando responsabilidades para manter o código organizado e de fácil manutenção:

```
/Controllers        → Camada de apresentação (endpoints HTTP)
/Application        → Regras de aplicação (Services, DTOs, Mappings)
/Domain             → Entidades e regras de negócio
/Infrastructure     → Persistência de dados (EF Core)
/Validators         → Validações com FluentValidation
/Middlewares        → Tratamento global de exceções
```

---

## 📌 Decisões técnicas

### 🔹 Separação de responsabilidades

As regras de negócio foram centralizadas no **PedidoService** e nas entidades, mantendo os controllers enxutos e focados apenas em requisições HTTP.

---

### 🔹 Uso de DTOs

DTOs foram utilizados para desacoplar a entrada/saída da API das entidades de domínio, evitando exposição direta do modelo interno.

---

### 🔹 AutoMapper

Utilizado para mapear DTOs ↔ entidades, reduzindo código repetitivo e melhorando legibilidade.

---

### 🔹 FluentValidation

Validações foram implementadas fora dos controllers, garantindo:

* código mais limpo
* reutilização
* separação clara de responsabilidades

---

### 🔹 Banco InMemory

Foi utilizado **EF Core InMemory** , permitindo foco total na lógica e arquitetura sem necessidade de configuração de banco externo.

---

### 🔹 Enum como string

Os enums foram configurados para serem serializados como **string**, melhorando:

* legibilidade da API
* experiência de consumo
* evitando uso de valores numéricos “mágicos”

---

### 🔹 Middleware de exceção

Foi implementado um middleware global para padronizar o tratamento de erros da API.

---

## 📋 Funcionalidades

* Criar pedido com itens
* Listar pedidos (com filtro por status e paginação)
* Buscar pedido por ID
* Cancelar pedido
* Marcar pedido como pago

---

## ⚙️ Regras de negócio

* Pedido deve possuir ao menos um item
* Quantidade deve ser maior que zero
* Valor total é calculado automaticamente
* Pedido pago não pode ser cancelado
* Pedido cancelado não pode ser pago
* Pedido já pago não pode ser pago novamente

---

## 🧪 Testes

Os testes unitários foram implementados utilizando:

* xUnit
* FluentAssertions
* EF Core InMemory

### ✔️ Cobertura

Os testes cobrem os principais cenários:

* Criação de pedidos (válido e inválido)
* Cálculo de valor total
* Cancelamento de pedidos
* Pagamento de pedidos
* Regras de negócio (restrições)
* Filtro por status
* Paginação

---

## ▶️ Como executar o projeto

```bash
dotnet run
```

A API estará disponível em:

```
https://localhost:xxxx/swagger
```

---

## ▶️ Como rodar os testes

```bash
dotnet test
```

---

## 📌 Observações finais

O foco da implementação foi demonstrar:

* organização de código
* clareza
* separação de responsabilidades
* aplicação de boas práticas

