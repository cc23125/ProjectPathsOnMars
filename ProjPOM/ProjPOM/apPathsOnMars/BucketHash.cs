//Edvaldo Gabriel Gonçalves - 23125
//João Pedro Valderrama - 23140

using apCaminhosEmMarte;
using System;
using System.Collections;
using System.Collections.Generic;

class BucketHash<Tipo> : ITabelaDeHash<Tipo>
            where Tipo : IRegistro<Tipo>,
                         IComparable<Tipo>
{
    private const int SIZE = 131;
    ArrayList[] dados;
    int posicoes; //variável que guarda o número de posições no vetor dados

    //Método construtor do BucketHash que aceita como parâmetro padrão a variável SIZE
    public BucketHash(int size = SIZE)

    {
        if (size < 1)
        {
            throw new NegativeNumberException();
        }
        posicoes = size;
        dados = new ArrayList[posicoes];
        for (int i = 0; i < posicoes; i++)
            dados[i] = new ArrayList(1);

    }

    //Método de Hash
    public int Hash(string chave)
    {
        long tot = 0;

        for (int i = 0; i < chave.Length; i++)
            tot += 37 * tot + (char)chave[i];

        tot = tot % dados.Length;
        if (tot < 0)
            tot += dados.Length;

        return (int)tot;
    }


    //Método de ReHash
    public void ReHash()
    {
        //Variável que guarda o próximo número primo do dobro do comprimento do vetor
        int proxPrimo = Matematica.ProximoPrimo(posicoes * 2);

        //Novo BucketHash com o número de posições iguais à variável proxPrimo
        BucketHash<Tipo> novaTabelaDeHash = new BucketHash<Tipo>(proxPrimo);

        //É adicionado cada elemento do vetor dados para o novo BucketHash
        for (int indiceArrayList = 0; indiceArrayList < posicoes; indiceArrayList++)
        {
            for (int indiceElemento = 0; indiceElemento < dados[indiceArrayList].Count; indiceElemento++)
            {
                novaTabelaDeHash.Inserir((Tipo)dados[indiceArrayList][indiceElemento]);
            }
        }

        //O vetor dados recebe o vetor dados do novo BucketHash e suas posições
        this.dados = novaTabelaDeHash.dados;
        this.posicoes = novaTabelaDeHash.posicoes;
    }


    //Método de Inserção de um item
    public void Inserir(Tipo item)
    {
        int valorDeHash = Hash(item.Chave);
        if (!dados[valorDeHash].Contains(item)) // Contains procura o item e retorna True ou False
            dados[valorDeHash].Add(item);

        bool aoMenosUmElemento = true; //Variável que guarda se todos os ArrayList possuem ao menos um elemento;
        int indiceBucket = 0; //Índice do ArrayList para verificação

        //Enquanto houver ao menos um elemento em cada ArrayList e o índice do 
        //vetor não passar do seu número de posições...
        while (aoMenosUmElemento && indiceBucket < posicoes)
        {
            if (dados[indiceBucket].Count == 0)
            {
                aoMenosUmElemento = false;
                continue;
            }
            indiceBucket++;
        }

        //Se o vetor foi percorrido e não havia nenhum ArrayList sem nenhum elemento, 
        //há a necessidade de fazer o ReHash().
        if (aoMenosUmElemento)
        {
            ReHash();
        }
    }


    //Método de Remoção de um item
    public bool Remover(Tipo item)
    {

        int onde = 0;

        //Se o item não existir no vetor...não fazer remoção
        if (!Existe(item, out onde))
            return false;

        //Se não, remover o item
        dados[onde].Remove(item);
        return true;
    }

    //Método de Existência do item no vetor
    public bool Existe(Tipo item, out int onde)
    {
        onde = Hash(item.Chave);
        return dados[onde].Contains(item);
    }


    //Método que retorna todo o conteúdo lógico do vetor em List<string>
    public List<string> Conteudo()
    {
        List<string> saida = new List<string>();
        for (int i = 0; i < dados.Length; i++)
            if (dados[i].Count > 0)
            {
                string linha = $"{i,5} : ";
                foreach (Tipo item in dados[i])
                    linha += " | " + item.Chave;
                saida.Add(linha);
            }
        return saida;
    }


    //Método que retorna todo o conteúdo lógico do vetor em List<Tipo>
    public List<Tipo> Data()
    {
        List<Tipo> listaTipos = new List<Tipo>();
        for (int i = 0; i < dados.Length; i++)
        {
            if (dados[i].Count > 0)
            {

                foreach (Tipo item in dados[i])
                {
                    listaTipos.Add(item);
                }
            }
        }

        return listaTipos;
    }

}
