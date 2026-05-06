using ApiDadosFinanceiros.Model;
using Dapper;
using Npgsql;

namespace ApiDadosFinanceiros.Service
{
    public class DadosFinanceirosService : IDadosInterface
    {
        private readonly IConfiguration _configuration;
        private readonly string _conectionString;
        public DadosFinanceirosService(IConfiguration configuration) 
        { 
            _configuration = configuration;
            _conectionString = _configuration.GetConnectionString("Postgres");
            
            //aqui recebo a injeção de dependencia
        }

        public async Task<IEnumerable<ModelDadosFinanceiros>> GetDados()
        {

            var sql = @"SELECT id, indicador, data::timestamp AS data, valor 
                        FROM dados_financeiros
                        ORDER BY data";

            try
            {
                using var conexao = new NpgsqlConnection(_conectionString);
                var dados = await conexao.QueryAsync<ModelDadosFinanceiros>(sql);
                //apos execuar a query, o dapper mapeia os resultados com o model
                return dados;
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao buscar dados", ex);
            }

        }
    }
}
