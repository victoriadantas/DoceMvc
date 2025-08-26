using Microsoft.AspNetCore.Mvc;
using DoceMVC.Models;

namespace DoceMVC.Controllers
{
    public class ProdutoController : Controller
    {
        public List<Produto> Produtos = new List<Produto>
        {
            // Donuts
            new Produto { Id = 1, Nome = "Donut de Morango", Categoria = "Donut", Sabor = "Morango", Preco = 18.00M, Descricao = "Donut fofinho com cobertura de morango.", ImagemUrl = "/images/donut-morango.jpg"},
            new Produto { Id = 2, Nome = "Donut de Uva", Categoria = "Donut", Sabor = "Uva", Preco = 18.00M, Descricao = "Donut recheado com geleia de uva.", ImagemUrl = "/images/donut-uva.jpg" },
            new Produto { Id = 3, Nome = "Donut de Pistache", Categoria = "Donut", Sabor = "Pistache", Preco = 18.00M, Descricao = "Delicioso donut de pistache.", ImagemUrl = "/images/donut-pistache.jpg"
            },
            new Produto { Id = 4, Nome = "Donut de Ninho", Categoria = "Donut", Sabor = "Ninho", Preco = 18.00M, Descricao = "Donut com cobertura de leite Ninho.", ImagemUrl = "/images/donut-ninho.jpg"
},
            new Produto { Id = 5, Nome = "Donut de Nutella", Categoria = "Donut", Sabor = "Nutella", Preco = 18.00M, Descricao = "Donut recheado com Nutella.", ImagemUrl = "/images/donut-chocolate.jpg"
},

            // Macarons
            new Produto { Id = 6, Nome = "Macaron de Morango", Categoria = "Macaron", Sabor = "Morango", Preco = 49.90M, Descricao = "Caixa com 10 macarons de morango.", ImagemUrl = "/images/macaron-morango.jpg"
  },
            new Produto { Id = 7, Nome = "Macaron de Uva", Categoria = "Macaron", Sabor = "Uva", Preco = 49.90M, Descricao = "Caixa com 10 macarons de uva.", ImagemUrl = "/images/macaron-uva.jpg"
            },
            new Produto { Id = 8, Nome = "Macaron de Pistache", Categoria = "Macaron", Sabor = "Pistache", Preco = 49.90M, Descricao = "Caixa com 10 macarons de pistache.", ImagemUrl = "/images/macaron-pistache.jpg"
            },
            new Produto { Id = 9, Nome = "Macaron de Ninho", Categoria = "Macaron", Sabor = "Ninho", Preco = 49.90M, Descricao = "Caixa com 10 macarons de leite Ninho.", ImagemUrl = "/images/macaron-ninho.jpg"
            },
            new Produto { Id = 10, Nome = "Macaron de Nutella", Categoria = "Macaron", Sabor = "Nutella", Preco = 49.90M, Descricao = "Caixa com 10 macarons de Nutella.", ImagemUrl = "/images/macaron-chocolate.jpg"
            }, 

            // Bolos no pote
            new Produto { Id = 11, Nome = "Bolo no Pote de Morango", Categoria = "Bolo", Sabor = "Morango", Preco = 10.00M, Descricao = "Bolo no pote com camadas de morango.", ImagemUrl = "/images/bolo-morango.jpg"
            },
            new Produto { Id = 12, Nome = "Bolo no Pote de Uva", Categoria = "Bolo", Sabor = "Uva", Preco = 10.00M, Descricao = "Bolo no pote com uva fresca.", ImagemUrl = "/images/bolo-uva.jpg"},
            new Produto { Id = 13, Nome = "Bolo no Pote de Pistache", Categoria = "Bolo", Sabor = "Pistache", Preco = 10.00M, Descricao = "Bolo no pote com creme de pistache.", ImagemUrl = "/images/bolo-pistache.jpg"
            },
            new Produto { Id = 14, Nome = "Bolo no Pote de Ninho", Categoria = "Bolo", Sabor = "Ninho", Preco = 10.00M, Descricao = "Bolo no pote com cobertura de Ninho.", ImagemUrl = "/images/bolo-ninho.jpg"
            },
            new Produto { Id = 15, Nome = "Bolo no Pote de Nutella", Categoria = "Bolo", Sabor = "Nutella", Preco = 10.00M, Descricao = "Bolo no pote recheado com Nutella.", ImagemUrl = "/images/bolo-chocolate.jpg" }
        };

        public IActionResult Index()
        {
            return View(Produtos);
        }

        public IActionResult Categoria(string categoria)
        {
            var filtrados = Produtos.Where(p => p.Categoria!.ToLower() == categoria.ToLower()).ToList();
            return View(filtrados);
        }

        public IActionResult Detalhes(int id)
        {
            var produto = Produtos.FirstOrDefault(p => p.Id == id);
            if (produto == null) return NotFound();
            return View(produto);

        }

    }
}