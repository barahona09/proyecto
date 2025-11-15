using System;
using System.Globalization;
using System.Collections.Generic;

public class Direccion
{
    public string Calle { get; set; }
    public string Ciudad { get; set; }
    public string CodigoPostal { get; set; }
    
    public Direccion(string calle, string ciudad, string codigoPostal)
    {
        Calle = calle;
        Ciudad = ciudad;
        CodigoPostal = codigoPostal;
    }
    public override string ToString()
    {
        return $"{Calle}, {Ciudad} {CodigoPostal}";
    }
}
public class Departamento
{
    public string Nombre { get; set; }
    public List<Empleado> Empleados { get; } = new List<Empleado>();//agregacion una relación donde un objeto pertenece a un conjunto, pero puede existir sin él.

    public Departamento(string nombre)
    {
        Nombre = nombre;
    }
    public void AgregarEmpleado(Empleado e)//El departamento guarda empleados, pero si un departamento desaparece, el empleado sigue existiendo.
    {
        if (e != null)
        {
            Empleados.Add(e);
            e.Departamento = this;
        }
    }
    public decimal CalcularCostoNomina()
    {
        decimal total = 0;
        foreach (var e in Empleados)
            total += e.CalcularSalario();
        return total;
    }
    public override string ToString() => $"{Nombre} (Empleados: {Empleados.Count})";
}
public abstract class Empleado// las  clase base
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public Direccion Direccion { get; set; } // composicion, un objeto esta formado por otro
    public Departamento Departamento { get; set; }
    // heredan de empleado--propiedades, id-nombre-direccion departamento--metodo obtenerdescripcion
    protected Empleado(int id, string nombre, Direccion direccion)
    {
        Id = id;
        Nombre = nombre;
        Direccion = direccion;
    }
    public abstract decimal CalcularSalario(); //se utiliza polimorfismo en la cual cada tipo de empleado lo utiliza diferente
    //sobreescribir el calculo del salario
    public virtual string ObtenerDescripcion()// para mejorar la descripcion
    {
        string dept = Departamento != null ? Departamento.Nombre : "Sin departamento";
        return $"[{Id}] {Nombre} - {dept} - Dirección: {Direccion}";
    }
}
public class Administrativo : Empleado
{
    public decimal SalarioBaseMensual { get; set; }
    public decimal Bono { get; set; }

    public Administrativo(int id, string nombre, Direccion dir, decimal salarioBase, decimal bono = 0)
        : base(id, nombre, dir)
    {
        SalarioBaseMensual = salarioBase;
        Bono = bono;
    }
    public override decimal CalcularSalario()
    {
        return SalarioBaseMensual + Bono;// polimorfismo
    }
    public override string ObtenerDescripcion()
    {
        return base.ObtenerDescripcion() + $" (Administrativo) - Base: {SalarioBaseMensual:C} Bono: {Bono:C}";
    }
}
public class Tecnico : Empleado
{
    public decimal PagoPorHora { get; set; }
    public int HorasTrabajadas { get; set; }

