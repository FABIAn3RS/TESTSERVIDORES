using Api.Domain.Common;
using MediatR;

namespace Api.Application.Common.Messaging;

public interface IQuery<TResponse> : IRequest<Result<TResponse>>
{
}
