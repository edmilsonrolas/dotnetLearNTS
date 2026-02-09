using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.Dtos.Stock;
using api.Mappers;
using api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace api.Controllers
{
    [Route("api/stock")]
    [ApiController]
    public class StockController : ControllerBase
    {
        private readonly ApplicationDBContext _context; // Private field to hold the database context, allowing for interaction with the database to perform CRUD operations on Stock entities.
        public StockController(ApplicationDBContext context)
        {
            _context = context; // Constructor that takes an ApplicationDBContext as a parameter and assigns it to the private field, enabling dependency injection of the database context into the controller.
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()  
        {
            var stockDtos = await _context.Stocks
                .Select(stock => stock.ToStockDto()) // Retrieve all Stock entities from the database, convert each to a StockDto using the ToStockDto extension method, and return the list of StockDto objects.
                .ToListAsync();
            return Ok(stockDtos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)    // Retrieve a single Stock entity from the database based on the provided id, convert it to a StockDto using the ToStockDto extension method, and return it. If the Stock entity is not found, return a NotFound response.
        {
            var stock = await _context.Stocks.FindAsync(id);
            if (stock == null)
            {
                return NotFound();
            }
            return Ok(stock.ToStockDto());
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateStockRequestDto stockDto)  // Create a new Stock entity in the database using the data provided in the CreateStockRequestDto, convert it to a Stock model using the ToStockFromCreateDto extension method, add it to the database context, save changes to persist it, and return a CreatedAtAction response with the location of the newly created resource.
        {
            var stockModel = stockDto.ToStockFromCreateDto();
            await _context.Stocks.AddAsync(stockModel);

            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = stockModel.Id }, stockModel.ToStockDto());
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateStockRequestDto updateDto)
        {
            var stockModel = await _context.Stocks.FirstOrDefaultAsync(x => x.Id == id);

            if (stockModel == null)
            {
                return NotFound();
            }

            stockModel.Symbol = updateDto.Symbol;
            stockModel.CompanyName = updateDto.CompanyName;
            stockModel.Purchase = updateDto.Purchase;
            stockModel.LastDiv = updateDto.LastDiv;
            stockModel.Industry = updateDto.Industry;
            stockModel.MarketCap = updateDto.MarketCap;

            await _context.SaveChangesAsync();

            return Ok(stockModel.ToStockDto());
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var stockModel = await _context.Stocks.FirstOrDefaultAsync(x => x.Id == id);

            if (stockModel == null)
            {
                return NotFound();
            }

            _context.Stocks.Remove(stockModel);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}