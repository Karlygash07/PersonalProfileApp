using PersonalProfileApp.Models;

namespace PersonalProfileApp.ViewModels;

public sealed class StudentListViewModel
{
    public IReadOnlyList<Student> Students { get; init; } = Array.Empty<Student>();
    public string? SearchString { get; init; }
    public int PageNumber { get; init; }
    public int TotalPages { get; init; }
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;
}
