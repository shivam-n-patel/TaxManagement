using Microsoft.AspNetCore.Mvc;
using TaxManagement.BusinessLayer.Interfaces;
using TaxManagement.BusinessLayer.ViewModels;
using TaxManagement.Exceptions;
using TaxManagement.Entities.Models;

namespace TaxManagement.Controllers
{

    [Route("taxmanagement/api/tax")]
    [ApiController]
    public class TaxController(ITaxService taxService, ILogger<TaxController> logger) : ControllerBase
    {
        private readonly ITaxService _taxService = taxService;
        private readonly ILogger<TaxController> _logger = logger;

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Response<TaxViewModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetTaxById(long id)
        {
            try
            {
                TaxViewModel tax = await _taxService.GetTaxByIdAsync(id);
                return Ok(value: new Response<TaxViewModel>
                {
                    Status = "Success",
                    Message = "Tax record retrieved successfully.",
                    Data = tax
                });
            }
            catch (TaxNotFoundException ex)
            {
                return NotFound(new Response<object>
                {
                    Status = "Error",
                    Message = ex.Message,
                    Data = null
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while retrieving tax record with ID {TaxId}.", id);
                return StatusCode(StatusCodes.Status500InternalServerError, new Response<object>
                {
                    Status = "Error",
                    Message = "An unexpected error occurred.",
                    Data = null
                });
            }
        }

        [HttpGet]
        [ProducesResponseType(typeof(Response<IEnumerable<TaxViewModel>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetAllTaxes()
        {
            try
            {
                IEnumerable<TaxViewModel> taxes = await _taxService.GetAllTaxesAsync();
                return Ok(value: new Response<IEnumerable<TaxViewModel>>
                {
                    Status = "Success",
                    Message = "Taxes retrieved successfully",
                    Data = taxes
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred while retrieving taxes");
                return StatusCode(statusCode: StatusCodes.Status500InternalServerError, value: new Response<object>
                {
                    Status = "Error",
                    Message = "An unexpected error occurred.",
                    Data = null
                });
            }

        }

        [HttpPost]
        [ProducesResponseType(typeof(Response<TaxViewModel>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateTax([FromBody] TaxViewModel tax)
        {
            try
            {
                TaxViewModel createdTax = await _taxService.CreateTaxAsync(tax);
                return CreatedAtAction(
                    actionName: nameof(GetTaxById),
                    routeValues: new { id = createdTax.TaxFormId },
                    value: new Response<TaxViewModel>
                    {
                        Status = "Success",
                        Message = "Record created successfully.",
                        Data = createdTax
                    }
                );

            }
            catch (Exception ex)
            {
                _logger.LogError(exception: ex, message: "An unexpected error occurred while Creating a Tax Record.");
                return StatusCode(statusCode: StatusCodes.Status500InternalServerError, value: new Response<object>
                {
                    Status = "Error",
                    Message = "An unexpected error occurred.",
                    Data = null
                });
            }
        }

        [HttpPut]
        [ProducesResponseType(typeof(Response<TaxViewModel>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateTax([FromBody] TaxViewModel tax)
        {
            try
            {
                TaxViewModel updatedTax = await _taxService.UpdateTaxAsync(tax);
                return Ok(value: new Response<TaxViewModel>
                {
                    Status = "Success",
                    Message = "Tax record updated successfully.",
                    Data = updatedTax
                });
            }
            catch (TaxNotFoundException ex)
            {
                return NotFound(new Response<object>
                {
                    Status = "Error",
                    Message = ex.Message,
                    Data = null
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(exception: ex, message: "An unexpected error occurred while Updating the Tax Record.");
                return StatusCode(statusCode: StatusCodes.Status500InternalServerError, value: new Response<object>
                {
                    Status = "Error",
                    Message = "An unexpected error occurred.",
                    Data = null
                });
            }
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteTax(long id)
        {
            try
            {
                await _taxService.DeleteTaxByIdAsync(id);
                return NoContent();
            }
            catch (TaxNotFoundException ex)
            {
                return NotFound(value: new Response<object>
                {
                    Status = "Error",
                    Message = ex.Message,
                    Data = null
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(exception: ex, message: "An unexpected error occurred while Deleting the Tax Record.");
                return StatusCode(statusCode: StatusCodes.Status500InternalServerError, value: new Response<object>
                {
                    Status = "Error",
                    Message = "An unexpected error occurred.",
                    Data = null
                });
            }
        }

        [HttpDelete]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(Response<object>), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteAllTaxes()
        {
            try
            {
                await _taxService.DeleteAllTaxesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(exception: ex, message: "An unexpected error occurred while Deleting All Tax Records.");
                return StatusCode(statusCode: StatusCodes.Status500InternalServerError, value: new Response<object>
                {
                    Status = "Error",
                    Message = "An unexpected error occurred.",
                    Data = null
                });
            }
        }


    }
}