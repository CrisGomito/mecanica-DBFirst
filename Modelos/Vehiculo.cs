using System;
using System.Collections.Generic;

namespace Mecanica_DBFirst.Modelos;

public partial class Vehiculo
{
    public int IdVehiculo { get; set; }

    public string Marca { get; set; } = null!;

    public string Modelo { get; set; } = null!;

    public string Placa { get; set; } = null!;

    public int IdCliente { get; set; }

    public virtual Cliente IdClienteNavigation { get; set; } = null!;
}
