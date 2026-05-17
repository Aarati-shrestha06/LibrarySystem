using LibrarySystem.Repository.Data;
using LibrarySystem.Repository.Models;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Repository.PublicationRepository
{
    public class PublicationRepository : IPublicationRepository
    {
        private readonly ApplicationDbContext _context;

        // Inject your database context
        public PublicationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Publication>> ListPublications()
        {
            return await _context.Publications.ToListAsync();
        }

        public async Task<Publication?> PublicationDetails(int publicationId)
        {
            return await _context.Publications.FindAsync(publicationId);
        }

        public async Task<bool> AddPublication(Publication publication)
        {
            await _context.Publications.AddAsync(publication);
            int rowsAffected = await _context.SaveChangesAsync();
            return rowsAffected > 0; // Returns true if saved successfully
        }

        public async Task<bool> EditPublication(Publication publication)
        {
            _context.Publications.Update(publication);
            int rowsAffected = await _context.SaveChangesAsync();
            return rowsAffected > 0; // Returns true if updated successfully
        }

        public async Task<bool> DeletePublication(int publicationId)
        {
            var publication = await _context.Publications.FindAsync(publicationId);
            if (publication == null) return false;

            _context.Publications.Remove(publication);
            int rowsAffected = await _context.SaveChangesAsync();
            return rowsAffected > 0; // Returns true if deleted successfully
        }
    }
}
