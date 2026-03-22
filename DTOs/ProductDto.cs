namespace RestApiBoilerplate.DTOs;

public record ProductDto(string Name, string Description, decimal Price, int Stock);
public record ProductResponseDto(int Id, string Name, string Description, decimal Price, int Stock);