using System;

namespace Practica_1
{
    class Program
    {
        static void Main(string[] args)
        {
           
            Console.WriteLine("Calculo de cobro estacionamiento");

            // Obtencion de datos
            TimeSpan Horaentrada = ObtenerHoraValida("Ingrese la hora de entrada (HH:mm): ");
            TimeSpan Horasalida = ObtenerHoraValida("Ingrese la hora de salida (HH:mm): ");

            // Validacion de hora correcta
            if (Horasalida <= Horaentrada)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n[Error] La hora de salida debe ser posterior a la hora de entrada.");
                Console.ResetColor();
                return;
            }

            // Procesamiento de Datos
            TimeSpan Tiempototal = Horasalida - Horaentrada;
            int Horasacobrar = CalcularHorasACobrar(Tiempototal);
            decimal Montototal = DeterminarCobro(Horasacobrar);

            // Resultados
            MostrarRecibo(Tiempototal, Horasacobrar, Montototal);
        }

     
      
       private static TimeSpan ObtenerHoraValida(string Mensaje)
        {
            TimeSpan Horaresultado;
            bool Esvalido = false;

            do
            {
                Console.Write(Mensaje);
                string Entrada = Console.ReadLine();

               
                if (TimeSpan.TryParse(Entrada, out Horaresultado) && Horaresultado.Days == 0)
                {
                    Esvalido = true;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("[Alerta] Formato inválido. Use el formato de 24 horas (Ej: 08:30 o 14:15).");
                    Console.ResetColor();
                }
            } while (!Esvalido);

            return Horaresultado;
        }

        
        private static int CalcularHorasACobrar(TimeSpan Tiempototal)
        {
            
            return (int)Math.Ceiling(Tiempototal.TotalHours);
        }

        
        private static decimal DeterminarCobro(int Horas)
        {
            const decimal Tarifa_primera_hora = 30m;
            const decimal Tarifa_hora_adicional = 20m;
            const decimal Tarifa_fija_dia = 180m;
            const int Limite_horas_tarifa_fija = 8;

            // Si supera las 8 horas se aplica una tarifa sin modificar
            if (Horas > Limite_horas_tarifa_fija)
            {
                return Tarifa_fija_dia;
            }

            // Menor a 1 hora se cobra como 1 hora completa
            if (Horas <= 1)
            {
                return Tarifa_primera_hora;
            }

            
            int Horasadicionales = Horas - 1;
            return Tarifa_primera_hora + (Horasadicionales * Tarifa_hora_adicional);
        }

        
        private static void MostrarRecibo(TimeSpan Tiempototal, int Horascobradas, decimal Monto)
        {
            Console.WriteLine("\n=======================================");
            Console.WriteLine("RECIBO DE PAGO");
            Console.WriteLine("=======================================");
            Console.WriteLine($"Tiempo real de estancia: {Tiempototal.Hours} hrs y {Tiempototal.Minutes} min");
            Console.WriteLine($"Total de horas a cobrar: {Horascobradas} hrs");
            Console.WriteLine("---------------------------------------");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"TOTAL A PAGAR: ${Monto:F2}");
            Console.ResetColor();
            Console.WriteLine("=======================================\n");
        }
    }
}
