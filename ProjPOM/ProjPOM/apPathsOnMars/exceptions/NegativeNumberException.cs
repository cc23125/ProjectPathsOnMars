//Edvaldo Gabriel Gonçalves - 23125
//João Pedro Valderrama - 23140

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


//Classe de Exceção criada para o caso de haver números não positivos para o comprimento do vetor
//das classes de Hash
public class NegativeNumberException : Exception
{
    public NegativeNumberException(string msg = "[EXCEPTION] Number must be positive") : base(msg) { }
}

