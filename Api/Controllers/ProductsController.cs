using MediatR;

namespace Api.Controllers;

public partial class ProductsController : ApiController
{
    public ProductsController(ISender sender)
        : base(sender) { }
}
