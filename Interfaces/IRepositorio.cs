namespace SCSS_MERCADO.Interfaces
{
    public interface IRepositorio<T>
    {
        int Inserir(T entidade);
        bool Actualizar(T entidade);
        bool Eliminar(int id);
        T? ObterPorId(int id);
        List<T> ObterTodos();
    }
}
