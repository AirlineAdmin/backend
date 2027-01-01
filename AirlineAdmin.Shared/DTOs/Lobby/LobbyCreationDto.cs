namespace AirlineAdmin.Shared.DTOs.Lobby;

public record LobbyCreationDto(string name,string? description,int size,DateOnly startDate,DateOnly endDate,bool isPublic);