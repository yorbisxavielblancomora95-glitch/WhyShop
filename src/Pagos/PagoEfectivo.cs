namespace WhyShop.Pagos
{
    public class PagoEfectivo : EstrategiaPagoBase
    {
        private readonly decimal _montoRecibido;

        public override string NombreMetodo => "Pago en Efectivo";
        protected override string PrefijoCodigo => "EFEC";

        public PagoEfectivo(decimal montoRecibido)
        {
            _montoRecibido = montoRecibido;
        }

        protected override string? ValidarDatosEspecificos()
        {
            if (_montoRecibido <= 0)
            {
                return "Alerta: El monto recibido en efectivo debe ser mayor a cero.";
            }

            return null;
        }

        protected override string ObtenerMensajeAprobacion()
        {
            return $"Pago aprobado con {NombreMetodo} (recibido: {_montoRecibido:F2}).";
        }
    }
}