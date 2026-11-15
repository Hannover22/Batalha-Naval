using System.ComponentModel.Design;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography;
using System.Xml;

int tamanhoMapa = 7;
char[,] mapaMascarado = new char[tamanhoMapa, tamanhoMapa];
char[,] mapa = new char[tamanhoMapa, tamanhoMapa];
char[,] mapaMaquina = new char[tamanhoMapa, tamanhoMapa];
int Ngrandes = 1;
int Nmedios = 1;
int Npequenos = 2;
int Submarinos = 2;
int pontos = 0;
int pontosMaquina = 0;

Console.WriteLine("Bem vindo à batalha naval");
Console.WriteLine("Regras: X = Desconhecido | B = Acertou | O = Errou");
Console.WriteLine("Você posicionará seus barcos à gosto");
Console.WriteLine("Serão 6 barcos colocados em posições aleatórias pra você acertar");
Console.Write("\n\n\n");

void ConstroiMapa(char[,] matriz)
{
    for (int i = 0; i < tamanhoMapa; i++)
    {
        for (int j = 0; j < tamanhoMapa; j++)
        {
            matriz[i, j] = 'A';
        }
    }
}

ConstroiMapa(mapa);
ConstroiMapa(mapaMaquina);

bool validaMapa(int orientacao, int tamanho, int linha, int coluna, char[,] matriz)
{
    int contador = 0;
    if (orientacao == 1)
    {
        if (coluna + tamanho >= tamanhoMapa)
        {
            for (int i = 0; i < tamanho; i++)
            {
                if (matriz[linha, (tamanhoMapa - tamanho) + i] == 'B')
                {
                    contador++;
                }
            }
        }
        else if (coluna + tamanho < tamanhoMapa)
        {
            {
                for (int i = 0; i < tamanho; i++)
                {
                    if (matriz[linha, coluna + i] == 'B')
                    {
                        contador++;
                    }
                }
            }
        }
    }
    else
    {
        if (linha + tamanho >= tamanhoMapa)
        {
            for (int i = 0; i < tamanho; i++)
            {
                if(matriz[(tamanhoMapa - tamanho) + i, coluna] == 'B')
                {
                    contador++;
                }
            }
        }
        else
        {
            for (int i = 0; i < tamanho; i++)
            {
                if(matriz[linha + i, coluna] == 'B')
                {
                    contador++;
                }
            }
        }
    }
    if(contador > 0)
    {
        return false;
    }
    else
    {
        return true;
    }
}
bool PosicionaNavioNoMapa(int orientacao, int tamanho, int linha, int coluna, char[,] matriz)
{
    if (validaMapa(orientacao, tamanho, linha, coluna, matriz))
    {
        if (orientacao == 1)
        {
            if (coluna + tamanho >= tamanhoMapa)
            {
                for (int i = 0; i < tamanho; i++)
                {
                    matriz[linha, (tamanhoMapa - tamanho) + i] = 'B';
                }
            }
            else
            {
                for (int i = 0; i < tamanho; i++)
                {
                    matriz[linha, coluna + i] = 'B';
                }
            }
        }
        else
        {
            if (linha + tamanho >= tamanhoMapa)
            {
                for (int i = 0; i < tamanho; i++)
                {
                    matriz[(tamanhoMapa - tamanho) + i, coluna] = 'B';
                }
            }
            else
            {
                for (int i = 0; i < tamanho; i++)
                {
                    matriz[linha + i, coluna] = 'B';
                }
            }
        }
        return true;
    }
    else
    {
        return false;
    }
}

int[] Questionario()
{
    int[] vetor = new int[3];
    ImprimeMapa(mapa);
    Console.WriteLine("\n");
    Console.WriteLine("Digite a posição no mapa: ");
    Console.Write("Linha: ");
    vetor[0] = int.Parse(Console.ReadLine());
    Console.Write("Coluna: ");
    vetor[1] = int.Parse(Console.ReadLine());
    Console.Write("Digite a direção que deseja colocá-lo: 1 - Horizontal, 2 - Vertical: ");
    vetor[2] = int.Parse(Console.ReadLine());
    return vetor;
}

