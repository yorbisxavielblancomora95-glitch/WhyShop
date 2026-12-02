using System.Diagnostics;
using Xunit;
using Xunit.Abstractions;
using WhyShop.Pagos;

namespace WhyShop.Tests
{
    public class RendimientoTests
    {
        private readonly ITestOutputHelper _output;

        public RendimientoTests(ITestOutputHelper output)
        {
            _output = output;
        }

        [Fact]
        public void ProcesadorPagos_Carga10000Transacciones_DebeResponderRapido()
        {
            int totalTransacciones = 10000;
            var procesador = new ProcesadorPagos(new PagoTarjeta("4532123456789012", "Carlos Perez"));
            var sw = Stopwatch.StartNew();

            for (int i = 0; i < totalTransacciones; i++)
            {
                var res = procesador.EjecutarPago(1500.00m);
                Assert.True(res.Exitoso);
            }

            sw.Stop();
            double promedioMs = (double)sw.ElapsedMilliseconds / totalTransacciones;
            double tps = totalTransacciones / sw.Elapsed.TotalSeconds;

            _output.WriteLine($"Transacciones ejecutadas: {totalTransacciones}");
            _output.WriteLine($"Tiempo total: {sw.ElapsedMilliseconds} ms");
            _output.WriteLine($"Promedio por transaccion: {promedioMs:F4} ms");
            _output.WriteLine($"Rendimiento (TPS): {tps:F0} transacciones/seg");

            Assert.True(sw.ElapsedMilliseconds < 2000);
        }
    }
}