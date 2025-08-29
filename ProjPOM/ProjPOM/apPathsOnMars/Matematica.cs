using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Classe criada com a fim de calcular quantos divisores um número possui
// e qual o primo mais próximo depois de um número

//Fizemos isso pois não era de interesse das classe de Tabela de Hash calcular o próximo
//número primo do dobro de seu comprimento
class Matematica
{

    //Método que calcula quantos divisores tem um número
    public static int QuantosDivisores(int num)
    {

        if (num == 2 || num == 3)
        {
            return 2;
        }
        int meio = num / 2;
        int quantosDivisores = 0;
        for (int i = 1; i <= meio; i++)
        {
            if (num % i == 0)
            {
                quantosDivisores++;
            }
        }
        return quantosDivisores + 1; 
    }


    //Método que calcula qual o número primo mais próximo de um número
    public static int ProximoPrimo(int num)
    {
        if(num == 2)
        {
            return 3;
        }
        if(num == 3)
        {
            return 5;
        }
        int maximoOndeProximoPrimoAparece = 2 * num - 2;
        for(int i = num + 1; i < maximoOndeProximoPrimoAparece; i++)
        {
            if(QuantosDivisores(i) == 2)
            {
                return i;
            }
        }
        return num;
    }
}

