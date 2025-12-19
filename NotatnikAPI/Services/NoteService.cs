using Microsoft.EntityFrameworkCore;
using NotatnikAPI.DTOs;
using NotatnikAPI.Data;
using NotatnikAPI.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NotatnikAPI.Services
{
    public interface INoteService
    {
        Task<IEnumerable<NoteDto>> GetAll(int userId);
        Task<NoteDto?> GetById(int noteId, int userId);
        Task<NoteDto> Create(CreateUpdateNoteDto dto, int userId);
        Task<bool> Update(int noteId, CreateUpdateNoteDto dto, int userId);
        Task<bool> Delete(int noteId, int userId);
    }

    public class NoteService : INoteService
    {
        private readonly NoteDbContext _context;

        public NoteService(NoteDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<NoteDto>> GetAll(int userId)
        {
            
            return await _context.Notes
                .Where(n => n.UserId == userId)
                .Select(n => new NoteDto { Id = n.Id, Content = n.Content })
                .ToListAsync();
        }

        public async Task<NoteDto?> GetById(int noteId, int userId)
        {
            
            return await _context.Notes
                .Where(n => n.Id == noteId && n.UserId == userId)
                .Select(n => new NoteDto { Id = n.Id, Content = n.Content })
                .SingleOrDefaultAsync();
        }

        public async Task<NoteDto> Create(CreateUpdateNoteDto dto, int userId)
        {
            var note = new Note
            {
                Content = dto.Content,
                UserId = userId 
            };

            _context.Notes.Add(note);
            await _context.SaveChangesAsync();

            return new NoteDto { Id = note.Id, Content = note.Content };
        }

        public async Task<bool> Update(int noteId, CreateUpdateNoteDto dto, int userId)
        {
            
            var note = await _context.Notes
                .SingleOrDefaultAsync(n => n.Id == noteId && n.UserId == userId);

            if (note == null)
            {
                return false;
            }

            note.Content = dto.Content;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> Delete(int noteId, int userId)
        {
            
            var note = await _context.Notes
                .SingleOrDefaultAsync(n => n.Id == noteId && n.UserId == userId);

            if (note == null)
            {
                return false;
            }

            _context.Notes.Remove(note);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}