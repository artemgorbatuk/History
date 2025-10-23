using Microsoft.AspNetCore.Mvc;
using Services.Api;
using Services.Models;

namespace WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonController : ControllerBase
    {
        private readonly IPersonService _personService;

        public PersonController(IPersonService personService)
        {
            _personService = personService;
        }

        // GET: api/person/create
        [HttpGet("create")]
        public async Task<ActionResult<PersonDisplayCreateResponse>> CreateAsync()
        {
            try
            {
                var result = await _personService.DisplayCreatePageAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // POST: api/person
        [HttpPost]
        public async Task<ActionResult<PersonCreateResponse>> CreateAsync([FromBody] PersonCreateRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var result = await _personService.CreateAsync(request);
                return Created($"/api/person/{result.Id}", result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET: api/person/{id}/update
        [HttpGet("{id}/update")]
        public async Task<ActionResult<PersonDisplayUpdateResponse>> UpdateAsync(int id)
        {
            try
            {
                var request = new PersonDisplayUpdateRequest { Id = id };
                var result = await _personService.DisplayUpdatePageAsync(request);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT: api/person/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult<PersonUpdateResponse>> UpdateAsync(int id, [FromBody] PersonUpdateRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                if (id != request.Id)
                {
                    return BadRequest(new { message = "ID mismatch" });
                }

                var result = await _personService.UpdateAsync(request);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET: api/person/{id}/delete
        [HttpGet("{id}/delete")]
        public async Task<ActionResult<PersonDisplayDeleteResponse>> GetDeleteAsync(int id)
        {
            try
            {
                var request = new PersonDisplayDeleteRequest { Id = id };
                var result = await _personService.DisplayDeletePageAsync(request);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE: api/person/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult<PersonDeleteResponse>> DeleteAsync(int id)
        {
            try
            {
                var request = new PersonDeleteRequest { Id = id };
                var result = await _personService.DeleteAsync(request);
                
                if (!result.Success)
                {
                    return NotFound(result);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET: api/person/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<PersonDisplayInfoResponse>> GetInfoAsync(int id)
        {
            try
            {
                var request = new PersonDisplayInfoRequest { Id = id };
                var result = await _personService.DisplayInfoPageAsync(request);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET: api/person
        [HttpGet]
        public async Task<ActionResult<PersonDisplayListResponse>> GetListAsync()
        {
            try
            {
                var result = await _personService.DisplayListPageAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
