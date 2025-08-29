using System;
using System.Collections.Generic;

interface ITabelaDeHash<Tipo>
    where Tipo : IRegistro<Tipo>, IComparable<Tipo>
{
    int Hash(string chave);


    //Método ReHash criado pois todas as Tabelas de Hash deverão ter ReHash,
    //não tendo relação alguma com a aplicação
    void ReHash();

    void Inserir(Tipo item);
    bool Remover(Tipo item);
    bool Existe(Tipo item, out int onde);
    List<string> Conteudo();

    //Método Data criado pois é necessário para qualquer aplicação receber estes valores
    //OBS: resolvi criar este método ao invés de trocar o tipo de retorno do método Conteudo
    //pois em aplicações passadas feitas durante as aulas causaria problemas
    List<Tipo> Data();
}
