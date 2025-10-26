using ProductClientHub.API.Infrastructure;
using ProductClientHub.Exceptions.ExceptionBase;

namespace ProductClientHub.API.UseCases.Products.Delete
{
    public class DeleteProductsUseCase
    {
      public void Execute(Guid id)
        {
           var dbContext = new ProductClientHubDbContext();


            var entity = dbContext.Products.FirstOrDefault(client => client.Id == id ); 
            if (entity == null)
           throw new NotFoundException("Produto Não ENCONTRADO");







            dbContext.Products.Remove(entity);

            dbContext.SaveChanges();
        }   
    }
}
