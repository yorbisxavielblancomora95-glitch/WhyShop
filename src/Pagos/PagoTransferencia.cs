namespace WhyShop.Pagos
{
    public class PagoTransferencia : EstrategiaPagoBase
    {
        private readonly string _numeroCuenta;
        private readonly string _banco;

        public override string NombreMetodo => "Transferencia Bancaria";
        protected override string PrefijoCodigo => "TRANS";

        public PagoTransferencia(string numeroCuenta, string banco)
        {
            _numeroCuenta = numeroCuenta;
            _banco = banco;
        }

        protected override string? ValidarDatosEspecificos()
        {
            if (string.IsNullOrWhiteSpace(_numeroCuenta) || _numeroCuenta.Length < 8)
            {
                return "Alerta: Número de cuenta inválido. Verifica los datos bancarios.";
            }

            return null;
        }

        protected override string ObtenerMensajeAprobacion()
        {
            return $"Transferencia aprobada desde {_banco} con {NombreMetodo}.";
        }
    }
}