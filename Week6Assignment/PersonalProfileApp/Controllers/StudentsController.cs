using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalProfileApp.Data;
using PersonalProfileApp.Models;
using PersonalProfileApp.Services;
using PersonalProfileApp.ViewModels;

namespace PersonalProfileApp.Controllers;

public sealed class StudentsController(
    ApplicationDbContext context,
    IImageUploadService imageUploadService,
    ILogger<StudentsController> logger) : Controller
{
    private const int PageSize = 5;

    [HttpGet]
    public async Task<IActionResult> Index(string? searchString, int pageNumber = 1)
    {
        searchString = searchString?.Trim();

        var query = context.Students.AsQueryable();
        if (!string.IsNullOrWhiteSpace(searchString))
        {
            query = query.Where(student =>
                student.FirstName.Contains(searchString)
                || student.LastName.Contains(searchString)
                || student.Specialty.Contains(searchString));
        }

        query = query.AsNoTracking();
        var totalCount = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)PageSize);
        if (totalPages == 0)
        {
            totalPages = 1;
        }

        pageNumber = Math.Max(pageNumber, 1);
        if (pageNumber > totalPages)
        {
            pageNumber = totalPages;
        }

        var students = await query
            .OrderBy(student => student.Id)
            .Skip((pageNumber - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        return View(new StudentListViewModel
        {
            Students = students,
            SearchString = searchString,
            PageNumber = pageNumber,
            TotalPages = totalPages
        });
    }

    [HttpGet]
    public IActionResult Create() => View(new Student());

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(3 * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = 3 * 1024 * 1024)]
    public async Task<IActionResult> Create(
        [Bind("FirstName,LastName,Specialty")] Student student,
        IFormFile? profileImage,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(student);
        }

        string? savedImagePath = null;
        if (profileImage is not null)
        {
            var validation = await imageUploadService.ValidateAsync(profileImage, cancellationToken);
            if (!validation.IsValid)
            {
                ModelState.AddModelError("ProfileImage", validation.Error ?? "Сурет файлы жарамсыз.");
                return View(student);
            }

            savedImagePath = await imageUploadService.SaveAsync(profileImage, cancellationToken);
            student.ProfileImagePath = savedImagePath;
        }

        context.Students.Add(student);
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
        {
            CleanupSavedImage(savedImagePath);
            logger.LogError(exception, "Could not save a new student.");
            ModelState.AddModelError(string.Empty, "Студентті сақтау кезінде дерекқор қатесі орын алды.");
            return View(student);
        }

        return RedirectToAction(nameof(Details), new { id = student.Id });
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var student = await context.Students.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        return student is null ? NotFound() : View(student);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var student = await context.Students.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        return student is null ? NotFound() : View(student);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(3 * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = 3 * 1024 * 1024)]
    public async Task<IActionResult> Edit(
        int id,
        [Bind("Id,FirstName,LastName,Specialty")] Student student,
        IFormFile? profileImage,
        CancellationToken cancellationToken)
    {
        if (id != student.Id)
        {
            return NotFound();
        }

        var existingStudent = await context.Students.FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (existingStudent is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            student.ProfileImagePath = existingStudent.ProfileImagePath;
            return View(student);
        }

        string? newImagePath = null;
        if (profileImage is not null)
        {
            var validation = await imageUploadService.ValidateAsync(profileImage, cancellationToken);
            if (!validation.IsValid)
            {
                student.ProfileImagePath = existingStudent.ProfileImagePath;
                ModelState.AddModelError("ProfileImage", validation.Error ?? "Сурет файлы жарамсыз.");
                return View(student);
            }

            newImagePath = await imageUploadService.SaveAsync(profileImage, cancellationToken);
        }

        var oldImagePath = existingStudent.ProfileImagePath;
        existingStudent.FirstName = student.FirstName;
        existingStudent.LastName = student.LastName;
        existingStudent.Specialty = student.Specialty;
        if (newImagePath is not null)
        {
            existingStudent.ProfileImagePath = newImagePath;
        }

        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
        {
            CleanupSavedImage(newImagePath);
            student.ProfileImagePath = oldImagePath;
            logger.LogError(exception, "Could not update student {StudentId}.", id);
            ModelState.AddModelError(string.Empty, "Студентті сақтау кезінде дерекқор қатесі орын алды.");
            return View(student);
        }

        if (newImagePath is not null && oldImagePath is not null)
        {
            imageUploadService.Delete(oldImagePath);
        }

        return RedirectToAction(nameof(Details), new { id });
    }

    private void CleanupSavedImage(string? imagePath)
    {
        if (imagePath is null)
        {
            return;
        }

        try
        {
            imageUploadService.Delete(imagePath);
        }
        catch (IOException exception)
        {
            logger.LogError(exception, "Could not remove uploaded image {ImagePath}.", imagePath);
        }
        catch (UnauthorizedAccessException exception)
        {
            logger.LogError(exception, "Could not remove uploaded image {ImagePath}.", imagePath);
        }
    }
}
