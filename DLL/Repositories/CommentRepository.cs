using DLL.Context;
using DLL.Repositories.Interfaces;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DLL.Repositories;

public class CommentRepository(AppDbContext appContext) : IRepository<Comment>
{
    public async Task<bool> AddAsync(Comment comment)
    {
        var existingComment = await appContext.Comments.FirstOrDefaultAsync(c => c.Id == comment.Id);
        if (existingComment != null)
        {
            return false;
        }
        await appContext.Comments.AddAsync(comment);
        await SaveChangesAsync();
        return true;
    }

    public async Task<bool> EditAsync(int id, Comment comment)
    {
        var commentToEdit = await GetByIdAsync(id);

        if (commentToEdit != null)
        {
            commentToEdit.Text = comment.Text;
            commentToEdit.Edited = true;
            await SaveChangesAsync();
            return true;
        }

        return false;
    }

    public async Task<bool> RemoveAsync(int id)
    {
        var commentToDelete = await GetByIdAsync(id);

        if (commentToDelete != null)
        {
            appContext.Comments.Remove(commentToDelete);
            await SaveChangesAsync();
            return true;
        }

        return false;
    }
    public async Task<IEnumerable<Comment>?> GetAllAsync()
    {
        return await appContext.Comments.Include(c => c.Film).ToListAsync();
    }

    public async Task<Comment?> GetByIdAsync(int id)
    {
        return await appContext.Comments.FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task SaveChangesAsync()
    {
        await appContext.SaveChangesAsync();
    }
}
