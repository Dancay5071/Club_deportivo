using Club_deportivo;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Club_deportivo
{
    public class Persona{
        private string nombre;
        private int dni;

        protected string Nombre{
            get => nombre;
            private set => nombre = value;
        }

        protected int Dni{
            get => dni;
            private set => dni = value;
        }

        public bool FichaMedica { get; set; }
       
        public Persona(string nombre, int dni){
            this.nombre = nombre;
            this.dni = dni;
            this.FichaMedica = false; 
        }
        protected void AgregarPersona(){
            Console.WriteLine($"[Persona] Se ha agregado una nueva persona: {Nombre}.");
        }
    }

    public class Socio : Persona
    {
        public int IdSocio { get; set; }
        private bool carnet;
        private bool estadoSocio;

        public List<Actividad> ActividadesInscritas { get; } = new List<Actividad>();
        public List<Cuota> Cuotas { get; } = new List<Cuota>();
        public Socio(string nombre, int dni, int idSocio) : base(nombre, dni)
        {
            this.IdSocio = idSocio;
            this.carnet = false;
            this.estadoSocio = true;
            this.AgregarPersona();
            Console.WriteLine($"[Socio] El socio {Nombre} ha sido registrado con ID {IdSocio}.");
        }

        public bool ActualizarCarnet()
        {
            this.carnet = true;
            Console.WriteLine($"[Socio] Carnet actualizado/entregado para el socio {IdSocio}.");
            return this.carnet;
        }

        public void PagarCuota(Cuota cuota)
        {
            if (Cuotas.Contains(cuota))
            {
                cuota.RegistrarPago();
                this.estadoSocio = true;
                Console.WriteLine($"[Socio] El socio {Nombre} ha pagado la cuota #{cuota.IdCuota}.");
            }
        }
    }
    public class NoSocio : Persona
    {
        private int idNoSocio;
        public int IdNoSocio
        {
            get => idNoSocio;
            private set => idNoSocio = value;
        }

        public List<Actividad> ActividadesAsistidas { get; } = new List<Actividad>();

        public NoSocio(string nombre, int dni, int idNoSocio) : base(nombre, dni)
        {
            this.idNoSocio = idNoSocio;
            this.AgregarPersona();
            Console.WriteLine($"[NoSocio] El no socio {Nombre} ha sido registrado con ID {IdNoSocio}.");
        }

        public PagoEventual PagarActividad(Actividad actividad, decimal montoPago)
        {
            Console.WriteLine($"[NoSocio] El no socio {Nombre} ha pagado la actividad: {actividad.Nombre}.");
            ActividadesAsistidas.Add(actividad);
            return new PagoEventual(this.IdNoSocio, montoPago);
        }
    }
    public class Cuota{
        
        private int idCuota;
        private int idSocio; 
        private DateTime fechaPago;

        public DateTime FechaVencimiento { get; set; }
        public decimal Monto { get; set; }

        public int IdCuota => idCuota;
        public int IdSocio => idSocio;
        public DateTime FechaPago => fechaPago;

        public Cuota(int idCuota, int idSocio, DateTime fechaVencimiento, decimal monto){
            this.idCuota = idCuota;
            this.idSocio = idSocio;
            this.FechaVencimiento = fechaVencimiento;
            this.Monto = monto;
            this.fechaPago = DateTime.MinValue;
        }

        public void RegistrarPago()
        {
            this.fechaPago = DateTime.Now;
        }

        public static List<Cuota> ListarVencimientos(List<Cuota> todasLasCuotas, DateTime fechaLimite)
        {
            return todasLasCuotas.Where(c => c.FechaVencimiento < fechaLimite && c.fechaPago == DateTime.MinValue).ToList();
        }
    }
    public class Actividad
    {

        private int idActividad;
        public string Nombre { get; set; }
        public decimal Costo { get; set; }

        public Actividad(int idActividad, string nombre, decimal costo)
        {
            this.idActividad = idActividad;
            this.Nombre = nombre;
            this.Costo = costo;
        }

        public double ObtenerCosto()
        {
            return (double)Costo;
        }

    }
    public class PagoEventual{
        
        public int IdPago { get; set; } 
        private int idNoSocio; 

        public decimal Monto { get; set; }
        public DateTime FechaPago { get; set; }

        private static int nextId = 1;

        public PagoEventual(int idNoSocio, decimal monto)
        {
            this.IdPago = nextId++;
            this.idNoSocio = idNoSocio;
            this.Monto = monto;
            this.FechaPago = DateTime.Now;
            Console.WriteLine($"[PagoEventual] Pago #{IdPago} registrado por NoSocio #{idNoSocio} por ${Monto}.");
        }
    }
}
