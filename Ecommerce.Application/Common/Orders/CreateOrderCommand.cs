using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MediatR;

namespace Ecommerce.Application.Common.Orders
{
    public record CreateOrderCommand(List<Guid> ProductIds) : IRequest<Guid>;
}
