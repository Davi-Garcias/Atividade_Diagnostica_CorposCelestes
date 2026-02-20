//Use Ctrl + ; pra desfazer os comentários necessários da primeira questão, mas antes, aplique esses mesmos comentários na segunda para não gerar conflito.

// ========================== Questão 1 - Carros ==============================
//class Veiculo
//{
//    public int ocupantes;
//    public int rodas;
//    public float capacidadeTanque;
//    public float nivelTanque; // %

//    private float consumo; // km/l
//    private float kmAtual;

//    // Retorna a quilometragem
//    public float GetKm()
//    {
//        return kmAtual;
//    }

//    // Define a quilometragem (com limite)
//    public void SetKm(float valor)
//    {
//        if (valor >= 0 && valor <= 999999)
//            kmAtual = valor;
//    }

//    // Retorna consumo
//    public float GetConsumo()
//    {
//        return consumo;
//    }

//    // Define consumo
//    public void SetConsumo(float valor)
//    {
//        if (valor > 0)
//            consumo = valor;
//    }

//    // Calcula autonomia do veículo
//    public float Autonomia()
//    {
//        float litros = (nivelTanque / 100) * capacidadeTanque;
//        return litros * consumo;
//    }
//}

////Carro
//class Carro : Veiculo
//{
//    public string modelo;
//    public int portas;

//    // Construtor vazio
//    public Carro()
//    {
//    }

//    // Construtor completo
//    public Carro(string modelo, int portas)
//    {
//        this.modelo = modelo;
//        this.portas = portas;
//    }

//    // Método que aumenta a quilometragem
//    public float Percorrer(float km)
//    {
//        float novaKm = GetKm() + km;

//        // Se passar do limite, trava no máximo
//        if (novaKm > 999999)
//            novaKm = 999999;

//        SetKm(novaKm);
//        return GetKm();
//    }
//}

//// Programa da primeira atividade
//class Program
//{
//    static void Main()
//    {
//        Carro carro = new Carro("Gol", 4);

//        carro.SetKm(1000);
//        carro.SetConsumo(10);
//        carro.capacidadeTanque = 50;
//        carro.nivelTanque = 50;

//        Console.WriteLine("KM inicial: " + carro.GetKm());

//        carro.Percorrer(200);

//        Console.WriteLine("KM final: " + carro.GetKm());
//        Console.WriteLine("Autonomia: " + carro.Autonomia());
//    }
//}

//=====================================================================================================================================================

// Questão 2 - Corpo Celeste
class CorpoCeleste
{
    private float massa;
    private float densidade;
    private float posX;
    private float posY;

    // GET e SET (encapsulamento)
    public float GetMassa() { return massa; }
    public void SetMassa(float valor) { massa = valor; }

    public float GetDensidade() { return densidade; }
    public void SetDensidade(float valor) { densidade = valor; }

    public float GetX() { return posX; }
    public void SetX(float valor) { posX = valor; }

    public float GetY() { return posY; }
    public void SetY(float valor) { posY = valor; }

    // Calcula o raio
    public double CalcularRaio()
    {
        double volume = massa / densidade;
        return Math.Pow((3 * volume) / (4 * Math.PI), 1.0 / 3.0);
    }
}

//Programa
class Program2
{
    static void Main()
    {
        List<CorpoCeleste> lista = new List<CorpoCeleste>();

        // Cadastro de 10 corpos celestes
        for (int i = 0; i < 10; i++)
        {
            CorpoCeleste c = new CorpoCeleste();

            Console.WriteLine($"\nCorpo {i + 1}");

            Console.Write("Massa: ");
            c.SetMassa(float.Parse(Console.ReadLine()));

            Console.Write("Densidade: ");
            c.SetDensidade(float.Parse(Console.ReadLine()));

            Console.Write("Posição X: ");
            c.SetX(float.Parse(Console.ReadLine()));

            Console.Write("Posição Y: ");
            c.SetY(float.Parse(Console.ReadLine()));

            lista.Add(c);
        }

        // Maior massa
        CorpoCeleste maiorMassa = lista[0];

        foreach (var c in lista)
        {
            if (c.GetMassa() > maiorMassa.GetMassa())
                maiorMassa = c;
        }

        // Maior raio
        CorpoCeleste maiorRaio = lista[0];

        foreach (var c in lista)
        {
            if (c.CalcularRaio() > maiorRaio.CalcularRaio())
                maiorRaio = c;
        }

        // Dois mais distantes no eixo X
        float maiorDist = 0;
        CorpoCeleste c1 = null, c2 = null;

        for (int i = 0; i < lista.Count; i++)
        {
            for (int j = i + 1; j < lista.Count; j++)
            {
                float dist = Math.Abs(lista[i].GetX() - lista[j].GetX());

                if (dist > maiorDist)
                {
                    maiorDist = dist;
                    c1 = lista[i];
                    c2 = lista[j];
                }
            }
        }

        // Resultados
        Console.WriteLine("\nRESULTADOS:");
        Console.WriteLine("Maior massa: " + maiorMassa.GetMassa());
        Console.WriteLine("Maior raio: " + maiorRaio.CalcularRaio());
        Console.WriteLine("Maior distância no eixo X: " + maiorDist);
    }
}