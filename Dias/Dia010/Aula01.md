# Consultas mais elaboradas
## 1. WHERE + JOIN
Podemos filtrar os resultados de um relacionamento.
```Text
Exemplo: consultar os pedidos do cliente de ID 2.
```
```Sql
SELECT
    Customers.Name,
    Orders.Id,
    Orders.Total
FROM Customers
INNER JOIN Orders
    ON Customers.Id = Orders.CustomerId
WHERE Customers.Id = 2;
```

O `JOIN` relaciona as tabelas e o `WHERE` filtra os resultados.

## 2. GROUP BY — Agrupamento
Imagine que queremos descobrir quanto cada cliente gastou em pedidos.

```Sql
SELECT
    Customers.Name,
    SUM(Orders.Total) AS TotalSpent
FROM Customers
INNER JOIN Orders
    ON Customers.Id = Orders.CustomerId
GROUP BY Customers.Name;
```

Aqui aparecem dois conceitos novos:
- `GROUP BY`: agrupa registros que possuem o mesmo valor.
- `SUM()`: soma os valores de um conjunto de registros.

---

Outras funções importantes:
<div align="center">
  
  |Função	|Finalidade|
  |:---|:---|
  |`SUM()`	|Soma valores|
  |`COUNT()`|	Conta registros|
  |`AVG()`|	Calcula média|
  |`MAX()`|	Maior valor|
  |`MIN()`|	Menor valor|

</div>

## 3. HAVING — Filtrando agrupamentos
E se quisermos mostrar somente clientes que gastaram mais de `R$ 500`?

```Sql
SELECT
    Customers.Name,
    SUM(Orders.Total) AS TotalSpent
FROM Customers
INNER JOIN Orders
    ON Customers.Id = Orders.CustomerId
GROUP BY Customers.Name
HAVING SUM(Orders.Total) > 500;
```

A diferença:
- `WHERE`: filtra registros antes do agrupamento.
- `HAVING`: filtra os grupos depois do agrupamento.

<br>
<div align="center">

| [Voltar à pasta](Aula01.md/..) | [Próximo dia](Aula01.md/../../Dia011) |
|--------------------------------|---------------------------------------|
  
</div>
