# Projeto Geral

API em C# e ASP.NET Core (.NET 10) para validar CPF e e-mail e gerenciar cadastros de pessoas com interesses. Os endpoints começam com `/api/v1` e seguem o padrão REST, como indicado na arquitetura de referencia da Caixa.

## Como rodar localmente

Com o SDK do .NET 10 instalado, execute na raiz do repositório:

```powershell
dotnet run --project ./projeto-geral/projeto-geral.csproj --launch-profile http
```

Com a API rodando no perfil `http`, abra o [Swagger UI](http://localhost:8080/swagger/index.html) para testar os endpoints ou consulte o [documento OpenAPI](http://localhost:8080/openapi/v1.json).

No Visual Studio, abra `projeto-geral.slnx`, selecione `projeto-geral` como projeto de inicialização e execute com o perfil `http`.

Os cadastros usam o EF Core InMemory. Eles ficam disponíveis entre requisições e são descartados quando a aplicação encerra.

## Endpoints

| Método | Rota | Operação |
| --- | --- | --- |
| `POST` | `/api/v1/validacoes` | Valida CPF e e-mail e retorna o resultado de cada campo. |
| `POST` | `/api/v1/pessoas` | Cadastra uma pessoa. Retorna `201 Created` ou `409 Conflict` se o CPF já estiver cadastrado. |
| `GET` | `/api/v1/pessoas` | Lista as pessoas cadastradas e seus interesses. |
| `GET` | `/api/v1/pessoas/{cpf}` | Busca uma pessoa pelo CPF. Retorna `404 Not Found` se ela não existir. |
| `DELETE` | `/api/v1/pessoas/{cpf}` | Exclui a pessoa e seus interesses. Retorna `204 No Content` ou `404 Not Found`. |

Exemplo de corpo para cadastrar uma pessoa:

```json
{
  "cpf": "529.982.247-25",
  "nome": "Ana",
  "idade": 28,
  "interesses": ["Leitura", "Música"]
}
```

O CPF é a chave primária de `Pessoa` e a chave estrangeira em `PessoaInteresse`. Cada vínculo tem um ID próprio, então um interesse pode aparecer mais de uma vez. Envie `[]` para cadastrar uma pessoa sem interesses.

## Decisões de validação

As **Data Annotations** mantêm as regras de entrada próximas dos campos nos DTOs. Com `[ApiController]`, o ASP.NET Core valida o corpo antes de executar a ação e responde com `400 Bad Request` e os erros por campo quando uma regra falha.

- Em `ValidacaoRequestDto`, `[RegularExpression]` exige a máscara `000.000.000-00` para o CPF. Para o e-mail, exige um único `@`, texto dos dois lados, ausência de espaços e o sufixo `.com` em minúsculas.
- No endpoint de validação, os campos são opcionais. Valores nulos ou vazios chegam ao serviço e recebem `"inválido"`. Um CPF com a máscara correta e dígitos verificadores incorretos também recebe `"inválido"` em uma resposta `200 OK`.
- No cadastro, `required` exige a presença das propriedades no JSON e `[Required]` valida os campos obrigatórios. `[StringLength]` limita o nome a 100 caracteres e `[Range]` aceita idades de 0 a 120 anos, inclusive. O DTO implementa `IValidatableObject` para rejeitar itens de interesse nulos, vazios ou compostos só de espaços.

Em `POST /api/v1/pessoas`, as Data Annotations conferem o formato do CPF. Em seguida, o `PessoasController` chama `ValidacaoService.ValidarCpf` para verificar os dois dígitos e rejeitar sequências de dígitos iguais. Se o CPF falhar nessa etapa, a API retorna `400 Bad Request` no campo `Cpf`. O controller só chama `PessoasService.Criar` depois que o CPF passa pelas duas verificações.

## Testes automatizados

```powershell
dotnet test ./projeto-geral.slnx
```

Os testes de integração xUnit iniciam a API em memória e exercitam o endpoint de validação, incluindo os resultados por campo e os erros de formato.

## Evoluções previstas

- **Edição de publicações.** Adicionar um endpoint `PUT` para modificar publicações existentes.
- **Autenticação JWT e autorização por papel.** Validar o token e usar políticas baseadas nas roles para definir quais endpoints cada perfil pode acessar. Uma divisão inicial seria `Leitor` para consulta, `Operador` para cadastro e validação, e `Administrador` para exclusão. A política final deve refletir quem pode consultar os dados de pessoas.
