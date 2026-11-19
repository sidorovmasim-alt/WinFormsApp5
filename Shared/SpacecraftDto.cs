namespace Shared
{
    
    /// <summary>
    /// Объект для передачи данных (DTO) о космическом аппарате.
    /// Используется для связи Presenter и View без прямого доступа к доменной модели.
    /// </summary>
    public class SpacecraftDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public DateOnly Startyear { get; set; }
        public string Type { get; set; } = null!;
        public string Country { get; set; } = null!;
    }
    
    
}
