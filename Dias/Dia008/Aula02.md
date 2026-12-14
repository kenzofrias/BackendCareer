# Introdução ao SQL
_SQL (Structured Query Language)_ é a linguagem utilizada para interagir com bancos de dados relacionais.

Com ela, podemos:
- Criar bancos de dados e tabelas.
- Inserir registros.
- Consultar informações.
- Atualizar dados.
- Excluir registros.

Uma distinção importante:
- **SQL**: linguagem utilizada para trabalhar com os dados.
- **SQL Server**: sistema gerenciador de banco de dados (SGBD) da Microsoft que utilizaremos no OrderFlow.

## 1. CREATE TABLE
Para criar a tabela `Products` no SQL, podemos:

```Sql
CREATE TABLE Products
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name VARCHAR(150) NOT NULL,
    Price DECIMAL(10,2) NOT NULL CHECK (Price > 0),
    Stock INT NOT NULL CHECK (Stock >= 0),
    IsActive BIT NOT NULL DEFAULT 1
);
```

---
### 1.1. Entendendo cada parte
|Comando	|Significado|
|:---|:---|
|`CREATE TABLE`	|Cria uma tabela|
|`INT`	|Número inteiro|
|`IDENTITY(1,1)`	|Gera IDs automaticamente, começando em 1 e incrementando de 1 em 1|
|`PRIMARY KEY`	|Define a chave primária|
|`VARCHAR(150)`	|Texto com até 150 caracteres|
|`DECIMAL(10,2)`	|Número com até 10 dígitos, sendo 2 casas decimais|
|`NOT NULL`|Torna o preenchimento obrigatório|
|`CHECK`	|Define uma condição para o valor|
|`BIT`	|Armazena 0 ou 1|
|`DEFAULT 1`	|Define 1 como valor padrão quando nenhum valor é informado|

> Observe que estamos reutilizando praticamente todos os conceitos que estudamos.

---
### 1.2. O que esse comando faz?
Quando executamos esse código, o _SQL Server_ cria a estrutura da tabela `Products`.

> Mas atenção: ele não cadastra nenhum produto.

Estamos apenas definindo como os dados serão organizados e quais regras deverão respeitar.

---
### 1.3. Problema
```Text
Se executarmos o CREATE TABLE Products duas vezes consecutivas no mesmo banco de dados, o que acontecerá na segunda execução?
```

1. Na primeira execução, o _SQL Server_ cria a tabela `Products`.
2. Na segunda execução, ele tentará criar novamente uma tabela com o mesmo nome, no mesmo banco de dados.

O problema é que a tabela já existe. Portanto, o _SQL Server_ retornará um erro informando que já existe um objeto com esse nome.

---
#### 1.3.1. Como evitar isso?
Podemos verificar se a tabela já existe antes de criá-la:
```Sql
IF OBJECT_ID('Products', 'U') IS NULL
BEGIN
    CREATE TABLE Products
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Name VARCHAR(150) NOT NULL
    );
END;
```

> A lógica: verificar antes de executar uma operação que não deve ser repetida.

## 2. INSERT INTO
Imagine que queremos cadastrar um teclado no OrderFlow.

```Sql
INSERT INTO Products (Name, Price, Stock, IsActive)
VALUES ('Teclado', 150.90, 20, 1);
```

---
### 2.1. Entendendo cada parte
- `INSERT INTO Products`: indica a tabela que receberá o registro.
- `(Name, Price, Stock, IsActive)`: informa as colunas que receberão valores.
- `VALUES`: apresenta os valores que serão inseridos.
- `'Teclado'`: texto entre aspas simples.
- `150.90`: valor decimal.
- `20`: quantidade em estoque.
- `1`: produto ativo.

> E o **Id**? Não precisamos informá-lo porque definimos `IDENTITY(1,1)`. O SQL Server gera esse identificador automaticamente.

---
### 2.2. Inserindo vários produtos
Também podemos inserir vários registros em um único comando:

```Sql
INSERT INTO Products (Name, Price, Stock, IsActive)
VALUES
    ('Teclado', 150.90, 20, 1),
    ('Mouse', 80.00, 35, 1),
    ('Monitor', 850.00, 8, 1);
```

