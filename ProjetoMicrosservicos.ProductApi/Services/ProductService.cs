using AutoMapper;
using ProjetoMicrosservicos.ProductApi.DTOs;
using ProjetoMicrosservicos.ProductApi.Models;
using ProjetoMicrosservicos.ProductApi.Models.Repositories;

namespace ProjetoMicrosservicos.ProductApi.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public ProductService(IProductRepository productRepository, IMapper mapper)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductDTO>> GetProducts()
        {
            IEnumerable<Product> productsEntity = await _productRepository.GetAll();
            return _mapper.Map<IEnumerable<ProductDTO>>(productsEntity);
        }
        public async Task<ProductDTO> GetProductById(int id)
        {
            Product productEntity = await _productRepository.GetById(id);
            return _mapper.Map<ProductDTO>(productEntity);
        }
        public async Task AddProduct(ProductDTO productDTO)
        {
            Product productEntity = _mapper.Map<Product>(productDTO);
            await _productRepository.Create(productEntity);
            productDTO.Id = productEntity.Id;
        }
        public async Task UpdateProduct(ProductDTO productDTO)
        {
            Product productEntity = _mapper.Map<Product>(productDTO);
            await _productRepository.Update(productEntity);
        }
        public async Task RemoveProduct(int id)
        {
            Product productEntity = await _productRepository.GetById(id);
            await _productRepository.Delete(productEntity.Id);
        }
    }
}
