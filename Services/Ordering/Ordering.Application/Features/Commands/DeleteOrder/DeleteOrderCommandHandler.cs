using MediatR;
using Ordering.Core.Exceptions;
using Ordering.Core.Repositories;

namespace Ordering.Application.Features.Commands.DeleteOrder
{
    public class DeleteOrderCommand:IRequest
    {
        public int Id { get; set; }
    }
    public class DeleteOrderCommandHandler(IOrderRepository orderRepository):IRequestHandler<DeleteOrderCommand>
    {
        public async Task Handle(DeleteOrderCommand request, CancellationToken cancellationToken)
        {
            var order = await orderRepository.GetByIdAsync(request.Id);
            if (order == null) throw new GlobalNotFoundException(nameof(order), request.Id);
            orderRepository.DeleteAsync(order);
        }
    }
}
