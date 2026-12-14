# Tipos de Dados

Quando criamos uma tabela, cada coluna precisa ter um tipo de dado definido. Isso determina quais informações ela pode armazenar.

Imagine a tabela `Products` do OrderFlow:

|Coluna	|Exemplo	|Tipo de dado|
|:---|:----|:---|
|Id	|1	|INT|
|Name	|Teclado	|VARCHAR|
|Price	|150.90	|DECIMAL|
|Stock	|20	|INT|
|IsActive	|true	|BIT|
|CreatedAt	|2026-12-02	|DATETIME2|

## Os principais tipos
- INT: números inteiros, como quantidade e identificadores.
- VARCHAR: textos de tamanho variável, como nomes e descrições.
- DECIMAL: números com casas decimais, especialmente valores monetários.
- BIT: valores booleanos, como verdadeiro ou falso.
- DATE: armazena uma data.
- DATETIME2: armazena data e horário.

> Esses são tipos disponíveis no `SQL Server`, que utilizaremos no `OrderFlow`.

---

### Por que isso importa?

Imagine que definimos `Price` como `INT`.

O banco não conseguiria representar corretamente valores como `150.90` nesse campo. Por isso, escolher o tipo adequado evita limitações e problemas com os dados.

## Restrições
- `PRIMARY KEY`: identifica exclusivamente um registro.
- `FOREIGN KEY`: relaciona tabelas.
- `NOT NULL`: exige que a coluna receba um valor.
- `NULL`: permite que a coluna não tenha um valor definido.
- `UNIQUE`: impede valores duplicados na mesma coluna.
- `CHECK`: permite estabelecer condições que os valores precisam respeitar.

> Essas restrições ajudam o próprio banco de dados a proteger a integridade dos dados, mesmo que uma aplicação envie informações incorretas.

---
Exemplo 1:
| Id	| Name	| Email|
|:---|:---|:---|
|1	|João	|joao@email.com|
|2	|Maria	|NULL|

> Nesse exemplo, Maria não informou um e-mail, pois permite valores nulos.

Lembre-se:
- `NOT NULL` exige que exista um valor.
- Não impede nomes repetidos.
- Não impede nomes parecidos.
- Não garante que o texto seja válido ou adequado.

Mesmo que dois dados tenham valores iguais, como `Name`, a chave primária `Id` continuará diferenciando os registros.

---
Exemplo 2:
|Id	|Name	|Email|
|:---|:---|:---|
|1	|João|	joao@email.com|
|2	|Maria	|maria@email.com|
|3	|Pedro	|joao@email.com|

> Aqui o terceiro cadastro seria rejeitado porque o e-mail já pertence a outro cliente.

Diferenciando:
- `NOT NULL` impede valores ausentes.
- `UNIQUE` impede valores duplicados.
- `PRIMARY KEY`	identifica exclusivamente cada registro.

> Observação: uma chave primária já é única e não aceita `NULL`. Portanto, não precisamos adicionar essas restrições separadamente a ela.

---
Exemplo 3:
- `Price > 0`: o preço precisa ser positivo.
- `Stock >= 0`: o estoque não pode ser negativo.

No SQL Server, ficaria assim:
```Sql
CHECK (Stock >= 0)
```

E podemos fazer o mesmo com o preço:
```Sql
CHECK (Price > 0)
```

<br>
<div align="center">

| [Voltar à pasta](Aula01.md/..) | [Próxima aula](Aula01.md/../Aula02.md) |
|--------------------------------|----------------------------------------|
  
</div>
