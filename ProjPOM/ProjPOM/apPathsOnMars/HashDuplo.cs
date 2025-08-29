//Edvaldo Gabriel Gonçalves - 23125
//João Pedro Valderrama - 23140

using System;
using System.Collections.Generic;
using static System.Math;
using System.Runtime.InteropServices;
using System.Windows.Forms;

public class HashDuplo<Tipo> : ITabelaDeHash<Tipo>
  where Tipo : IRegistro<Tipo>, IComparable<Tipo>
{

    const int SIZE = 131;
    Tipo[] dados;
    int tamanhoLogico; //Variável que indica o tamanho lógico do vetor


    //Método construtor da classe HashDuplo. Tem como valor padrão ao parâmetro a variável SIZE
    public HashDuplo(int size = SIZE)
    {
        if (size < 1)
        {
            throw new NegativeNumberException();
        }
        dados = new Tipo[size];
        tamanhoLogico = 0;

    }

    //Método que retorna todo o conteúdo lógico do vetor em List<string>
    public List<string> Conteudo()
    {
        List<string> saida = new List<string>();
        for (int i = 0; i < dados.Length; i++)
        {
            if (dados[i] != null)
            {
                string linha = dados[i].ToString();
                saida.Add(linha);
            }
        }

        return saida;

    }


    //Método que retorna todo o conteúdo lógico do vetor em List<Tipo>
    public List<Tipo> Data()
    {
        List<Tipo> data = new List<Tipo>();
        foreach (Tipo item in dados)
        {
            if (item != null) data.Add(item);
        }
        return data;
    }

    //Método de Existência do item no vetor
    //Se não existir, retorna o índice onde o item pode ser armazenado no vetor
    public bool Existe(Tipo item, out int onde)
    {
        int valorInicialOnde = onde = Hash(item.Chave);
        int modificador = 1;

        //Variável que indicará onde o item deve ser inserido caso não exista
        int indiceInsercao = -1;

        //Se o tamanho lógico for zero, é impossível haver a existência de um item no vetor
        if (tamanhoLogico == 0)
        {
            return false;
        }
        while (modificador < dados.Length)
        {
            if (dados[onde] != null)
            {
                if (dados[onde].CompareTo(item) == 0)
                {
                    return true;
                }

            }
            //Se foi encontrado pela primeira vez um espaço desocupado,
            //guardar seu índice para informar caso o item não exista
            else if (indiceInsercao == -1)
            {
                indiceInsercao = onde;
            }

            onde = (valorInicialOnde + modificador * 7 - (valorInicialOnde % 7)) % dados.Length;
            modificador++;
        }
        if (indiceInsercao != -1) onde = indiceInsercao;
        return false;
    }

    //Método de Hash
    public int Hash(string chave)
    {
        long tot = 0;
        foreach (char letra in chave)
        {
            tot += 37 * tot + letra;
        }

        tot = tot % dados.Length;
        if (tot < 0)
        {
            tot += dados.Length;
        }

        return (int)tot;
    }

    //Método de ReHash
    public void ReHash()
    {
        //Variável que guarda o próximo número primo do dobro do comprimento do vetor
        int proxPrimo = Matematica.ProximoPrimo(dados.Length * 2);

        //Novo HashDuplo com o número de posições iguais à variável proxPrimo
        HashDuplo<Tipo> novaTabelaDeHash = new HashDuplo<Tipo>(proxPrimo);

        //É adicionado cada elemento do vetor dados para o novo HashDuplo
        foreach (Tipo item in Data())
        {
            novaTabelaDeHash.Inserir(item);
        }

        //O vetor dados recebe o vetor dados do novo HashDuplo
        dados = novaTabelaDeHash.dados;
    }


    //Método de Inserção de um item
    public void Inserir(Tipo item)
    {
        //Se o item não existir e o vetor não estiver cheio...
        if (!Existe(item, out int ondeInserir) && tamanhoLogico < dados.Length)
        {
            //...adicionar no vetor
            dados[ondeInserir] = item;
            tamanhoLogico++;
        }

        //Se metade do vetor for ocupada
        if (tamanhoLogico >= dados.Length / 2)
        {
            //...fazer ReHash()
            ReHash();
        }


    }


    //Método de Remoção de um item
    public bool Remover(Tipo item)
    {
        //Se o item existir no vetor...
        if (Existe(item, out int onde))
        {
            //...removê-lo
            dados[onde] = default(Tipo);
            tamanhoLogico--;
            return true;

        }

        //Se não, indicar que houve falha na remoção
        return false;
    }
}
