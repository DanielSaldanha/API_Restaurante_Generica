using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]")]
public class GenericController<T> : ControllerBase where T : class
{
    private readonly IRepository<T> _repository;

    public GenericController(IRepository<T> repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _repository.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null) return NotFound();
        return Ok(entity);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] T entity)
    {
        await _repository.AddAsync(entity);
        // return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity);
        return Ok("Usuario cadastrado com sucesso");
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] T entity)
    {
        if (id != (entity as dynamic).Id) return BadRequest();
        await _repository.UpdateAsync(entity);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _repository.DeleteAsync(id);
        return NoContent();
    }
}