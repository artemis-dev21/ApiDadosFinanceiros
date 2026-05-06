using ApiDadosFinanceiros.Model;

namespace ApiDadosFinanceiros.Service
{
    public interface IDadosInterface
    {
        Task<IEnumerable<ModelDadosFinanceiros>> GetDados();
    }
}