void AdicionarNavios(int Ngrandes, int Nmedios, int Npequenos, int Submarinos)
{
    int[] posicao = new int[2];
    int orientacao = 0;
    int opcao = 0;
    int contador = 6;
    int tamanho = 0;
    int[] vetor = new int[3];

    while (contador > 0)
    {
        Console.WriteLine("Posicione seus navios no mapa:");
        Console.WriteLine($"Digite 1 para - Navio grande (4 lugares): {Ngrandes}");
        Console.WriteLine($"Digite 2 para - Navio medio (3 lugares): {Nmedios}");
        Console.WriteLine($"Digite 3 para - Navios pequenos (2 lugares): {Npequenos}");
        Console.WriteLine($"Digite 4 para - Submarinos (2): {Submarinos}");
        Console.Write($"Digite a embarcação que deseja alocar: ");
        opcao = int.Parse(Console.ReadLine());
        switch (opcao)
        {
            case 1:
                while (true)
                {
                    if (Ngrandes == 0)
                    {
                        Console.WriteLine("Navio(s) já posicionado(s)");
                        break;
                    }
                    tamanho = 4;
                    vetor = Questionario();
                    posicao[0] = vetor[0];
                    posicao[1] = vetor[1];
                    orientacao = vetor[2];
                    if (orientacao > 2)
                    {
                        continue;
                    }
                    if (!PosicionaNavioNoMapa(orientacao, tamanho, posicao[0], posicao[1], mapa))
                    {
                        Console.WriteLine("Alerta: Navio sobreposto!");
                        continue;
                    }
                    Ngrandes--;
                    contador--;
                    break;
                }
                continue;
            case 2:
                while (true)
                {
                    if (Nmedios == 0)
                    {
                        Console.WriteLine("Navio(s) já posicionado(s)");
                        break;
                    }
                    tamanho = 3;
                    vetor = Questionario();
                    posicao[0] = vetor[0];
                    posicao[1] = vetor[1];
                    orientacao = vetor[2];
                    if (orientacao > 2)
                    {
                        continue;
                    }
                    if (!PosicionaNavioNoMapa(orientacao, tamanho, posicao[0], posicao[1], mapa))
                    {
                        Console.WriteLine("Alerta: Navio sobreposto!");
                        continue;
                    }
                    Nmedios--;
                    contador--;
                    break;
                }
                continue;
            case 3:
                while (true)
                {
                    if (Npequenos == 0)
                    {
                        Console.WriteLine("Navio(s) já posicionado(s)");
                        break;
                    }
                    tamanho = 2;
                    vetor = Questionario();
                    posicao[0] = vetor[0];
                    posicao[1] = vetor[1];
                    orientacao = vetor[2];
                    if (orientacao > 2)
                    {
                        continue;
                    }
                    if (!PosicionaNavioNoMapa(orientacao, tamanho, posicao[0], posicao[1], mapa))
                    {
                        Console.WriteLine("Alerta: Navio sobreposto!");
                        continue;
                    }
                    Npequenos--;
                    contador--;
                    break;
                }
                continue;
            case 4:
                while (true)
                {
                    if (Submarinos == 0)
                    {
                        Console.WriteLine("Navio(s) já posicionado(s)");
                        break;
                    }
                    tamanho = 1;
                    vetor = Questionario();
                    posicao[0] = vetor[0];
                    posicao[1] = vetor[1];
                    orientacao = vetor[2];
                    if (orientacao > 2)
                    {
                        continue;
                    }
                    if (!PosicionaNavioNoMapa(orientacao, tamanho, posicao[0], posicao[1], mapa))
                    {
                        Console.WriteLine("Alerta: Navio sobreposto!");
                        continue;
                    }
                    Submarinos--;
                    contador--;
                    break;
                }
                continue;
        }
    }
}

void SorteiaPosicao(int tamanho)
{
    while (true) {
        int linha = RandomNumberGenerator.GetInt32(0, tamanhoMapa);
        int coluna = RandomNumberGenerator.GetInt32(0, tamanhoMapa);
        int posicao = RandomNumberGenerator.GetInt32(1, 3);
        if (!PosicionaNavioNoMapa(posicao, tamanho, linha, coluna, mapaMaquina))
        {
            continue;
        } 
        break;
    }
}
void populaMapaMaquina()
{
    int tamanho = 4;
    SorteiaPosicao(tamanho);
    tamanho = 3;
    SorteiaPosicao(tamanho);
    tamanho = 2;
    SorteiaPosicao(tamanho);
    SorteiaPosicao(tamanho);
    tamanho = 1;
    SorteiaPosicao(tamanho);
    SorteiaPosicao(tamanho);
}
void GeraMapa()
{   
    for(int i = 0; i < tamanhoMapa; i++)
    {
        for(int j = 0; j < tamanhoMapa; j++)
        {
            mapaMascarado[i, j] = 'X';
        }
    }
}
void ImprimeMapa(char[,] mapa)
{
    Console.Write("  ");
    for(int i = 0; i < tamanhoMapa; i++)
    {
        Console.Write($"{i}  ");
    }
    Console.Write("\n");
    for(int i = 0; i < tamanhoMapa; i++)
    {
        Console.Write($"{i} ");
        for (int j = 0; j < tamanhoMapa; j++)
        {
            Console.Write($"{mapa[i, j]}  ");
        }
        Console.Write("\n");
    }
}

