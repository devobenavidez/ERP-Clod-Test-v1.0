using Microsoft.AspNetCore.Mvc;
using MediatR;
using Celuweb.ERPCloud.Products.Application.Commands.CreateProducts;
using Celuweb.ERPCloud.Products.Application.Queries.GetProductss;
using Celuweb.ERPCloud.Products.Application.Queries.GetProductsById;
using Celuweb.ERPCloud.Products.Application.Queries.GetProductsReport;
using Celuweb.ERPCloud.Products.Application.DTOs;
using Celuweb.ERPCloud.Products.Application.DTOs.Reports;

namespace Celuweb.ERPCloud.Products.Api.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/products")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Create a new 
    /// </summary>
    /// <param name="command">Products data to create</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Created  ID</returns>
    [HttpPost]
    [ProducesResponseType(typeof(long), 201)]
    [ProducesResponseType(400)]
    public async Task<ActionResult<long>> CreateProducts(
        [FromBody] CreateProductsCommand command,
        CancellationToken cancellationToken)
    {
        try
        {
            var id = await _mediator.Send(command, cancellationToken);
            return CreatedAtAction(nameof(GetProductss), new { id }, id);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Get all s
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>List of s</returns>
    [HttpGet]
    [ProducesResponseType(typeof(List<ProductsDto>), 200)]
    public async Task<ActionResult<List<ProductsDto>>> GetProductss(CancellationToken cancellationToken)
    {
        var query = new GetProductssQuery();
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Get a  by ID
    /// </summary>
    /// <param name="id">Products ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Products data</returns>
    [HttpGet("{id:long}")]
    [ProducesResponseType(typeof(ProductsDto), 200)]
    [ProducesResponseType(404)]
    public async Task<ActionResult<ProductsDto>> GetProductsById(
        [FromRoute] long id,
        CancellationToken cancellationToken)
    {
        try
        {
            var query = new GetProductsByIdQuery(id);
            var result = await _mediator.Send(query, cancellationToken);
            
            if (result == null)
                return NotFound(new { message = $"Products with ID {id} not found" });
                
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Products module health check
    /// </summary>
    /// <returns>Module status</returns>
    [HttpGet("health")]
    [ProducesResponseType(200)]
    public ActionResult GetHealth()
    {
        return Ok(new { 
            module = "Products", 
            status = "Healthy", 
            timestamp = DateTime.UtcNow,
            version = "1.0"
        });
    }

    /// <summary>
    /// Get  report with additional data
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Products report data</returns>
    [HttpGet("report")]
    [ProducesResponseType(typeof(IEnumerable<ProductReportDto>), 200)]
    public async Task<ActionResult<IEnumerable<ProductReportDto>>> GetProductsReport(CancellationToken cancellationToken)
    {
        try
        {
            var query = new GetProductsReportQuery();
            var result = await _mediator.Send(query, cancellationToken);
            
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
