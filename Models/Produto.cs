using System;
using System.Collections.Generic;

namespace LojaApi.Models;

public partial class Produto
{
    public int Id { get; set; }

    public string Nome { get; set; } = null!;

    public decimal Preco { get; set; }
}