Assim, três produtos são cadastrados. 

> Lembre-se de que a ordem dos valores precisa corresponder à ordem das colunas.

## 3. SELECT
Agora que sabemos inserir produtos, precisamos conseguir consultá-los.

O comando `SELECT` faz isso:

```Sql
SELECT * FROM Products;
```

- `SELECT`: solicita uma consulta.
- `*`: significa todas as colunas.
- `FROM Products`: indica de qual tabela queremos os dados.

Também podemos selecionar apenas algumas colunas:

```Sql
SELECT Name, Price
FROM Products;
```

## 4. WHERE
Até agora, consultamos todos os produtos. Mas imagine que queremos encontrar apenas um produto específico.

Para isso, utilizamos `WHERE`, que permite estabelecer condições na consulta:
```Sql
SELECT *
FROM Products
WHERE Name = 'Headset';
```

Nesse caso, o SQL Server retorna apenas os produtos cujo nome seja `Headset`.

---
### 4.1. Operadores
|Operador	|Significado|
|:---|:---|
|=	|Igual|
|<>	|Diferente|
|>	|Maior que|
|<	|Menor que|
|>=	|Maior ou igual|
|<=	|Menor ou igual|

## 5. AND e OR
**AND**: todas as condições precisam ser verdadeiras.
```Sql
SELECT *
FROM Products
WHERE Price > 100 AND Stock > 10;
```

Retorna produtos com preço acima de `100` e estoque acima de `10`.

---
**OR**: basta uma das condições ser verdadeira.
```Sql
SELECT *
FROM Products
WHERE Price > 100 OR Stock > 10;
```

Retorna produtos que atendam a pelo menos uma das condições.

## 6. O ORDER BY p
Permite organizar os resultados de uma consulta.

Por exemplo, queremos listar os produtos do mais caro para o mais barato:
```Sql
SELECT *
FROM Products
ORDER BY Price DESC;
```

Existem duas opções:
- `ASC`: ordem crescente (padrão).
- `DESC`: ordem decrescente.

Outro exemplo:
```Sql
SELECT *
FROM Products
ORDER BY Price ASC;
```

Nesse caso, os produtos aparecem do mais barato para o mais caro.

## 7. UPDATE
Agora vamos aprender a alterar informações já cadastradas.

Imagine que o preço do `Headset` passou de `R$ 199,90` para `R$ 219,90`.

Utilizamos `UPDATE`:
```Sql
UPDATE Products
SET Price = 219.90
WHERE Id = 4;
```

---
### 7.1. Entendendo cada parte
|Comando|Função|
|:---|:---|
|`UPDATE Products`|Indica a tabela que será alterada|
|`SET Price = 219.90`|Define o novo preço|
|`WHERE Id = 4`|Identifica qual produto será atualizado|

> `Atenção!` Nunca execute um **UPDATE** sem avaliar o **WHERE**. Sem ele, todos os produtos terão seus preços alterados.

## 8. DELETE
Agora vamos aprender a excluir registros.

Imagine que queremos excluir o produto de `Id = 3`:
```Sql
DELETE FROM Products
WHERE Id = 3;
```

Observe que:
- `DELETE FROM`: indica a tabela da qual queremos excluir registros.
- `WHERE Id = 3`: identifica o produto que será excluído.

> `Cuidado!` Sem **WHERE**, todos os registros da tabela serão excluídos.

## 9. Conclusão
Você já domina a estrutura básica dos quatro comandos fundamentais de manipulação de dados:

|Comando	|Operação|
|:---|:---|
|`INSERT`	|Inserir registros|
|`SELECT`|	Consultar registros|
|`UPDATE`	|Atualizar registros|
|`DELETE`	|Excluir registros|

Esses quatro comandos são conhecidos como **CRUD**:
- Create — Criar.
- Read — Ler.
- Update — Atualizar.
- Delete — Excluir.

<br>
<div align="center">

| [Voltar à pasta](Aula02.md/..) | [Aula anterior](Aula02.md/../Aula01.md) | [Próximo dia](Aula02.md/../../Dia009) |
|--------------------------------|-----------------------------------------|----------------------------------------|
  
</div>
