using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/characters")]
public class CharacterController : ControllerBase
{
    private readonly CharacterRepository _repo;

    public CharacterController(CharacterRepository repo)
    {
        _repo = repo;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_repo.GetAll());
    }

    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        var character = _repo.GetById(id);

        if (character == null)
            return NotFound();

        return Ok(character);
    }
}