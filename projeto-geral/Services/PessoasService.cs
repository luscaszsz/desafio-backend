using Microsoft.EntityFrameworkCore;
using projeto_geral.Data;
using projeto_geral.Dtos;
using projeto_geral.Models;

namespace projeto_geral.Services;

public class PessoasService(PessoasDbContext banco)
{
    public PessoaResponseDto[] Listar()
    {
        // A listagem é somente leitura, então o EF pode carregar as pessoas sem rastrear mudanças.
        // Include traz os interesses junto com cada pessoa.
        var pessoas = banco.Pessoas.AsNoTracking().Include(pessoa => pessoa.Interesses)
            .OrderBy(pessoa => pessoa.Cpf).ToList();
        return pessoas.Select(ParaDto).ToArray();
    }

    public PessoaResponseDto? Buscar(string cpf)
    {
        var pessoa = BuscarComInteresses(cpf);
        // O controller converte a ausência da pessoa em HTTP 404.
        return pessoa is null ? null : ParaDto(pessoa);
    }

    public PessoaResponseDto? Criar(CriarPessoaDto dados)
    {
        // O controller devolve HTTP 409 se o CPF já estiver cadastrado.
        if (banco.Pessoas.Any(pessoa => pessoa.Cpf == dados.Cpf))
        {
            return null;
        }

        var pessoa = new Pessoa { Cpf = dados.Cpf, Nome = dados.Nome, Idade = dados.Idade };
        AplicarDados(pessoa, dados);
        // Add registra a pessoa e seus interesses no contexto. SaveChanges grava os dados.
        banco.Pessoas.Add(pessoa);
        banco.SaveChanges();
        return ParaDto(pessoa);
    }

    public PessoaResponseDto? Atualizar(string cpf, DadosPessoaDto dados)
    {
        var pessoa = BuscarComInteresses(cpf);
        if (pessoa is null)
        {
            return null;
        }

        // Como a pessoa foi carregada com rastreamento, o EF detecta as alterações ao salvar.
        AplicarDados(pessoa, dados);
        banco.SaveChanges();
        return ParaDto(pessoa);
    }

    public bool Excluir(string cpf)
    {
        var pessoa = BuscarComInteresses(cpf);
        if (pessoa is null)
        {
            return false;
        }

        // A exclusão em cascata remove também os interesses carregados.
        banco.Pessoas.Remove(pessoa);
        banco.SaveChanges();
        return true;
    }

    private Pessoa? BuscarComInteresses(string cpf)
    {
        return banco.Pessoas.Include(pessoa => pessoa.Interesses)
            .SingleOrDefault(pessoa => pessoa.Cpf == cpf);
    }

    private static void AplicarDados(Pessoa pessoa, DadosPessoaDto dados)
    {
        pessoa.Nome = dados.Nome.Trim();
        pessoa.Idade = dados.Idade;

        // Remove espaços nas pontas e elimina interesses duplicados.
        var interesses = dados.Interesses.Select(interesse => interesse.Trim()).ToHashSet(StringComparer.Ordinal);
        // Preserva os vínculos em comum. Só remove os ausentes e adiciona os novos.
        pessoa.Interesses.RemoveAll(item => !interesses.Contains(item.Interesse));
        foreach (var interesse in interesses.Except(pessoa.Interesses.Select(item => item.Interesse)))
        {
            pessoa.Interesses.Add(new PessoaInteresse { Cpf = pessoa.Cpf, Interesse = interesse });
        }
    }

    private static PessoaResponseDto ParaDto(Pessoa pessoa)
    {
        // A resposta expõe os interesses como uma lista de textos em ordem consistente.
        return new PessoaResponseDto(pessoa.Cpf, pessoa.Nome, pessoa.Idade,
            pessoa.Interesses.Select(item => item.Interesse).Order(StringComparer.Ordinal).ToArray());
    }
}
