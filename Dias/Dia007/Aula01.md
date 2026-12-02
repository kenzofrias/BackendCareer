# Persistência de Dados 
```Text
Qual é a diferença entre armazenar um produto em uma variável na memória da aplicação e armazená-lo em um banco de dados?
```

**Memória da aplicação (RAM):**
- Os dados ficam disponíveis enquanto estão mantidos na memória.
- Podem ser alterados durante a execução.
- Quando a aplicação é encerrada, esses dados deixam de estar disponíveis, a menos que tenham sido persistidos em outro lugar.

**Banco de dados:**
- Os dados são armazenados de forma persistente.
- Podemos consultar, atualizar e excluir registros.
- Eles continuam disponíveis mesmo depois que a aplicação é reiniciada.

Por exemplo, imagine que cadastramos um produto:
```C#
var product = new Product
{
    Name = "Teclado",
    Price = 150,
    Stock = 20
};
```

Isso cria um objeto na memória, mas não significa que ele foi salvo no banco. Para persistir, precisaremos utilizar uma tecnologia de acesso a dados.

## Tabelas, linhas e colunas
```Text
Qual a diferença entre uma tabela, uma linha (registro) e uma coluna em um banco de dados relacional?
```

### 1. Representação de uma tabela
Imagine uma tabela chamada `Products`:

|Id	|Name	|Price	|Stock|
|:---|:---|:---|:---|
|1	|Teclado	|150	|20|
|2	|Mouse	|80	|35|
|3	|Monitor	|850	|8|

- Tabela: `Products`, representa os produtos.
- Colunas: `Id`, `Name`, `Price` e `Stock`, definem os dados armazenados.
- Linhas: cada uma representa um registro de produto.

> Observação: na modelagem de banco de dados, costumamos chamar esses registros de linhas ou tuplas.

---
### 2. Conectando com C#
Veja como os conceitos se relacionam:

| Orientação a objetos	|Banco relacional|
|:---|:---|
|Classe `Product`	|Tabela `Products`|
|Propriedade `Name`	|Coluna `Name`|
|Objeto `Product`|	Registro na tabela|

Essa relação será importante quando estudarmos o _Entity Framework Core_.

---
### 3. Próximo conceito: chave primária (Primary Key)
Observe a coluna `Id`. Ela identifica cada registro individualmente. Por exemplo:
- Produto 1: Teclado.
- Produto 2: Mouse.
- Produto 3: Monitor.

Mesmo que dois produtos tenham o mesmo nome, seus **IDs** podem ser diferentes.

## Primary key (Chave primária)
```Text
É importante que cada registro tenha uma chave primária única, em vez de utilizarmos o próprio nome do produto como identificador?
```
A chave primária é a melhor opção operações, porque permite identificar um registro de forma única e confiável durante as ações no banco de dados.

Por exemplo, imagine a tabela `Products`:
|Id	|Name	|Price|
|:---|:---|:---|
|1	|Teclado	|150|
|2	|Mouse	|80|
|3	|Teclado	|200|

Se quisermos alterar o preço do segundo produto, podemos localizá-lo pelo `Id = 2`, sem confundir os dois produtos chamados `Teclado`. Além disso, o nome pode mudar, mas o identificador pode permanecer o mesmo.

## Foreign key (Chave estrangeira)
```Text
Será que o banco de dados poderia relacionar um registro da tabela Orders com o cliente correspondente na tabela Customers?
```

Funciona assim: adiciona-se uma coluna `CustomerId` na tabela `Orders`, que armazena o Id do cliente relacionado àquele pedido.
Veja um exemplo:

---
**Tabela Customers**
<div align="center">

|Id	|Name|
|:---|:---|
|1	|João|
|2	|Maria|
    
</div>

---
**Tabela Orders**
<div align="center">
  
|Id	|CustomerId	|Total|
|:---|:---|:---|
|1	|2	|350|
|2	|1	|200|
|3	|2	|150|

</div>

---
Observe que:
- O pedido 1 pertence à Maria (`CustomerId = 2`).
- O pedido 2 pertence ao João (`CustomerId = 1`).
- O pedido 3 também pertence à Maria.

Essa coluna `CustomerId` é uma _Chave Estrangeira (Foreign Key)_. Ela referencia a chave primária (`Id`) de outra tabela.

A relação que criamos é chamada de um para muitos `(1:N)`: um cliente pode ter vários pedidos, mas cada pedido pertence a um cliente.

---
```Text
Será importante que o CustomerId de um pedido esteja relacionado a um cliente que realmente existe na tabela Customers?
```

Imagine o cadastro desse pedido:
|Id	|CustomerId	|Total|
|:---|:---|:---|
|4	|99	|500|

Mas, na tabela `Customers`, não existe nenhum cliente com `Id = 99`.

### O que aconteceria? 
Teríamos um pedido associado a um cliente que não existe. Isso criaria uma inconsistência nos dados.

Isso é chamado de **registro órfão**.

O banco de dados possui mecanismos para controlar esse comportamento. Por exemplo:
- `RESTRICT` / `NO ACTION`: impede excluir o cliente enquanto houver pedidos associados.
- `CASCADE`: exclui também os pedidos relacionados ao cliente.
- `SET NULL`: mantém os pedidos, mas define `CustomerId` como `NULL` (desde que a coluna permita).

Cada comportamento tem consequências. No **OrderFlow**, por exemplo, excluir automaticamente todos os pedidos de um cliente poderia ser perigoso, pois perderíamos o histórico de compras.

> A _Foreign Key (chave estrangeira)_ evita esse problema, garantindo a integridade referencial: o valor utilizado como referência precisa corresponder a um registro existente na tabela relacionada.

---
```Text
Qual seria uma alternativa para não perder esses dados, em vez de excluir o cliente definitivamente?
```

Uma alternativa é inativar o cliente, em vez de excluí-lo definitivamente.
Podemos adicionar uma coluna `IsActive` na tabela `Customers`:
|Id	|Name	|IsActive|
|:---|:---|:---|
|1	|João	|true|
|2	|Maria	|false|

Assim:
- `João` continua ativo e pode realizar pedidos.
- `Maria` está inativa e não pode realizar novos pedidos.
- Os pedidos antigos de Maria continuam associados a ela.
- O histórico permanece preservado.

Esse conceito é conhecido como **exclusão lógica (Soft Delete)** quando representa a exclusão sem remover fisicamente o registro. Também pode ser simplesmente uma mudança de status, como `IsActive`.

> Importante: inativar um cliente não significa apagar seus dados; significa impedir determinadas operações enquanto preservamos seu histórico.

<br>
<div align="center">

| [Voltar à pasta](Aula01.md/..) | [Próximo dia](Aula01.md/../../Dia008) |
|--------------------------------|---------------------------------------|
  
</div>
