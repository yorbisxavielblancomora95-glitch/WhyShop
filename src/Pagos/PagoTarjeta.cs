using System.Linq;

namespace WhyShop.Pagos
{
    public class PagoTarjeta : EstrategiaPagoBase
    {
        private readonly string _numeroTarjeta;
        private readonly string _titular;

        public override string NombreMetodo => "Tarjeta de Crédito/Débito";
        protected override string PrefijoCodigo => "TARJ";

        public PagoTarjeta(string numeroTarjeta, string titular)
        {
            _numeroTarjeta = numeroTarjeta;
            _titular = titular;
        }

        protected override string? ValidarDatosEspecificos()
        {
            if (!EsNumeroTarjetaValido(_numeroTarjeta))
            {
                return "Alerta: Número de tarjeta inválido. Debe contener exactamente 16 dígitos.";
            }

            return null;
        }

        protected override string ObtenerMensajeAprobacion()
        {
            return $"Pago aprobado para {_titular} con {NombreMetodo}.";
        }

        private static bool EsNumeroTarjetaValido(string numero)
        {
            return !string.IsNullOrWhiteSpace(numero)
                && numero.Length == 16
                && numero.All(char.IsDigit);
        }
    }
}