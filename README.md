# Projeto Geral

API em C# e ASP.NET Core (.NET 10) para validar CPF e e-mail e gerenciar cadastros de pessoas com interesses. Os endpoints começam com `/api/v1` e seguem o padrão REST, como indicado na arquitetura de referencia da Caixa.

## Como rodar localmente

Com o SDK do .NET 10 instalado, abra no PowerShell a pasta que contém `projeto-geral.slnx`. Depois execute:

```powershell
dotnet run --project .\projeto-geral\projeto-geral.csproj --launch-profile http
```

É possivel utilizar http://localhost:8080/swagger/index.html para testar os endpoints ou algum serviço de testes como Postman.

Pelo Visual Studio, selecione `projeto-geral` como projeto de inicialização e execute.

Os cadastros usam o EF Core InMemory. Eles ficam disponíveis entre requisições e são descartados quando a aplicação encerra.

### Compilar com `dotnet build` e executar a DLL

Na pasta que contém `projeto-geral.slnx`, execute:

```powershell
dotnet build .\projeto-geral\projeto-geral.csproj -c Debug
cd .\projeto-geral\bin\Debug\net10.0
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet .\projeto-geral.dll --urls http://localhost:8080
```

A API fica disponível em `http://localhost:8080`. O ambiente `Development` habilita o [Swagger](http://localhost:8080/swagger/index.html).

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

O CPF é a chave primária de `Pessoa` e a chave estrangeira em `PessoaInteresse`. Cada vínculo tem um ID próprio. Envie `[]` para cadastrar uma pessoa sem interesses.

## Decisões de validação

As **Data Annotations** mantêm as regras de entrada. Com `[ApiController]`, o Core valida o corpo antes de executar a ação e responde com `400 Bad Request` e os erros por campo quando uma regra falha.

- Em `ValidacaoRequestDto`, `[RegularExpression]` mapeia mascaras para cpf e email.
- No endpoint de validação, os campos são opcionais. Valores nulos ou vazios chegam ao serviço e recebem `"inválido"`. Um CPF com a máscara correta e dígitos verificadores incorretos também recebe `"inválido"` em uma resposta `200 OK`.
- No cadastro de pessoa `[StringLength]` limita o nome a 100 caracteres e `[Range]` aceita idades de 0 a 120 anos. O DTO implementa `IValidatableObject` para rejeitar interesse nulos, vazios ou compostos só de espaços.

Em `POST /api/v1/pessoas`, as Data Annotations conferem o formato do CPF. Em seguida, o `PessoasController` chama `ValidacaoService.ValidarCpf` digito e numeros iguais. Se o CPF falhar nessa etapa, a API retorna `400 Bad Request` no campo `Cpf`. O controller só chama `PessoasService.Criar` depois que o CPF passa pelas duas verificações.

## Testes automatizados

```powershell
dotnet test ./projeto-geral.slnx
```

## Evoluções previstas

- **Edição de publicações.** Adicionar um endpoint `PUT` para modificar publicações existentes.
- **Melhorar documentação OpenApi.** Adicionar exemplos válidos e descrição de endpoints.
- **Melhorar retornos de erro.**
- **Autenticação JWT e autorização por papel.** Validar o token e usar políticas baseadas nas roles para definir quais endpoints cada perfil pode acessar. Uma divisão inicial seria `Leitor` para consulta, `Operador` para cadastro e validação, e `Administrador` para exclusão.
