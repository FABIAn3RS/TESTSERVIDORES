using MediatR;

namespace Api.Controllers;

public partial class UsersController : ApiController
{
    public UsersController(ISender sender)
        : base(sender) { }
}
