namespace ServerApp.Models;

public sealed record ProductDto(int Id, string Name, double Price, int Stock, CategoryDto Category);
