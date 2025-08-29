//Edvaldo Gabriel Gonçalves - 23125
//João Pedro Valderrama - 23140

using System;
using System.IO;

public interface IRegistro<Tipo> where Tipo : IComparable<Tipo>
{
    Tipo LerRegistro(StreamReader arquivo);
    void EscreverRegistro(StreamWriter arquivo);
    //int CompareTo(Tipo outro);  // <0, ==0, >0
    //retirei o CompareTo do IRegistro pois causou ambiguidade com o método CompareTo do IComparable<Tipo>
    string Chave { get; }
}
