namespace ClassLibrary1
{
    public interface IDomainObject
    {
        int Id { get; set; }
    }
    public class Spacecraft:IDomainObject
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateOnly Startyear { get; set; }
        public string Type { get; set; }
        public string Country { get; set; }

    }
}
