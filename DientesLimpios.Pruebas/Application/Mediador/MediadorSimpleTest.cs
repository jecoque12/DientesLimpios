using DientesLimpios.Application.Excepciones;
using DientesLimpios.Application.Utilidades.Mediador;
using FluentValidation;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace DientesLimpios.Pruebas.Application.Mediador
{
    [TestClass]
    public class MediadorSimpleTest
    {
        public class RequestFalse : IRequest<string> {
            public required string Nombre { get; set; }
        }
        public class HandlerFalse : IRequestHandler<RequestFalse, string>
        {
            public Task<string> Handle(RequestFalse request)
            {
                return Task.FromResult("Respuesta");
            }
        }
        public class ValidatorRequestFalse: AbstractValidator<RequestFalse>
        {
            public ValidatorRequestFalse()
            {
                RuleFor(x => x.Nombre).Empty();
            }
        }

        [TestMethod]
        public async Task Send_LlamaMetodoHandler()
        {
            var request = new RequestFalse() { Nombre="a"};

            var casoDeUsoMock = Substitute.For<IRequestHandler<RequestFalse, string>>();

            var serviceProvider = Substitute.For<IServiceProvider>();

            serviceProvider
                .GetService(typeof(IRequestHandler<RequestFalse, string>))
                .Returns(casoDeUsoMock);
            var medidador = new SimpleMediator(serviceProvider);

            var resultado = await medidador.Send(request);

            await casoDeUsoMock.Received(1).Handle(request);
        }
        [TestMethod]
        public async Task Send_SinHandlerLanzaExcepcion()
        {
            var request = new RequestFalse() { Nombre = "A"};

            var casoDeUsoMock = Substitute.For<IRequestHandler<RequestFalse, string>>();

            var serviceProvider = Substitute.For<IServiceProvider>();

            serviceProvider
                .GetService(typeof(IRequestHandler<RequestFalse, string>));

            var medidador = new SimpleMediator(serviceProvider);

            await Assert.ThrowsExactlyAsync<MediatorException>(async () =>
            {
                var resultado = await medidador.Send(request);

            });
        }
        [TestMethod]
        public async Task Send_ComandoNoValido_LanzaExcepcion()
        {
            var request = new RequestFalse() { Nombre = "a" };

            var serviceProvider = Substitute.For<IServiceProvider>();

            var validator = new ValidatorRequestFalse();

            serviceProvider
                .GetService(typeof(IValidator<RequestFalse>))
                .Returns(validator);

            var mediator = new SimpleMediator(serviceProvider);


            await Assert.ThrowsExactlyAsync<CustomValidationException>(async () =>
            {
                await mediator.Send(request);
            });
        }
    }
}