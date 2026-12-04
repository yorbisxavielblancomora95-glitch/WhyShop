using System;

namespace WhyShop.Pagos
{
    public abstract class EstrategiaPagoBase : IEstrategiaPago
    {
        public abstract string NombreMetodo { get; }
        protected abstract string PrefijoCodigo { get; }

        public ResultadoPago ProcesarPago(decimal monto)
        {
            if (monto <= 0)
            {
                return new ResultadoPago(false, "Error: El monto a pagar debe ser mayor a cero.", monto);
            }

            string? errorValidacion = ValidarDatosEspecificos();
            if (errorValidacion != null)
            {
                return new ResultadoPago(false, errorValidacion, monto);
            }

            string codigo = GenerarCodigoTransaccion();
            return new ResultadoPago(true, ObtenerMensajeAprobacion(), monto, codigo);
        }

        protected abstract string? ValidarDatosEspecificos();
        protected abstract string ObtenerMensajeAprobacion();

        private string GenerarCodigoTransaccion()
        {
            return $"{PrefijoCodigo}-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}";
        }
    }
}