using ProductClientHub.API.Infrastructure;
using ProductClientHub.API.UseCases.Clients.SharedValidator;
using ProductClientHub.Communication.Requests;
using ProductClientHub.Exceptions.ExceptionBase;

namespace ProductClientHub.API.UseCases.Clients.Update
{
    public class UpdateClientUseCase
    {
        public void Execute(Guid clientId, RequestClientJson resquest)
        {
            Validate(resquest);
         
            var dbContext = new ProductClientHubDbContext();

            var entity = dbContext.Clients.FirstOrDefault(client => client.Id == clientId);
            if (entity is null)
            
                throw new NotFoundException("Cliente não encontrado");
            entity.Name = resquest.Name;
            entity.Email = resquest.Email;

            dbContext.Clients.Update(entity);
            dbContext.SaveChanges();

        }
        private void Validate(RequestClientJson resquest)
        {
            var validator = new RequestClientValidator();
            var result = validator.Validate(resquest);
            if (result.IsValid == false)
            {
                var errors = result.Errors.Select(failure => failure.ErrorMessage).ToList();
                throw new ErrorOnValidationException(errors);
            }
        }
    }
}