using System;

// Recursos para listas e coleções.
using System.Collections.Generic;

namespace LojaApi.Models;

// "public" = pode ser usada por outras partes do sistema.
// "partial" = esta classe pode ser dividida em mais de um arquivo.
public partial class Produto
{

    // Número inteiro que identifica o produto.
    // É como o RG do produto: cada um tem o seu.
    public int Id { get; set; }

    // Nome do produto.
    // "string" guarda texto.
    // "get; set;" permite ler e alterar esse valor.
    // "= null!;" diz ao compilador: "esse valor vai ser preenchido depois".
    public string Nome { get; set; } = null!;
    
    public decimal Preco { get; set; }
}
