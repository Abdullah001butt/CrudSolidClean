using CrudSolidClean.Application.ProductDTOs;
using CrudSolidClean.Domain.ProductEntity;

namespace CrudSolidClean.Application.MappingInterface
{
    public interface IProductMapper
    {
        ProductDto MapToDto(Product product);
        Product MapToEntity(CreateProductDto createDto);
        Product MapToEntity(UpdateProductDto updateDto);
    }
}
