using FluentValidation;
using MediatR;

namespace Application.Common.Behaviors;

public class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>>validators): IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        if(validators.Any())
        {
            var context = new ValidationContext<TRequest>(request);
            var validationResults = await Task.WhenAll(validators.Select(v => v.ValidateAsync(context, ct)));
            var failures = validationResults.SelectMany(r => r.Errors).Where(f => f != null).ToList();

            if(failures.Count !=0)
                throw new ValidationException(
                    failures.GroupBy(e => e.PropertyName).ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()));
        }
        return await next();
        #region IntilleLens
        //if(validators.Any())
        //{
        //    var context = new ValidationContext<TRequest>(request);
        //    var failures = validators.Select(v => v.Validate(context)).SelectMany(r => r.Errors).ToList();
        //    if(failures.Any())
        //    {
        //        throw new ValidationException(failures.GroupBy(e => e.PropertyName).ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray()));
        //    }
        //}
        //return await next(); 
        #endregion
    }
}
