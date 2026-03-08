using DientesLimpios.Application.Excepciones;
using FluentValidation;
using FluentValidation.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace DientesLimpios.Application.Utilidades.Mediador
{
    public class SimpleMediator : IMediator
    {
        private readonly IServiceProvider _serviceProvider;
        public SimpleMediator(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }
        public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request)
        {
            var tipoValidador = typeof(IValidator<>).MakeGenericType(request.GetType());

            var validador = _serviceProvider.GetService(tipoValidador);

            if (validador is not null)
            {
                var metodoValidate = tipoValidador.GetMethod("ValidateAsync")!;
                var tareaValidar = (Task)metodoValidate.Invoke(validador, new object[] { request, CancellationToken.None })!;

                await tareaValidar.ConfigureAwait(false);

                var result = tareaValidar.GetType().GetProperty("Result");
                var validationResult = (ValidationResult)result!.GetValue(tareaValidar)!;

                if (!validationResult.IsValid)
                {
                    throw new CustomValidationException(validationResult);
                }
            }

            var tipoDeCaso = typeof(IRequestHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));
            var handler = _serviceProvider.GetService(tipoDeCaso);
            if (handler == null)
            { 
                throw new MediatorException($"No se encontró un handler para el tipo de solicitud {request.GetType().Name}");
            }
            var metodoHandle = tipoDeCaso.GetMethod("Handle")!;

            return await (Task<TResponse>)metodoHandle.Invoke(handler, new object[] { request })!;
        }

    }
}
