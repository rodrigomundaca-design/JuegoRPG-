using System;

class Equipo
{
    public int ModAtaque { get; set; }
    public int ModArmadura { get; set; }

    public Equipo(int modAtaque, int modArmadura)
    {
        ModAtaque = modAtaque;
        ModArmadura = modArmadura;
    }
}

class Arma : Equipo
{
    public Arma(int modAtaque) : base(modAtaque, 0) { }
}

class Armadura : Equipo
{
    public Armadura(int modArmadura) : base(0, modArmadura) { }
}

class Personaje
{
    public string Nombre { get; set; }
    public int Vida { get; set; }
    public int Ataque { get; set; }
    public Equipo equipo;

    public Personaje(string nombre, int vida, int ataque)
    {
        Nombre = nombre;
        Vida = vida;
        Ataque = ataque;
    }

    public virtual int GetAtaque()
    {
        if (equipo != null) return Ataque + equipo.ModAtaque;
        return Ataque;
    }

    public virtual int GetArmadura()
    {
        if (equipo != null) return equipo.ModArmadura;
        return 0;
    }

    public string GetNombre() { return Nombre; }
    public int GetVida() { return Vida; }

    public virtual void Atacar(Personaje objetivo)
    {
        Console.WriteLine($"{Nombre} ataca a {objetivo.GetNombre()}");
        objetivo.RecibirDanio(GetAtaque());
    }

    public virtual void RecibirDanio(int danio)
    {
        int d = danio - GetArmadura();
        if (d < 1) d = 1;

        Vida -= d;
        if (Vida < 0) Vida = 0;

        Console.Write($"{Nombre} recibe {d} puntos de daño.");
        if (Vida == 0) Console.Write(" Ha muerto :(");
        Console.WriteLine();
    }

    public void Equipar(Equipo e)
    {
        equipo = e;
    }
}

class Sacerdote : Personaje
{
    Random r = new Random();

    public Sacerdote(string n, int v, int a) : base(n, v, a) { }

    public override void RecibirDanio(int d)
    {
        if (r.Next(1, 5) == 1)
        { 
            Console.WriteLine($"Las plegarias de {Nombre} han sido escuchadas");
            d = (int)Math.Round(d / 2.0);
        }
        base.RecibirDanio(d);
    }
}

class Barbaro : Personaje
{
    public int furiaActual;

    public Barbaro(string n, int v, int a, int furia) : base(n, v, a)
    {
        furiaActual = furia;
    }

    public override void Atacar(Personaje obj)
    {
        Console.WriteLine($"{Nombre} ataca a {obj.GetNombre()}");
        int danio = GetAtaque();

        if (furiaActual >= 3)
        {
            Console.WriteLine($"{Nombre} ataca furioso");
            danio = (int)Math.Round(danio * 1.15);
            furiaActual -= 3;
        }
        else
        {
            Console.WriteLine($"{Nombre} está cansado");
            danio = (int)Math.Round(danio * 0.50);
        }
        obj.RecibirDanio(danio);
    }
}

class Bardo : Personaje
{
    public Bardo(string n, int v, int a) : base(n, v, a) { }

    public override void Atacar(Personaje obj)
    {
        Console.WriteLine($"{Nombre} canta una canción random para distraer.");
        base.Atacar(obj);
    }
}

class Juego
{
    public static void Main()
    {
        Personaje sacerdote = new Sacerdote("Samson", 30, 5);
        Personaje barbaro = new Barbaro("Dave", 30, 7, 10);
        Equipo tunica = new Armadura(5);
        Equipo hacha = new Arma(6);

        sacerdote.Equipar(tunica);
        barbaro.Equipar(hacha);

        Personaje ganador = Batalla(barbaro, sacerdote);

        if (ganador == null)
        {
            Console.WriteLine("Empate, murieron los dos jaja");
            return;
        }

        Console.WriteLine($"\nEl ganador es {ganador.GetNombre()}");
        Console.WriteLine("\n--- Crea tu Bardo para la final ---");

        Console.Write("Nombre: ");
        string nombre = Console.ReadLine();
        Console.Write("Vida: ");
        int vida = int.Parse(Console.ReadLine());
        Console.Write("Ataque: ");
        int ataque = int.Parse(Console.ReadLine());

        Personaje miBardo = new Bardo(nombre, vida, ataque);
        miBardo.Equipar(new Arma(2));

        Console.WriteLine("\n--- BATALLA FINAL ---");
        Personaje ganadorFinal = Batalla(ganador, miBardo);

        if (ganadorFinal != null)
        {
            Console.WriteLine($"\n¡El gran campeón es {ganadorFinal.GetNombre()}!");
        }
        else
        {
            Console.WriteLine("\nEmpate en la final.");
        }
    }

    public static Personaje Batalla(Personaje p1, Personaje p2)
    {
        while (p1.GetVida() > 0 && p2.GetVida() > 0)
        {
            p1.Atacar(p2);
            if (p2.GetVida() > 0) 
            {
                p2.Atacar(p1);
            }
        }

        if (p1.GetVida() > 0 && p2.GetVida() == 0) return p1;
        if (p2.GetVida() > 0 && p1.GetVida() == 0) return p2;
        return null;
    }
}
