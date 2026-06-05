using System;
using System.Linq;
using System.Threading.Tasks;
using umfgcloud.loja.dominio.service.DTO;

namespace umfgcloud.aplicacao.service.testes.Classes
{
    [TestClass]
    public sealed class ProdutoServicoTestes : AbstractServicoTestes
    {
        private const string C_OWNER = "Juliano Maciel";
        private const string C_CATEGORY = "produto";

        [TestMethod]
        [Owner(C_OWNER)]
        [TestCategory(C_CATEGORY)]
        public async Task ProdutoServico_AdicionarAsync_Sucesso()
        {
            try
            {
                using var context = GetSqlServerDatabaseContext(Guid.NewGuid().ToString());

                var servico = GetProdutoServicoValidJWT(context);

                var dto = new ProdutoDTO.ProdutoRequest()
                {
                    Descricao = "Mouse Gamer",
                    EAN = "123456789",
                    ValorCompra = 100,
                    ValorVenda = 150
                };

                await servico.AdicionarAsync(dto);

                var produto = (await servico.ObterTodosAsync()).FirstOrDefault();

                Assert.IsNotNull(produto);
                Assert.AreEqual("MOUSE GAMER", produto.Descricao);
                Assert.AreEqual("123456789", produto.EAN);
                Assert.AreEqual(100, produto.ValorCompra);
                Assert.AreEqual(150, produto.ValorVenda);
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }
        }

        [TestMethod]
        [Owner(C_OWNER)]
        [TestCategory(C_CATEGORY)]
        public async Task ProdutoServico_AdicionarAsync_FalhaValorCompraNegativo()
        {
            try
            {
                using var context = GetSqlServerDatabaseContext(Guid.NewGuid().ToString());

                var servico = GetProdutoServicoValidJWT(context);

                var dto = new ProdutoDTO.ProdutoRequest()
                {
                    Descricao = "Produto Teste",
                    EAN = "123456789",
                    ValorCompra = -10,
                    ValorVenda = 50
                };

                await Assert.ThrowsExceptionAsync<InvalidDataException>
                (
                    () => servico.AdicionarAsync(dto)
                );
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }
        }

        [TestMethod]
        [Owner(C_OWNER)]
        [TestCategory(C_CATEGORY)]
        public async Task ProdutoServico_AdicionarAsync_FalhaValorVendaNegativo()
        {
            try
            {
                using var context = GetSqlServerDatabaseContext(Guid.NewGuid().ToString());

                var servico = GetProdutoServicoValidJWT(context);

                var dto = new ProdutoDTO.ProdutoRequest()
                {
                    Descricao = "Produto Teste",
                    EAN = "123456789",
                    ValorCompra = 10,
                    ValorVenda = -50
                };

                await Assert.ThrowsExceptionAsync<InvalidDataException>
                (
                    () => servico.AdicionarAsync(dto)
                );
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }
        }

        [TestMethod]
        [Owner(C_OWNER)]
        [TestCategory(C_CATEGORY)]
        public async Task ProdutoServico_AtualizarAsync_Sucesso()
        {
            try
            {
                using var context = GetSqlServerDatabaseContext(Guid.NewGuid().ToString());

                var servico = GetProdutoServicoValidJWT(context);

                var dtoAdicionar = new ProdutoDTO.ProdutoRequest()
                {
                    Descricao = "Produto Antigo",
                    EAN = "111",
                    ValorCompra = 50,
                    ValorVenda = 80
                };

                await servico.AdicionarAsync(dtoAdicionar);

                var produto = (await servico.ObterTodosAsync()).FirstOrDefault();

                var dtoAtualizar = new ProdutoDTO.ProdutoRequestWithId()
                {
                    Id = produto.Id,
                    Descricao = "Produto Novo",
                    EAN = "222",
                    ValorCompra = 100,
                    ValorVenda = 200
                };

                await servico.AtualizarAsync(dtoAtualizar);

                var produtoAtualizado = await servico.ObterPorIdAsync(produto.Id);

                Assert.IsNotNull(produtoAtualizado);
                Assert.AreEqual("PRODUTO NOVO", produtoAtualizado.Descricao);
                Assert.AreEqual("222", produtoAtualizado.EAN);
                Assert.AreEqual(100, produtoAtualizado.ValorCompra);
                Assert.AreEqual(200, produtoAtualizado.ValorVenda);
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }
        }

        [TestMethod]
        [Owner(C_OWNER)]
        [TestCategory(C_CATEGORY)]
        public async Task ProdutoServico_ObterPorIdAsync_Sucesso()
        {
            try
            {
                using var context = GetSqlServerDatabaseContext(Guid.NewGuid().ToString());

                var servico = GetProdutoServicoValidJWT(context);

                var dto = new ProdutoDTO.ProdutoRequest()
                {
                    Descricao = "Teclado",
                    EAN = "333",
                    ValorCompra = 70,
                    ValorVenda = 120
                };

                await servico.AdicionarAsync(dto);

                var produto = (await servico.ObterTodosAsync()).FirstOrDefault();

                var produtoPorId = await servico.ObterPorIdAsync(produto.Id);

                Assert.IsNotNull(produtoPorId);
                Assert.AreEqual(produto.Id, produtoPorId.Id);
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }
        }

        [TestMethod]
        [Owner(C_OWNER)]
        [TestCategory(C_CATEGORY)]
        public async Task ProdutoServico_ObterTodosAsync_Sucesso()
        {
            try
            {
                using var context = GetSqlServerDatabaseContext(Guid.NewGuid().ToString());

                var servico = GetProdutoServicoValidJWT(context);

                await servico.AdicionarAsync(new ProdutoDTO.ProdutoRequest()
                {
                    Descricao = "Produto 1",
                    EAN = "111",
                    ValorCompra = 10,
                    ValorVenda = 20
                });

                await servico.AdicionarAsync(new ProdutoDTO.ProdutoRequest()
                {
                    Descricao = "Produto 2",
                    EAN = "222",
                    ValorCompra = 30,
                    ValorVenda = 50
                });

                var produtos = await servico.ObterTodosAsync();

                Assert.IsNotNull(produtos);
                Assert.AreEqual(2, produtos.Count());
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }
        }

        [TestMethod]
        [Owner(C_OWNER)]
        [TestCategory(C_CATEGORY)]
        public async Task ProdutoServico_RemoverAsync_Sucesso()
        {
            try
            {
                using var context = GetSqlServerDatabaseContext(Guid.NewGuid().ToString());

                var servico = GetProdutoServicoValidJWT(context);

                var dto = new ProdutoDTO.ProdutoRequest()
                {
                    Descricao = "Headset",
                    EAN = "444",
                    ValorCompra = 150,
                    ValorVenda = 250
                };

                await servico.AdicionarAsync(dto);

                var produto = (await servico.ObterTodosAsync()).FirstOrDefault();

                await servico.RemoverAsync(produto.Id);

                var produtos = await servico.ObterTodosAsync();

                Assert.AreEqual(0, produtos.Count());
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }
        }

        [TestMethod]
        [Owner(C_OWNER)]
        [TestCategory(C_CATEGORY)]
        public void ProdutoServico_Instanciar_Falha()
        {
            try
            {
                using var context = GetSqlServerDatabaseContext(Guid.NewGuid().ToString());

                Assert.ThrowsException<InvalidDataException>
                (
                    () => GetProdutoServicoInvalidJWT(context)
                );
            }
            catch (Exception ex)
            {
                Assert.Fail(ex.Message);
            }
        }
    }
}