namespace ApiDadosFinanceiros.Model
{
    public class ModelDadosFinanceiros
    {
        public int id { get; set; }
        public string indicador { get; set; }
        public DateTime data { get; set; }
        public decimal valor { get; set; }
    }
}
