using Xunit;
using FluentAssertions;
using Celuweb.ERPCloud.Products.Application.Queries.GetProductss;
using Moq;
using Celuweb.ERPCloud.Products.Application.Interfaces;
using Celuweb.ERPCloud.Products.Application.DTOs;

namespace Celuweb.ERPCloud.Products.Application.Tests.Queries;

public class GetProductssHandlerTests
{
    [Fact]
    public async Task Handle_ShouldReturnEmptyProductsList_WhenNoDataExists()
    {
        // Arrange
        var mockRepository = new Mock<IProductReadRepository>();
        mockRepository.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new List<ProductsDto>());
        
        var handler = new GetProductssHandler(mockRepository.Object);
        var query = new GetProductssQuery();

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }
}