int[] AtaqueValido()
{
    int[] coordenadas = new int[2];
    while (true)
    {
        Console.Write("Linha: ");
        coordenadas[0] = int.Parse(Console.ReadLine());
        if (coordenadas[0] > tamanhoMapa - 1)
        {
            Console.WriteLine($"Tente uma posição valida (entre 1 e {tamanhoMapa - 1}");
            continue;
        }
        Console.Write("Coluna: ");
        coordenadas[1] = int.Parse(Console.ReadLine());
        if (coordenadas[0] > tamanhoMapa - 1)
        {
            Console.WriteLine($"Tente uma posição valida (entre 1 e {tamanhoMapa - 1}");
            continue;
        }
        break;
    }
    return coordenadas;
}
void Jogar(int pontos, int pontosMaquina, char[,] maquina, char[,] mapaJogador, char[,] mascarado)
{
    Console.Clear();
    int[] coordenadas = new int[2];
    while (pontos < 13 || pontosMaquina < 13)
    {
        ImprimeMapa(mascarado);
        Console.WriteLine("Digite as coordenadas do seu ataque: ");
        coordenadas = AtaqueValido();
        if (mascarado[coordenadas[0], coordenadas[1]] == 'B')
        {
            Console.WriteLine("Você já tentou essa posição, tente novamente.");
            continue;
        }
        if (mascarado[coordenadas[0], coordenadas[1]] == 'A' || mascarado[coordenadas[0], coordenadas[1]] == 'O')
        {
            Console.WriteLine("Você já tentou nessa posição, tente outra");
            Thread.Sleep(2000);
            continue;
        }
        if (maquina[coordenadas[0], coordenadas[1]] == 'B'){
            pontos++;
            mascarado[coordenadas[0], coordenadas[1]] = 'B';
            Console.WriteLine("Parabéns, acertou!");
        }
        else
        {
            mascarado[coordenadas[0], coordenadas[1]] = 'O';
            Console.WriteLine("Que pena, errou.");
        }
        Console.WriteLine($"Pontuação atual: {pontos}");
        Console.WriteLine("Maquina pensando...");
        Thread.Sleep(1000);
        coordenadas[0] = RandomNumberGenerator.GetInt32(0, tamanhoMapa);
        coordenadas[1] = RandomNumberGenerator.GetInt32(0, tamanhoMapa);
        if (mapaJogador[coordenadas[0], coordenadas[1]] == 'B')
        {
            mapaJogador[coordenadas[0], coordenadas[1]] = 'X';
            ImprimeMapa(mapaJogador);
            pontosMaquina++;
            Console.WriteLine($"A máquina acertou nas coordenadas {coordenadas[0]} {coordenadas[1]}.");
        }
        else
        {
            mapaJogador[coordenadas[0], coordenadas[1]] = 'O';
            ImprimeMapa(mapaJogador);
            Console.WriteLine($"A máquina errou, ela tentou as coordenadas {coordenadas[0]} {coordenadas[1]}");
            mapaJogador[coordenadas[0], coordenadas[1]] = 'A';
        }
        Console.WriteLine($"Pontuação da máquina: {pontosMaquina}");
        Thread.Sleep(2000);
        Console.WriteLine("Carregando próxima rodada...");
        if(pontos == 13 || pontosMaquina == 13)
        {
            break;
        }
        else
        {
            continue;
        }
    }
    if(pontos == 13) 
    {
        Console.WriteLine("Parabéns você ganhou");
    }
    if(pontosMaquina == 13)
    {
        Console.WriteLine("A máquina venceu, não foi dessa vez");
    }
}

ConstroiMapa(mapa);
ConstroiMapa(mapaMaquina);
populaMapaMaquina();
Console.WriteLine("Mapa da maquina: ");
ImprimeMapa(mapaMaquina);
Console.Write("\n");
GeraMapa();
ImprimeMapa(mapa);
AdicionarNavios(Ngrandes, Nmedios, Npequenos, Submarinos);
Jogar(pontos, pontosMaquina, mapaMaquina, mapa, mapaMascarado);