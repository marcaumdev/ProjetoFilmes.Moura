using FilmesMoura1.WebAPI.BdContextFilme;
using FilmesMoura1.WebAPI.Interfaces;
using FilmesMoura1.WebAPI.Models;

namespace FilmesMoura1.WebAPI.Repositories;

public class FilmeRepository : IFilmeRepository
{
    private readonly FilmeContext _context;

    public FilmeRepository(FilmeContext context)
    {
        _context = context;
    }

    public void AtualizarIdCorpo(Filme filmeAtualizado)
    {
        throw new NotImplementedException();
    }

    public void AtualizarIdUrl(Guid Id, Filme filmeAtualizado)
    {
        throw new NotImplementedException();
    }

    public Filme BuscarPorId(Guid Id)
    {
        throw new NotImplementedException();
    }

    public void Cadastrar(Filme novoFilme)
    {
        try
        {
            novoFilme.IdFilme = Guid.NewGuid().ToString();

            _context.Filmes.Add(novoFilme);
            _context.SaveChanges();
        }
        catch (Exception)
        {

            throw;
        }
    }

    public void Deletar(Guid Id)
    {
        throw new NotImplementedException();
    }

    public List<Filme> Listar()
    {
        throw new NotImplementedException();
    }
}
