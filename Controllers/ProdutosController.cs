using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LojaApi.Data;
using LojaApi.Models;

namespace LojaApi.Controllers
{
    // Define, determina, marca, a rota: endereço da API
    // "api/[controller]" → vira "api/produtos"
    [Route("api/[controller]")]

    // Marca como API automática (ativa várias ações da api)
    [ApiController]

    // Classe que recebe requisições (atendente)
    public class ProdutosController : ControllerBase
    {
        // Campo privado que guarda o acesso ao banco (estoque)
        private readonly LojaDbContext _context;

        // Construtor: controller nasce, recebe o banco
        public ProdutosController(LojaDbContext context)
        {
            // Guarda o banco dentro da variável _context
            _context = context;
        }

        // ============================
        // GET: api/Produtos
        // ============================
        // Indica que esse método responde a GET
        [HttpGet]

        // Método variado (não trava o sistema enquanto espera)
        public async Task<ActionResult<IEnumerable<Produto>>> GetProdutos()
        {
            // Vai no banco (_context)
            // pega todos os produtos
            // transforma em lista
            // "await" = espera terminar sem travar o sistema
            return await _context.Produtos.ToListAsync();
        }

        // ============================
        // GET: api/Produtos/5
        // ============================
        // Define rota com parâmetro (id)
        [HttpGet("{id}")]

        // Método que busca 1 produto pelo ID
        public async Task<ActionResult<Produto>> GetProduto(int id)
        {
            // Procura no banco um produto com esse ID
            var produto = await _context.Produtos.FindAsync(id);

            // Se não encontrou
            if (produto == null)
            {
                // Retorna erro 404 (não encontrado)
                return NotFound();
            }

            // Se encontrou, devolve o produto
            return produto;
        }

        // ============================
        // PUT: api/Produtos/5
        // ============================
        // Define que é atualização
        [HttpPut("{id}")]

        // Método para atualizar produto
        public async Task<IActionResult> PutProduto(int id, Produto produto)
        {
            // Verifica se o ID da URL é igual ao ID do objeto
            if (id != produto.Id)
            {
                // Se não for igual → erro 400 (requisição inválida)
                return BadRequest();
            }

            // Diz para o sistema:
            // "esse produto foi modificado"
            _context.Entry(produto).State = EntityState.Modified;

            try
            {
                // Salva alterações no banco
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                // Se deu erro de concorrência (alguém mexeu antes)

                // Verifica se ainda existe
                if (!ProdutoExists(id))
                {
                    return NotFound();
                }
                else
                {
                    // Se existir, joga o erro pra frente
                    throw;
                }
            }

            // Retorna sucesso sem conteúdo (204)
            return NoContent();
        }

        // ============================
        // POST: api/Produtos
        // ============================
        // Método para criar novo produto
        [HttpPost]
        public async Task<ActionResult<Produto>> PostProduto(Produto produto)
        {
            // Adiciona produto no banco
            _context.Produtos.Add(produto);

            // Salva no banco
            await _context.SaveChangesAsync();

            // Retorna:
            // 201 Created (criado)
            // com o caminho do novo recurso
            return CreatedAtAction("GetProduto", new { id = produto.Id }, produto);
        }

        // ============================
        // DELETE: api/Produtos/5
        // ============================
        // Método para deletar
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduto(int id)
        {
            // Procura o produto
            var produto = await _context.Produtos.FindAsync(id);

            // Se não existir
            if (produto == null)
            {
                return NotFound();
            }

            // Remove do banco
            _context.Produtos.Remove(produto);

            // Salva alteração
            await _context.SaveChangesAsync();

            // Retorna sucesso sem conteúdo
            return NoContent();
        }

        // ============================
        // Método auxiliar
        // ============================
        // Verifica se produto existe
        private bool ProdutoExists(int id)
        {
            // Vai no banco e verifica se existe algum com esse ID
            return _context.Produtos.Any(e => e.Id == id);
        }
    }
}