    public Tecnico(int id, string nombre, Direccion dir, decimal pagoPorHora, int horas)
        : base(id, nombre, dir)
    {
        PagoPorHora = pagoPorHora;
        HorasTrabajadas = horas;
    }
    public override decimal CalcularSalario()
    {
        return PagoPorHora * HorasTrabajadas;// polimorfismo
    }
    public override string ObtenerDescripcion()
    {
        return base.ObtenerDescripcion() + $" (Técnico) - {HorasTrabajadas} hrs x {PagoPorHora:C}";
    }
}
public class Vendedor : Empleado
{
    public decimal SalarioBase { get; set; }
    public decimal VentasDelMes { get; set; }
    public decimal PorcentajeComision { get; set; }
    public Vendedor(int id, string nombre, Direccion dir, decimal salarioBase, decimal ventas, decimal porcentajeComision)
        : base(id, nombre, dir)
    {
        SalarioBase = salarioBase;
        VentasDelMes = ventas;
        PorcentajeComision = porcentajeComision;
    }
    public override decimal CalcularSalario()
    {
        return SalarioBase + (VentasDelMes * PorcentajeComision);// polimorfismo ejecuta distinto segun tipo de empleado
    }
    public override string ObtenerDescripcion()
    {
        return base.ObtenerDescripcion() + $" (Vendedor) - Base: {SalarioBase:C} Ventas: {VentasDelMes:C} Comisión: {PorcentajeComision:P}";
    }
}
class Program
{
    static void Main()
    {
        CultureInfo guatemala = new CultureInfo("es-GT");
        CultureInfo.DefaultThreadCurrentCulture = guatemala;
        CultureInfo.DefaultThreadCurrentUICulture = guatemala;

        var deptVentas = new Departamento("Ventas");
        var deptAdmin = new Departamento("Administración");
        var deptSoporte = new Departamento("Soporte Técnico");

        var e1 = new Administrativo(1, "Ana Pérez", new Direccion("2Av. Central 123", "Coban", "16001"), salarioBase: 3500m, bono: 200m);//Cada empleado tiene una dirección, creada dentro de él:Si el empleado deja de existir, su dirección también
        var e2 = new Tecnico(2, "Carlos Ruiz", new Direccion("Calle 5 #45", "Coban", "16001"), pagoPorHora: 27.5m, horas: 160);
        var e3 = new Vendedor(3, "María Gómez", new Direccion("Boulevard 7", "Coban", "16001"), salarioBase: 4000m, ventas: 10000m, porcentajeComision: 0.05m);
        var e4 = new Vendedor(4, "Luis Méndez", new Direccion("3ra Av. 20", "Coban", "16001"), salarioBase: 3600m, ventas: 5000m, porcentajeComision: 0.06m);
        var e5 = new Tecnico(5, "Sofía López", new Direccion("Zona 1, Casa 9", "Coban", "16001"), pagoPorHora: 30m, horas: 120);

        deptAdmin.AgregarEmpleado(e1);
        deptSoporte.AgregarEmpleado(e2);
        deptSoporte.AgregarEmpleado(e5);
        deptVentas.AgregarEmpleado(e3);
        deptVentas.AgregarEmpleado(e4);

        var empleadosEmpresa = new List<Empleado> { e1, e2, e3, e4, e5 };

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== Sistema TechSolutions - Mini Proyecto #3 ===");
            Console.WriteLine("1) Lista de todos los empleados");
            Console.WriteLine("2) Mostrar nómina (salario por empleado)");
            Console.WriteLine("3) Costo total de nómina por departamento");
            Console.WriteLine("4) Mostrar detalles de un empleado por Id");
            Console.WriteLine("5) Salir");
            Console.Write("Elige una opción: ");
            var key = Console.ReadLine();

            if (key == "1")
            {
                Console.WriteLine("\n--- Empleados registrados ---");
                foreach (var emp in empleadosEmpresa)
                    Console.WriteLine(emp.ObtenerDescripcion());
                Pausa();
            }
            else if (key == "2")
            {
                Console.WriteLine("\n--- Nómina Mensual ---");
                foreach (var emp in empleadosEmpresa) // aqui se utiliza el polimorfismo en ejecucion aunque cada empleado sea direfente todos responden al mismo metodo
                {
                    decimal salario = emp.CalcularSalario();
                    Console.WriteLine($"{emp.Id}: {emp.Nombre} -> {salario:C}");
                }
                Pausa();
            }
            else if (key == "3")
            {
                Console.WriteLine("\n--- Costo por Departamento ---");
                var departamentos = new List<Departamento> { deptAdmin, deptSoporte, deptVentas };
                foreach (var d in departamentos)
                {
                    Console.WriteLine($"{d.Nombre}: {d.CalcularCostoNomina():C}");
                }
                Pausa();
            }
            else if (key == "4")
            {
                Console.Write("Ingresa Id: ");
                if (int.TryParse(Console.ReadLine(), out int id))
                {
                    var emp = empleadosEmpresa.Find(x => x.Id == id);
                    if (emp != null)
                    {
                        Console.WriteLine("\n" + emp.ObtenerDescripcion());
                        Console.WriteLine("Salario calculado: " + emp.CalcularSalario().ToString("C"));
                    }
                    else Console.WriteLine("Empleado no encontrado.");
                }
                else Console.WriteLine("Id inválido.");
                Pausa();
            }
            else if (key == "5") break;
            else
            {
                Console.WriteLine("Opción inválida.");
                Pausa();
            }
        }
    }
    static void Pausa()
    {
        Console.WriteLine("\nPresiona Enter para continuar...");
        Console.ReadLine();
    }
}
//escritura de datos Listado de empleados, nomina, costo por departamento y mostrar detalles de empleado por id se utiliza en Console.WriteLine

