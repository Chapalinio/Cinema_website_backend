using AutoMapper;
using BLL.DTOs;
using BLL.Models;
using DLL.Repositories.Interfaces;
using Domain.Entities;
namespace BLL.Services;

public class CommentService
{
    private readonly IRepository<Comment> _commentRepository;
    private readonly IMapper _mapper;
    public CommentService(IRepository<Comment> repository, IMapper mapper)
    {
        _commentRepository = repository;
        _mapper = mapper;
    }

    public async Task<Result> CreateAsync(CommentDTO comment)
    {
        var responce = new Result();

        Comment newComment = _mapper.Map<Comment>(comment);
        newComment.CreatedAt = DateTime.UtcNow;

        var adingResult = await _commentRepository.AddAsync(newComment);

        if (adingResult)
        {
            responce.Succeed = true;
        }
        else
        {
            responce.Succeed = false;
            responce.Errors.Add("Comment with the same ID already exists.");
        }

        return responce;
    }

    public async Task<Result> EditAsync(int id, CommentDTO comment)
    {
        var responce = new Result();
        var editingResult = await _commentRepository.EditAsync(id, _mapper.Map<Comment>(comment));

        if (editingResult)
        {
            responce.Succeed = true;
        }
        else
        {
            responce.Succeed = false;
            responce.Errors.Add("Failed to edit comment.");
        }

        return responce;
    }

    public async Task<Result> RemoveAsync(int id)
    {
        var responce = new Result();
        var removingResult = await _commentRepository.RemoveAsync(id);

        if (removingResult)
        {
            responce.Succeed = true;
        }
        else
        {
            responce.Succeed = false;
            responce.Errors.Add("Failed to remove comment.");
        }

        return responce;
    }

    public async Task<Result<List<CommentDTO>>> GetAllByFilmTitleAsync(string title)
    {
        var responce = new Result<List<CommentDTO>>();
        var comments = await _commentRepository.GetAllAsync();

        if (comments == null)
        {
            responce.Succeed = false;
            responce.Data = [];
        }
        else
        {
            responce.Succeed = true;
            responce.Data = _mapper.Map<List<CommentDTO>>(comments.Where(c => c.Film != null && c.Film.Title == title));
        }

        return responce;
    }
}
