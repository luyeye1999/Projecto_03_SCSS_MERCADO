using SCSS_MERCADO.Excepcoes;
using SCSS_MERCADO.Modelos;
using SCSS_MERCADO.Repositorios;

namespace SCSS_MERCADO.Servicos
{
    public class GestorInventario
    {
        private readonly ProdutoRepositorio      _repoProduto      = new ProdutoRepositorio();
        private readonly CategoriaRepositorio    _repoCategoria    = new CategoriaRepositorio();
        private readonly FornecedorRepositorio   _repoFornecedor   = new FornecedorRepositorio();
        private readonly MovimentacaoRepositorio _repoMovimentacao = new MovimentacaoRepositorio();
        private readonly UsuarioRepositorio      repoUsuario      = new UsuarioRepositorio();

        // ── Produtos 
        public int CriarProduto(Produto produto)
        {
            produto.Validar();
            return _repoProduto.Inserir(produto);
        }

        public void ActualizarProduto(Produto produto)
        {
            produto.Validar();
            _repoProduto.Actualizar(produto);
        }

        public void EliminarProduto(int id)
        {
            _repoProduto.ObterOuLancar(id);
            _repoProduto.Eliminar(id);
        }

        public Produto ObterProduto(int id)
        {
            return _repoProduto.ObterOuLancar(id);
        }

        public List<Produto> ListarProdutos()
        {
            return _repoProduto.ObterTodos();
        }

        public List<Produto> PesquisarProdutos(string texto)
        {
            return _repoProduto.Pesquisar(texto);
        }

        // ── Stock 
        public void RegistarEntradaStock(int produtoId, int quantidade,
            int? fornecedorId, decimal precoUnitario,
            string numeroFactura, string observacoes)
        {
            if (quantidade <= 0)
                throw new QuantidadeInvalidaException(quantidade);

            Movimentacao mov = new Movimentacao();
            mov.ProdutoId        = produtoId;
            mov.FornecedorId     = fornecedorId;
            mov.TipoMovimentacao = TipoMovimentacao.Entrada;
            mov.Quantidade       = quantidade;
            mov.PrecoUnitario    = precoUnitario;
            mov.NumeroFactura    = numeroFactura;
            mov.Observacoes      = observacoes;
            mov.DataMovimentacao = DateTime.Now;

            _repoMovimentacao.Inserir(mov);
        }

        public void RegistarSaidaStock(int produtoId, int quantidade, string observacoes)
        {
            if (quantidade <= 0)
                throw new QuantidadeInvalidaException(quantidade);

            Produto p = _repoProduto.ObterOuLancar(produtoId);

            if (p.QuantidadeActual < quantidade)
                throw new StockInsuficienteException(p.Nome, p.QuantidadeActual, quantidade);

            Movimentacao mov = new Movimentacao();
            mov.ProdutoId        = produtoId;
            mov.TipoMovimentacao = TipoMovimentacao.Saida;
            mov.Quantidade       = quantidade;
            mov.PrecoUnitario    = p.PrecoVenda;
            mov.Observacoes      = observacoes;
            mov.DataMovimentacao = DateTime.Now;

            _repoMovimentacao.Inserir(mov);
        }

        // ── Alertas 
        public List<Produto> VerificarAlertasStock()
        {
            List<Produto> todos = _repoProduto.ObterTodos();
            List<Produto> alertas = new List<Produto>();

            foreach (Produto p in todos)
            {
                if (p.VerificarAlerta()) alertas.Add(p);
            }

            return alertas;
        }

        public List<Produto> ObterProdutosEmRuptura()
        {
            return _repoProduto.ObterEmAlerta();
        }

        // ── Financeiro 
        public decimal CalcularValorTotalCusto()
        {
            decimal total = 0;
            foreach (Produto prod in _repoProduto.ObterTodos())
            {
                total += prod.ValorStockCusto;
            }
            return total;
        }

        public decimal CalcularValorTotalVenda()
        {
            decimal total = 0;
            foreach (Produto p in _repoProduto.ObterTodos())
            {
                total += p.ValorStockVenda;
            }
            return total;
        }

        // ── Categorias 
        public int CriarCategoria(Categoria categoria)
        {
            return _repoCategoria.Inserir(categoria);
        }

        public void ActualizarCategoria(Categoria categoria)
        {
            _repoCategoria.Actualizar(categoria);
        }

        public void EliminarCategoria(int id)
        {
            _repoCategoria.Eliminar(id);
        }

        public List<Categoria> ListarCategorias()
        {
            return _repoCategoria.ObterTodos();
        }

        // ── Fornecedores 
        public int CriarFornecedor(Fornecedor fornecedor)
        {
            return _repoFornecedor.Inserir(fornecedor);
        }

        public void ActualizarFornecedor(Fornecedor fornecedor)
        {
            _repoFornecedor.Actualizar(fornecedor);
        }

        public void EliminarFornecedor(int id)
        {
            _repoFornecedor.Eliminar(id);
        }

        public List<Fornecedor> ListarFornecedores()
        {
            return _repoFornecedor.ObterTodos();
        }

        // ── Movimentacoes 
        public List<Movimentacao> ListarMovimentacoes()
        {
            return _repoMovimentacao.ObterTodos();
        }

        public List<Movimentacao> MovimentacoesPorPeriodo(DateTime inicio, DateTime fim)
        {
            return _repoMovimentacao.PorPeriodo(inicio, fim);
        }

        // ── Utilizadores 
        public Usuario? Autenticar(string username, string senha)
        {
            return repoUsuario.Autenticar(username, senha);
        }
        public int CriarUtilizador(Usuario usuario)
        {
            if (repoUsuario.UsernameExiste(usuario.Username))
                throw new Exception("O username '" + usuario.Username + "' ja existe.");

            return repoUsuario.Inserir(usuario);
        }
        public void ActualizarUtilizador(Usuario usuario)
        {
            if (repoUsuario.UsernameExiste(usuario.Username, usuario.Id))
                throw new Exception("O username '" + usuario.Username + "' ja esta em uso.");

            repoUsuario.Actualizar(usuario);
        }
        public void AlterarSenha(int id, string novaSenha)
        {
            repoUsuario.ActualizarSenha(id, novaSenha);
        }
        public void EliminarUtilizador(int id)
        {
            repoUsuario.Eliminar(id);
        }
        public List<Usuario> ListarUtilizadores()
        {
            return repoUsuario.ObterTodos();
        }
        public Usuario? ObterUtilizador(int id)
        {
            return repoUsuario.ObterPorId(id);
        }

        public bool ExisteQualquerUtilizador()
        {
            return repoUsuario.ExisteQualquerUtilizador();
        }
    }
}
