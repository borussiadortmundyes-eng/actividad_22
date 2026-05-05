
Dictionary<string, Usuario> usuarios = new Dictionary<string, Usuario>();

Console.WriteLine("¿Cuántos usuarios desea ingresar?");
int cantidad = int.Parse(Console.ReadLine());

for (int i = 0; i < cantidad; i++)
{
    Console.WriteLine("\nTipo de usuario (1 = Privilegiado, 2 = Básico): ");
    int tipo = int.Parse(Console.ReadLine());

    Console.Write("Nombre (clave): ");
    string nombre = Console.ReadLine();

    
    if (usuarios.ContainsKey(nombre))
    {
        Console.WriteLine("Ese usuario ya existe, intente otro nombre.");
        i--;
        continue;
    }

    Console.Write("IP: ");
    string ip = Console.ReadLine();

    if (tipo == 1)
    {
        Console.Write("Nivel de acceso: ");
        string nivel = Console.ReadLine();

        usuarios.Add(nombre, new UsuarioPrivilegiado(nombre, ip, nivel));
    }
    else
    {
        Console.Write("Estado: ");
        string estado = Console.ReadLine();

        usuarios.Add(nombre, new UsuarioBasico(nombre, ip, estado));
    }
}


Console.WriteLine("INFORMACIÓN REGISTRADA ")
foreach (var par in usuarios)
{
    Console.WriteLine($"\nClave: {par.Key}");
    par.Value.MostrarInformacion();
}
class Usuario
{
    protected string nombre;
    protected string ip;

    public Usuario(string nombre, string ip)
    {
        this.nombre = nombre;
        this.ip = ip;
    }

    public virtual void MostrarInformacion()
    {
        Console.WriteLine("Nombre: " + nombre);
        Console.WriteLine("IP: " + ip);
    }
}

// Usuario con privilegios
class UsuarioPrivilegiado : Usuario
{
    private string nivelAcceso;

    public UsuarioPrivilegiado(string nombre, string ip, string nivelAcceso)
        : base(nombre, ip)
    {
        this.nivelAcceso = nivelAcceso;
    }

    public override void MostrarInformacion()
    {
        Console.WriteLine("\n--- Usuario con privilegios ---");
        base.MostrarInformacion();
        Console.WriteLine("Nivel: " + nivelAcceso);
    }
}

// Usuario básico
class UsuarioBasico : Usuario
{
    private string estado;

    public UsuarioBasico(string nombre, string ip, string estado)
        : base(nombre, ip)
    {
        this.estado = estado;
    }

    public override void MostrarInformacion()
    {
        Console.WriteLine("\n--- Usuario básico ---");
        base.MostrarInformacion();
        Console.WriteLine("Estado: " + estado);
    }
}


  