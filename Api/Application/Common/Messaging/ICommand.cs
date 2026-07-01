using Api.Domain.Common;
using MediatR;

namespace Api.Application.Common.Messaging;

public interface ICommand : IRequest<Result> { }

public interface ICommand<TResponse> : IRequest<Result<TResponse>> { }
