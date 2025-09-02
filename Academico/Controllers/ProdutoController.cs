using Academico.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace Academico.Controllers
{
    public class ProdutoController : Controller
    {
        private static List<Produto> _produtos = new List<Produto>();

        public IActionResult Index()
        {
            var produtosOrdenados = GetAll();
            return View(produtosOrdenados);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Produto produto)
        {
            if (!ValidarProduto(produto))
                return View(produto);

            produto.Id = _produtos.Any() ? _produtos.Max(p => p.Id) + 1 : 1;
            _produtos.Add(produto);

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var produto = GetById(id);
            if (produto == null)
                return NotFound();

            return View(produto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Produto produto)
        {
            var produtoExistente = GetById(produto.Id);
            if (produtoExistente == null)
                return NotFound();

            if (!ValidarProduto(produto))
                return View(produto);

            // Regra extra: não permitir estoque zero se produto ativo
            if (produto.Estoque == 0 && produto.Ativo)
            {
                ModelState.AddModelError("Estoque", "Não é permitido deixar o produto ativo com estoque igual a 0.");
                return View(produto);
            }

            produtoExistente.Nome = produto.Nome;
            produtoExistente.Preco = produto.Preco;
            produtoExistente.Estoque = produto.Estoque;
            produtoExistente.Categoria = produto.Categoria;
            produtoExistente.Ativo = produto.Ativo;

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Details(int id)
        {
            var produto = GetById(id);
            if (produto == null)
                return NotFound();

            return View(produto);
        }

        public IActionResult Delete(int id)
        {
            var produto = GetById(id);
            if (produto == null)
                return NotFound();

            return View(produto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            bool removed = RemoveProduto(id);
            if (!removed)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }

        // NOVO: Busca produtos pela categoria
        public IActionResult GetByCategory(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
            {
                return BadRequest("Categoria inválida.");
            }

            var produtosFiltrados = _produtos
                .Where(p => !string.IsNullOrEmpty(p.Categoria) && p.Categoria.Equals(category, System.StringComparison.OrdinalIgnoreCase))
                .OrderBy(p => p.Nome)
                .ToList();

            if (!produtosFiltrados.Any())
            {
                return NotFound($"Nenhum produto encontrado na categoria '{category}'.");
            }

            return View("Index", produtosFiltrados);
        }

        // ========== MÉTODOS AUXILIARES ==========

        private bool ValidarProduto(Produto produto)
        {
            if (string.IsNullOrWhiteSpace(produto.Nome) || produto.Nome.Length < 3 || produto.Nome.Length > 100)
                ModelState.AddModelError("Nome", "Nome deve ter entre 3 e 100 caracteres.");

            if (produto.Preco < 0)
                ModelState.AddModelError("Preco", "Preço não pode ser negativo.");

            if (produto.Estoque < 0)
                ModelState.AddModelError("Estoque", "Estoque não pode ser negativo.");

            return ModelState.IsValid;
        }

        private Produto GetById(int id)
        {
            return _produtos.FirstOrDefault(p => p.Id == id);
        }

        private bool RemoveProduto(int id)
        {
            var produto = GetById(id);
            if (produto == null)
                return false;

            return _produtos.Remove(produto);
        }

        private List<Produto> GetAll()
        {
            return _produtos.OrderBy(p => p.Nome).ToList();
        }
    }
}
