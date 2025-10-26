using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using ProductClientHub.Communication.Responses;
using ProductClientHub.Exceptions.ExceptionBase;

namespace ProductClientHub.API.filters
{
    public class ExceptionFilter : IExceptionFilter
    {
        public void OnException(ExceptionContext context)
        {
            if (context.Exception is ProductClientHubException productClientException)
            {
                context.HttpContext.Response.StatusCode = (int)productClientException.GetHttpStatusCode();
                context.Result = new ObjectResult(new ResponseErrorMessages(productClientException.GetErrors()));
            }
            else
            {

            }
        }
        private void ThrowUnknownError(ExceptionContext context)
        {
            context.HttpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
           
        }
    }
}
