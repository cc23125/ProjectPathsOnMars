//Edvaldo Gabriel Gonçalves - 23125
//João Pedro Valderrama - 23140

using System;
using System.Collections.Generic;

public class HashQuadratico<Tipo> : ITabelaDeHash<Tipo>
  where Tipo : IComparable<Tipo>, IRegistro<Tipo>
{
    const int SIZE = 131;
    Tipo[] dados;
    int tamanhoLogico; //Variável que guarda o tamanho lógico do vetor


    //Método construtor da classe HashQuadrático. Tem como valor padrão ao parâmetro a variável SIZE
    public HashQuadratico(int size = SIZE)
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
        List<Tipo> listaTipos = new List<Tipo>();
        foreach (Tipo item in dados)
        {
            if (item != null)
            {
                listaTipos.Add(item);
            }
        }
        return listaTipos;
    }

    //Método de Existência do item no vetor
    //Se não existir, retorna o índice onde o item pode ser armazenado no vetor
    public bool Existe(Tipo item, out int onde)
    {
        onde = Hash(item.Chave);
        int comeco = onde;
        int indiceInsercao = -1;
        int i = 0;
        int prox = 0;

        if (tamanhoLogico == 0)
        {
            return false;
        }

        while (i < dados.Length)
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

            onde = (comeco + prox * prox) % dados.Length;
            prox++;
            i++;
        }
        //Percorreu o vetor inteiro e encontrou nada,
        //informar onde colocar o novo item
        if (indiceInsercao != -1) onde = indiceInsercao;
        return false;
    }


    //Método de Hash
    public int Hash(string chave)
    {
        long tot = 0;
        for (int i = 0; i < chave.Length; i++)
        {
            tot += 37 * tot + chave[i];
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

        //Novo HashQuadrático com o número de posições iguais à variável proxPrimo
        HashQuadratico<Tipo> novaTabelaDeHash = new HashQuadratico<Tipo>(proxPrimo);

        //É adicionado cada elemento do vetor dados para o novo HashQuadrático
        foreach (Tipo item in Data())
        {
            novaTabelaDeHash.Inserir(item);
        }

        //O vetor dados recebe o vetor dados do novo HashQuadrático
        dados = novaTabelaDeHash.dados;

    }


    //Método de Inserção de um item
    public void Inserir(Tipo item)
    {
        if (!Existe(item, out int onde) && tamanhoLogico < dados.Length)
        { //Verifica se nao existe e se o vetor nao está cheio!
            dados[onde] = item;
            tamanhoLogico++;
        }

        //Se o tamanho lógico for igual à metade do vetor...
        if (tamanhoLogico >= dados.Length / 2)
        {

            //...fazer ReHash
            ReHash();
        }
    }

    //Método de Remoção de um item
    public bool Remover(Tipo item)
    {
        bool existe = Existe(item, out int onde);
        //Se o item existir no vetor...
        if (existe)
        {
            //...removê-lo
            dados[onde] = default;
            tamanhoLogico--;
            return true;
        }

        //Se não, indicar que houve falha na remoção
        return false;
    }
}

