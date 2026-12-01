# Implementação, Aprofundamento e Revisão - Parte 2
Antes de continuar, certifique-se de que seu `Program.cs` contenha as seguintes informações:

|Código|	Responsabilidade|
|:---|:---|
|`WebApplication.CreateBuilder(args)`|	Prepara a configuração da aplicação.|
|`builder.Services.AddOpenApi()`	|Registra o serviço de geração do documento OpenAPI.|
|`builder.Build()`	|Constrói a aplicação.|
|`app.MapGet(...)`|	Define um endpoint HTTP GET.|
|`app.Run()`	|Inicia a aplicação.|

Exemplo:
```C#
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/api/status", () =>
{
    return Results.Ok(new
    {
        application = "OrderFlow",
        status = "Online",
        message = "A API está funcionando!"
    });
});

app.Run();
```

> Uma pequena correção conceitual: `AddOpenApi()` gera a documentação **OpenAPI**, mas não significa necessariamente que você tenha uma interface **Swagger** disponível. São coisas diferentes.

## Implementação 2
Vamos adicionar o primeiro endpoint de produtos: `POST /api/products`.

Ele deverá receber um `CreateProductRequest`, validar os dados e retornar uma resposta adequada.

> Importante: como estamos utilizando **Minimal APIs**, precisamos configurar a validação explicitamente ou utilizar os recursos de validação disponíveis na versão do ASP.NET Core.

Como o **OrderFlow** utiliza **.NET 10** e **Minimal APIs**, temos um recurso interessante: o próprio ASP.NET Core consegue executar as validações das Data Annotations automaticamente, antes de entrar no endpoint. Por isso, vamos habilitá-lo.

---
### Passo 1 - Registrar o serviço de validação
No `Program.cs`, adicione:
```C#
builder.Services.AddValidation();
```

Logo após de:
```C#
builder.Services.AddOpenApi();
```

Deve ficar assim seu início:
```C#
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddValidation();

var app = builder.Build();
```

O que fizemos?
- `AddOpenApi()`: registra a geração da documentação da API.
- `AddValidation()`: habilita o mecanismo de validação para nossas Minimal APIs.

Sem esse registro, no .NET 10, as Data Annotations do nosso modelo não serão executadas automaticamente pelo pipeline de validação das Minimal APIs.

---
### Passo 2 - Entender o fluxo
Ao criar o endpoint, teremos o seguinte comportamento:
```mermaid
sequenceDiagram
  participant Post as POST /api/products
  participant Model as Model Binding
  participant V as Validação

  Post->>Model: Realiza requisição
  Note right of Model: Cria CreateProductRequest
  Model->>V: validação automática
  alt Dados válidos
      V-->>Post: Executa o endpoint
  else Dados inválidos
      V-->>Post: Retorna 400
  end
```

Com isso, agora:
1. Adicione `builder.Services.AddValidation();`.
2. Salve o arquivo.
3. Execute o projeto para confirmar que a configuração está funcionando.

---
### Passo 3 - Criando o `POST /api/products`
Abra seu `Program.cs` e, `antes de app.Run()`, adicione:
```C#
app.MapPost("/api/products", (CreateProductRequest request) =>
{
    return Results.Created("/api/products/1", request);
});
```

Vamos entender cada parte:
- `MapPost`: registra um endpoint que recebe requisições **HTTP POST**.
- `/api/products`: caminho utilizado pelo cliente.
- `CreateProductRequest request`: recebe os dados enviados no Body.
- `Results.Created`: retorna HTTP 201 Created, indicando que um recurso foi criado.

> Atenção: por enquanto, iremos apenas simular a criação. Ainda não temos banco de dados nem persistência. O identificador `1` também é provisório.

---
### Passo 4 - Como testar?
Para isso, iremos utilizar a interface do Scalar:

#### Passo 4.1 - Instale o pacote do Scalar no PowerShell do .NET CLI:
```PowerShell
dotnet add package Scalar.AspNetCore
```

#### Passo 4.2 - Adicione o `using` e mapeie a interface no `Program.cs`:
```C#
using OrderFlow.Api.Requests;
using Scalar.AspNetCore;

// ... dentro do if (app.Environment.IsDevelopment())
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}
```

#### Passo 4.3 - Envie o POST pelo navegador:
- Rode a aplicação (`dotnet run`) e abra `https://localhost:<SUA_PORTA>/scalar/v1` (ajuste para a porta exibida no terminal).
- No menu, procure e clique em `POST /api/products`.
- Clique no botão **Test Request** (Testar requisição).
- Na aba Body, preencha o `JSON` conforme os campos a seguir:
```Json
{
  "name": "Teclado Gamer",
  "price": 150,
  "stock": 20
}
```
O retorno esperado é: `201 Created`.

Quando enviamos os dados válidos, recebemos:
- `Status`: 201 Created.
- `Body`: o objeto recebido (CreateProductRequest).
- `Location`: o caminho do recurso criado, neste exemplo /api/products/1.

> Observação: nosso endpoint ainda não salva nada. Estamos simulando a criação. Portanto, o `ID 1` é fixo e o produto ainda não existe efetivamente no sistema.

---
Teste agora com: 
```Json
{
  "name": "",
  "price": -50,
  "stock": 150
}
```
O retorno esperado é: `400 Bad Request`. 

Nesse caso, o ASP.NET Core executa as validações e retorna os erros encontrados:
- `Name`: obrigatório.
- `Price`: deve ser maior ou igual a 0.01.
- `Stock`: deve estar entre 0 e 100.

> O endpoint nem chega a executar seu corpo quando a validação automática rejeita a requisição.

<br>
<div align="center">

| [Voltar à pasta](Aula02.md/..) | [Aula anterior](Aula02.md/../Aula01.md) | [Próximo dia](Aula02.md/../../Dia007) |
|--------------------------------|-----------------------------------------|----------------------------------------|
  
</div>
