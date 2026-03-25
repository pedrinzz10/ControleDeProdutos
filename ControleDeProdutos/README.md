# 📦 Controle de Produtos (.NET Console)

## 📌 Descrição do Projeto

Este projeto consiste em uma aplicação de console desenvolvida em C# (.NET) para controle de produtos.
O sistema permite cadastrar dois produtos, calcular seus custos e identificar qual possui o maior custo final.

O objetivo principal da atividade é aplicar conceitos fundamentais de **Programação Orientada a Objetos (POO)**, como:

* criação de classes
* uso de atributos privados
* construtor
* métodos
* lógica condicional

---

## 🧠 Regras de Negócio

Para cada produto, o sistema deve:

* Ler:

  * Nome
  * Preço unitário
  * Quantidade
  * Percentual de desconto

* Calcular:

  * **Custo Total = Preço Unitário × Quantidade**

* Aplicar desconto:

  * Apenas se o custo total for **maior que R$ 5000**
  * Caso contrário: **não há desconto**

* Calcular:

  * **Custo Final = Custo Total - Desconto (se aplicável)**

---

## ⚙️ Funcionalidades

* Cadastro de 2 produtos via console
* Cálculo automático de:

  * custo total
  * custo final
* Exibição formatada dos dados
* Comparação entre os produtos
* Identificação do produto com maior custo final

---

## 🏗️ Estrutura do Projeto

Estrutura simples 
```
ControleDeProdutos
│
├── Program.cs
└── Model
     └── Produto.cs
```

---

## 🧱 Classe Produto

A classe `Produto` contém:

### 🔒 Atributos privados

* nome
* precoUnitario
* quantidade
* descontoPercentual

### 🔧 Métodos públicos

* `CalcularCustoTotal()`
* `CalcularCustoFinal()`
* `ExibirDetalhes()`

### 🏗️ Construtor

Responsável por inicializar os dados do produto no momento da criação.

---

## ▶️ Execução do Programa

1. O usuário insere os dados do Produto 1
2. O usuário insere os dados do Produto 2
3. O sistema:

   * calcula os valores
   * exibe os detalhes de cada produto
4. Ao final:

   * informa qual produto possui o maior custo final

---

## 🧪 Exemplo de Execução

### Entrada:

```
Produto 1:
Nome: Televisão
Preço Unitário: 1800
Quantidade: 3
Desconto: 5

Produto 2:
Nome: Notebook
Preço Unitário: 2500
Quantidade: 2
Desconto: 10
```

### Saída:

```
Produto: Televisão
Preço Unitário: 1800.00
Quantidade: 3
Custo Total: 5400.00
Desconto Aplicado: 5%
Custo Final: 5130.00

Produto: Notebook
Preço Unitário: 2500.00
Quantidade: 2
Custo Total: 5000.00
Sem desconto aplicado.
Custo Final: 5000.00

O produto com maior custo final é: Televisão
```

---

## 🚫 Observações Importantes

* O desconto é aplicado **somente se o custo total for maior que 5000**
* Caso seja exatamente 5000, **não há desconto**
* A comparação final deve ser feita com base no **custo final**, não no custo total

---

## 🧩 Tecnologias Utilizadas

* C#
* .NET (Console Application)
* Visual Studio

---

## 🎯 Objetivo Acadêmico

Este projeto tem como finalidade consolidar os seguintes conceitos:

* Estrutura de classes
* Encapsulamento
* Métodos
* Entrada e saída de dados
* Lógica condicional

---

## 💡 Observação Final

O projeto foi desenvolvido com foco em simplicidade e clareza, atendendo diretamente aos requisitos da atividade, sem uso de arquiteturas complexas como DTO, Services ou camadas adicionais.

---
