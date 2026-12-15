# Relacionamentos e JOIN

**Tabela Customers:**
<div align="center">
  
  |Id	|Name|
  |:---|:---|
  |1	|João|
  |2	|Maria|
  |3	|Pedro|  

</div>

---

**Tabela Orders:**
<div align="center">

  |Id	|CustomerId	|Total|
  |:---|:---|:---|
  |101	|1	|250.00|
  |102	|2	|180.00|
  |103	|1	|400.00|
  |104	|3	|120.00|
  
</div>

---

Observe que `Orders` possui `CustomerId`, mas não possui o nome do cliente.

O banco consegue relacionar essas informações porque `CustomerId` referencia `Customers.Id`.

## 1. INNER JOIN
O `INNER JOIN` combina registros de duas tabelas quando existe correspondência entre elas.

Exemplo:
```Sql
SELECT
    Orders.Id,
    Customers.Name,
    Orders.Total
FROM Orders
INNER JOIN Customers
    ON Orders.CustomerId = Customers.Id;
```

O resultado seria:
<div align="center">

  |Id	|Name	|Total|
  |:---|:---|:---|
  |101	|João	|250.00|
  |102	|Maria	|180.00|
  |103	|João	|400.00|
  |104	|Pedro	|120.00|
  
</div>

---

### 1.2. Entendendo a consulta
Vamos separar as responsabilidades:
- `SELECT`: define quais informações queremos visualizar.
- `FROM Orders`: define a tabela principal da consulta.
- `INNER JOIN Customers`: adiciona a tabela de clientes à consulta.
- `ON`: define como as duas tabelas serão relacionadas.

A parte mais importante é:
```Sql
ON Orders.CustomerId = Customers.Id
```

Estamos dizendo ao SQL Server:
```Text
"Relacione os pedidos aos clientes quando o CustomerId do pedido for igual ao Id do cliente."
```

---

### 1.3. IMPORTANTE!
O `JOIN` não cria uma nova tabela permanentemente e não altera os registros originais.

Ele apenas combina informações para produzir o resultado daquela consulta.

## 2. LEFT JOIN
Imagine que adicionamos um cliente chamado Roberto, mas ele ainda não realizou nenhum pedido.

**Customers:**
<div align="center">

  |Id	|Name|
  |:---|:---|
  |1	|Ana|
  |2|	Carlos|
  |3|	Roberto|
  
</div>

---

**Orders:**
<div align="center">

  |Id|CustomerId|Total|
  |:---|:---|:---|
  |10	|1|300|
  |11|1	|150|
  |12	|2|500|
  
</div>

---

Com `INNER JOIN`, Roberto não apareceria, pois não possui nenhum pedido correspondente.

Mas e se quisermos listar todos os clientes, inclusive aqueles que nunca realizaram pedidos?

---

É aí que entra o `LEFT JOIN`:
```Sql
SELECT
    Customers.Name,
    Orders.Id,
    Orders.Total
FROM Customers
LEFT JOIN Orders
    ON Customers.Id = Orders.CustomerId;
```

O resultado seria:
<div align="center">
  
  |Name	|Id	|Total|
  |:---|:---|:---|
  |Ana|	10	|300|
  |Ana|	11	|150|
  |Carlos|	12	|500|
  |Roberto|	NULL	|NULL|

</div>

O `LEFT JOIN` mantém todos os registros da tabela à esquerda (`Customers`), mesmo quando não existe correspondência na tabela da direita (`Orders`).

## 3. RIGHT JOIN
O `RIGHT JOIN` funciona de maneira semelhante ao `LEFT JOIN`, mas preserva todos os registros da tabela à direita.

Por exemplo:
```Sql
SELECT
    Customers.Name,
    Orders.Id,
    Orders.Total
FROM Customers
RIGHT JOIN Orders
    ON Customers.Id = Orders.CustomerId;
```

Nesse caso, todos os pedidos aparecem, mesmo que não exista um cliente correspondente.

> `Observação!` Se a `Foreign Key` estiver corretamente configurada e não permitir `NULL`, um pedido sem cliente correspondente não deveria existir. O `RIGHT JOIN` é útil em outras situações e com diferentes estruturas de dados.

## 4. Comparação
|INNER JOIN|LEFT JOIN|RIGHT JOIN|
|:---|:---|:----|
|Somente registros com correspondência nas duas tabelas|Todos os registros da tabela à esquerda e correspondências da direita|Todos os registros da tabela à direita e correspondências da esquerda|
|<div align="center"><img width="230" alt="image" src="https://github.com/user-attachments/assets/be5049b5-54e7-46a5-8886-d6947b52e3d3" /></div>|<div align="center"><img width="230" alt="image" src="https://github.com/user-attachments/assets/fb27ed8e-bc14-4cae-afee-fa1679ec7dcd" /></div>|<div align="center"><img width="230" alt="image" src="https://github.com/user-attachments/assets/b0d31cbc-ffb4-4b75-a97c-11c575a685d3" /></div>|

<br>
<div align="center">

| [Voltar à pasta](Aula01.md/..) | [Próximo dia](Aula01.md/../../Dia010) |
|--------------------------------|---------------------------------------|
  
</div>
