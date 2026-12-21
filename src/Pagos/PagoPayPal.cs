namespace WhyShop.Pagos
{
    public class PagoPayPal : EstrategiaPagoBase
    {
        private readonly string _correo;

        public override string NombreMetodo => "PayPal";
        protected override string PrefijoCodigo => "PPAL";

        public PagoPayPal(string correo)
        {
            _correo = correo;
        }

        protected override string? ValidarDatosEspecificos()
        {
            if (string.IsNullOrWhiteSpace(_correo) || !_correo.Contains("@"))
            {
                return "Alerta: El correo de PayPal no es válido.";
            }

            return null;
        }

        protected override string ObtenerMensajeAprobacion()
        {
            return $"Pago aprobado con {NombreMetodo} para la cuenta {_correo}.";
        }
    }
}