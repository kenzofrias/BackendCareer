# Validação de Dados
Imagine o cadastro de um produto no OrderFlow:
```Json
{
  "name": "",
  "price": -50,
  "stock": -10
}
```
O objeto pode ser criado, mas temos três problemas:
- `name`: está vazio.
- `price`: não pode ser negativo.
- `stock`: não pode ser negativo.

A validação serve justamente para verificar essas condições.

---

```Text
Mas em qual momento o sistema deveria verificar se esses dados são válidos: antes ou depois de criar o objeto desejado?
```
O objeto pode ser criado antes ou depois da validação. O que não deve acontecer é permitir que dados inválidos avancem para as próximas etapas do processamento.

Fluxo:
```mermaid
sequenceDiagram
  participant C as Cliente
  participant ASP as ASP .NET Core
  participant RN as Regras de Negocio

  C->>ASP: Requisição HTTP
  Note right of ASP: Model Binding associa JSON aos parâmetros
  ASP->>RN: validarDados()
  Note right of RN: Verifica se os dados atendem às regras
  Note right of RN: Continua processamento
```

Por exemplo:
- `name` não pode estar vazio.
- `price` não pode ser negativo.
- `stock` não pode ser negativo.

> Observação: `validação de entrada` e `validação de regras de negócio` podem acontecer em camadas diferentes. Vamos estudar essa separação posteriormente.

## Data Annotations
No C#, podemos utilizar atributos chamados **Data Annotations** para definir regras de validação nas propriedades de uma classe. Veja no exemplo a seguir:

```C#
using System.ComponentModel.DataAnnotations;

public class CreateProductRequest
{
    [Required]
    public string Name { get; set; }

    [Range(0.01, 999999)]
    public decimal Price { get; set; }

    [Range(0, 100000)]
    public int Stock { get; set; }
}
```

Entendendo:
| Atributo	| Responsabilidade|
|:---|:---:
|`[Required]`|	Exige um valor preenchido|
|`[Range]`	|Define um intervalo permitido|
|`[StringLength]`|	Limita o tamanho de um texto|
|`[EmailAddress]`|	Verifica o formato de um e-mail| 

> Observação: `[Required]` sozinho não garante que uma string contenha apenas espaços como entrada válida. Podemos tratar isso com validações adicionais.

## O que acontece quando a validação falha?
No cenário em que um cliente envie um preço negativo, a aplicação identifica o problema e pode responder:

> **Resposta HTTP -** `400 Bad Request`
> ```Json
> {
>   "errors": {
>     "Price": [
>       "The field Price must be between 0.01 and 999999."
>     ]
>   }
> }
> ```

O código `400 Bad Request` informa que a requisição possui dados inválidos ou não atende aos requisitos esperados.

No ASP.NET Core, o comportamento automático de validação depende do tipo de endpoint e da configuração utilizada. Vamos estudar isso quando chegarmos à implementação.

## Diferença: validação não é apenas Data Annotations
Exemplo:
```Json
{
  "name": "Teclado",
  "price": 150,
  "stock": 500
}
```

Todos os campos respeitam nossas validações anteriores.

Porém, suponha que o OrderFlow tenha uma regra adicional:
```Text
Um produto não pode ter estoque superior a 100 unidades no momento do cadastro.
```

Nesse caso, precisamos validar uma regra que pode envolver o funcionamento do negócio, não apenas o formato ou intervalo de uma propriedade.

Essa distinção será importante:
- **Validação dos dados:** verifica se os valores recebidos são aceitáveis.
- **Regras de negócio:** verifica se a operação faz sentido dentro do funcionamento do sistema.

<br>
<div align="center">

| [Voltar à pasta](Aula01.md/..) | [Próximo dia](Aula01.md/../../Dia006) |
|--------------------------------|---------------------------------------|
  
</div>
