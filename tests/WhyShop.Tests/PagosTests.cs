using Xunit;
using WhyShop.Pagos;

namespace WhyShop.Tests
{
    public class PagosTests
    {
        [Fact]
        public void PagoTarjeta_DatosValidos_DebeAprobarPago()
        {
            var estrategia = new PagoTarjeta("4532123456789012", "Gabriel Jimenez");
            var resultado = estrategia.ProcesarPago(1500.00m);

            Assert.True(resultado.Exitoso);
            Assert.StartsWith("TARJ-", resultado.CodigoTransaccion);
            Assert.Equal(1500.00m, resultado.Monto);
        }

       
        [Fact]
        public void PagoTarjeta_ConLetras_DebeRechazarPago()
        {
            var estrategia = new PagoTarjeta("1234ABCD5678EFGH", "Raylin Ortiz");
            var resultado = estrategia.ProcesarPago(500.00m);

            Assert.False(resultado.Exitoso);
            Assert.Equal(string.Empty, resultado.CodigoTransaccion);
        }

        [Fact]
        public void PagoTarjeta_MontoCero_DebeRechazarPago()
        {
            var estrategia = new PagoTarjeta("4532123456789012", "Ariel Perez");
            var resultado = estrategia.ProcesarPago(0m);

            Assert.False(resultado.Exitoso);
            Assert.Contains("mayor a cero", resultado.Mensaje);
        }

       
        [Fact]
        public void PagoTransferencia_DatosValidos_DebeAprobarPago()
        {
            var estrategia = new PagoTransferencia("00123456789", "Banreservas");
            var resultado = estrategia.ProcesarPago(2500.00m);

            Assert.True(resultado.Exitoso);
            Assert.StartsWith("TRANS-", resultado.CodigoTransaccion);
        }

      
        [Fact]
        public void ProcesadorPagos_CambioDeEstrategia_DebeProcesarAmbosMetodos()
        {
            var procesador = new ProcesadorPagos(new PagoTarjeta("4532123456789012", "Xavier Blanco"));
            var resTarjeta = procesador.EjecutarPago(1000.00m);

            procesador.EstablecerEstrategia(new PagoTransferencia("00987654321", "Banco Popular"));
            var resTransferencia = procesador.EjecutarPago(3200.00m);

            Assert.True(resTarjeta.Exitoso);
            Assert.StartsWith("TARJ-", resTarjeta.CodigoTransaccion);
            Assert.True(resTransferencia.Exitoso);
            Assert.StartsWith("TRANS-", resTransferencia.CodigoTransaccion);
        }

        
        [Fact]
        public void PagoTransferencia_CuentaInvalida_DebeRechazarPago()
        {
            var estrategia = new PagoTransferencia("123", "Banreservas");
            var resultado = estrategia.ProcesarPago(1200.00m);

            Assert.False(resultado.Exitoso);
            Assert.Equal(string.Empty, resultado.CodigoTransaccion);
        }

      
        [Fact]
        public void PagoTransferencia_MontoCero_DebeRechazarPago()
        {
            var estrategia = new PagoTransferencia("00123456789", "Banreservas");
            var resultado = estrategia.ProcesarPago(0m);

            Assert.False(resultado.Exitoso);
            Assert.Contains("mayor a cero", resultado.Mensaje);
        }

        // Pago en efectivo con monto valido (Validacion CI)
        [Fact]
        public void PagoEfectivo_DatosValidos_DebeAprobarPago()
        {
            var estrategia = new PagoEfectivo(1000.00m);
            var resultado = estrategia.ProcesarPago(850.00m);

            Assert.True(resultado.Exitoso);
            Assert.StartsWith("EFEC-", resultado.CodigoTransaccion);
        }
    }
}