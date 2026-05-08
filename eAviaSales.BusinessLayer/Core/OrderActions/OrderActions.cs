using AutoMapper;
using eAviaSales.DataAccess.Context;
using eAviaSales.Domain.Entities;
using eAviaSales.Domain.Models;
using System.Security.Claims;

namespace eAviaSales.BusinessLayer.Core.OrderActions
{
    public class OrderActions
    {
        private readonly IMapper _mapper;

        public OrderActions(IMapper mapper)
        {
            _mapper = mapper;
        }

        protected List<OrderDto> GetAllOrders()
        {
            using var ctx = new OrderContext();
            return _mapper.Map<List<OrderDto>>(ctx.Orders.ToList());
        }

        protected List<OrderDto> GetOrdersByUser(ClaimsPrincipal principal)
        {
            var userId = ExtractUserId(principal);
            using var ctx = new OrderContext();
            return _mapper.Map<List<OrderDto>>(ctx.Orders.Where(o => o.UserId == userId).ToList());
        }

        protected OrderDto CreateOrder(ClaimsPrincipal principal, OrderDto dto)
        {
            var userId = ExtractUserId(principal);
            using var productCtx = new ProductContext();
            var product = productCtx.Products.FirstOrDefault(p => p.Id == dto.ProductId)
                ?? throw new InvalidOperationException("Product not found");

            product.DecreaseStock(dto.Quantity);
            productCtx.SaveChanges();

            using var orderCtx = new OrderContext();
            var order = _mapper.Map<OrderData>(dto);
            order.UserId = userId;
            order.CalculateTotal(product.Price);
            orderCtx.Orders.Add(order);
            orderCtx.SaveChanges();

            return _mapper.Map<OrderDto>(order);
        }

        protected OrderDto? UpdateOrder(int id, ClaimsPrincipal principal, string status)
        {
            using var ctx = new OrderContext();
            var order = ctx.Orders.FirstOrDefault(o => o.Id == id);
            if (order == null) return null;

            order.Status = status;
            ctx.SaveChanges();
            return _mapper.Map<OrderDto>(order);
        }

        protected bool DeleteOrder(int id)
        {
            using var ctx = new OrderContext();
            var order = ctx.Orders.FirstOrDefault(o => o.Id == id);
            if (order == null) return false;
            ctx.Orders.Remove(order);
            ctx.SaveChanges();
            return true;
        }

        protected static int ExtractUserId(ClaimsPrincipal principal)
        {
            var value = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(value))
                throw new UnauthorizedAccessException("User identity not found in token");
            return int.Parse(value);
        }
    }
}