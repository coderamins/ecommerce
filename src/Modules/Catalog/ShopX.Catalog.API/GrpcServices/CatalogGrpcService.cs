using Grpc.Core;
using Shopx.Catalog.Grpc.Protos;
using ShopX.Catalog.Application.Common.Interfaces;
using static Shopx.Catalog.Grpc.Protos.CatalogGrpcService;

namespace ShopX.Catalog.API.GrpcServices
{
    public class CatalogGrpcService : CatalogGrpcServiceBase
    {
        private readonly ICatalogDbContext _db;

        public CatalogGrpcService(ICatalogDbContext dbcatalogDbContext)
        {
            _db = dbcatalogDbContext;
        }

        public override async Task<ProductReply> GetProduct(GetProductRequest request, ServerCallContext context)
        {
            var product = await _db.Products.FindAsync(Guid.Parse(request.ProductId));

            if (product is null)
                throw new RpcException(new Status(StatusCode.NotFound, "Product not found"));

            return new ProductReply
            {
                Id = product.Id.ToString(),
                Name = product.Name,
                Price = (double)product.Price
            };
        }
    }
}
