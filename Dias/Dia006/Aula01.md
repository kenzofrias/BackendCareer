# Implementação, Aprofundamento e Revisão - Parte 1
```Text
Vamos realizar implementações do que vimos até aqui e pontuar possíveis dúvidas importantes.
```

## Implementação 1
Vamos criar um modelo de entrada: `CreateProductRequest`.

Ele representará os dados que o **cliente precisa enviar** para cadastrar um produto e terá três propriedades:
```C#
public class CreateProductRequest
{
    public string Name { get; set; }

    public decimal Price { get; set; }

    public int Stock { get; set; }
}
```
---
Agora vamos estabelecer algumas regras com Data Annotations, considerando as regras:
- `Nome` obrigatório.
- `Preço` maior que zero.
- `Estoque` entre 0 e 100.

```C#
using System.ComponentModel.DataAnnotations;

public class CreateProductRequest
{
    [Required]
    public string Name { get; set; }

    [Range(0.01, 999999999)]
    public decimal Price { get; set; }

    [Range(0, 100)]
    public int Stock { get; set; }
}
```
> Observação: em C#, decimal é adequado para representar valores monetários, evitando problemas comuns de precisão de `float` e `double`.

---
Vamos criar uma pasta chamada Requests dentro de `OrderFlow.Api`, para guardar os modelos que representam os dados recebidos pela API.
```Text
OrderFlow.Api/
├── Requests/
│   └── CreateProductRequest.cs
├── Program.cs
└── OrderFlow.Api.csproj
```

---
Agora no OrderFlow, você deve:
1. Criar a pasta `Requests`.
2. Criar `CreateProductRequest.cs`.
3. Implementar as três propriedades com suas validações.
4. Revisar o código e entender cada atributo.

## Aprofundamento 1
### 1. CreateProductRequest vs. Product
```Text
Por que separar CreateProductRequest de uma futura classe Product, que representará o produto dentro do sistema?
```

Cliente envia:
```Json
{
  "name": "Teclado Gamer",
  "price": 150,
  "stock": 20
}
```
Esse é o `CreateProductRequest`: contém apenas as informações necessárias para solicitar a criação.

---
Mas internamente, nosso produto pode ter outras informações:
```C#
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public DateTime CreatedAt { get; set; }
}
```

Perceba a diferença:
|CreateProductRequest	|Product|
|:---|:---|
|Name	|Id|
|Price	|Name|
|Stock	|Price|
|	|Stock|
|	|CreatedAt|

O cliente não precisa enviar `Id` ou `CreatedAt`. O próprio sistema pode gerar essas informações.

---
### 2. Por que essa separação é importante?
- **Segurança**: o cliente não escolhe livremente campos internos, como o identificador.
- **Organização**: cada classe possui uma responsabilidade clara.
- **Flexibilidade**: podemos modificar a estrutura interna sem necessariamente alterar o contrato da API.
- **Validação**: podemos estabelecer regras específicas para os dados recebidos.

Esse padrão faz parte de uma abordagem conhecida como **DTO (Data Transfer Object)**.

## Revisão 1
### 1. Revisão do `CreateProductRequest`
Seu arquivo deve estar semelhante a:
```C#
using System.ComponentModel.DataAnnotations;

public class CreateProductRequest
{
    [Required]
    public string Name { get; set; }

    [Range(0.01, 999999999)]
    public decimal Price { get; set; }

    [Range(0, 100)]
    public int Stock { get; set; }
}
```

Confira:
- Os atributos estão acima das propriedades?
- `Price` está como decimal?
- `Stock` está como int?
- A classe está dentro da pasta `Requests`?

<br>
<div align="center">

| [Voltar à pasta](Aula01.md/..) | [Próxima aula](Aula01.md/../Aula02.md) |
|--------------------------------|----------------------------------------|
  
</div>
