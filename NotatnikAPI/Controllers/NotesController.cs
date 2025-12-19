using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NotatnikAPI.DTOs;
using NotatnikAPI.Services;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Security.Claims; 
using System; 

namespace NotatnikAPI.Controllers
{
    [Authorize]
    [Route("notes")]
    [ApiController]
    public class NotesController : ControllerBase
    {
        private readonly INoteService _noteService;

        public NotesController(INoteService noteService)
        {
            _noteService = noteService;
        }

        
        private int GetUserIdSafe()
        {
            
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (int.TryParse(userIdString, out int userId))
            {
                return userId;
            }
            
            return 0;
        }

        
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<NoteDto>), 200)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> GetAll()
        {
            var userId = GetUserIdSafe();

            
            if (userId == 0)
            {
                return Unauthorized("Token nie zawiera poprawnego ID użytkownika.");
            }

            var notes = await _noteService.GetAll(userId);
            return Ok(notes);
        }

        
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(NoteDto), 200)]
        [ProducesResponseType(404)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> GetById(int id)
        {
            var userId = GetUserIdSafe();
            if (userId == 0) return Unauthorized();

            var note = await _noteService.GetById(id, userId);

            if (note == null)
            {
                return NotFound();
            }

            return Ok(note);
        }

        
        [HttpPost]
        [ProducesResponseType(typeof(NoteDto), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> Create([FromBody] CreateUpdateNoteDto dto)
        {
            var userId = GetUserIdSafe();
            if (userId == 0) return Unauthorized();

            var newNote = await _noteService.Create(dto, userId);

            return CreatedAtAction(nameof(GetById), new { id = newNote.Id }, newNote);
        }

        
        [HttpPut("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> Update(int id, [FromBody] CreateUpdateNoteDto dto)
        {
            var userId = GetUserIdSafe();
            if (userId == 0) return Unauthorized();

            if (!await _noteService.Update(id, dto, userId))
            {
                return NotFound();
            }

            return NoContent();
        }

        
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = GetUserIdSafe();
            if (userId == 0) return Unauthorized();

            if (!await _noteService.Delete(id, userId))
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}