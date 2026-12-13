using Discount.Application.Protos;

namespace Basket.Application.GrpcService
{
    public class DiscountGrpcService(DiscountProtoService.DiscountProtoServiceClient client)
    {
        public async Task<CouponModel> GetDiscountByName(string productName)
        {
            var discountRequest = new GetDiscountRequest()
            {
                ProductName = productName
            };
            return await client.GetDiscountByNameAsync(discountRequest);
        }

        public async Task<CouponModel> GetDiscountByProductId(string productId)
        {
            var request = new GetDiscountByIdRequest()
            {
                ProductId = productId
            };
            var result=await client.GetDiscountByIdAsync(request);
            return result;
        }

    }
}
