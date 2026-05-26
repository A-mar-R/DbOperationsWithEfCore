namespace DbOperationsWithEfCore.Data
{
    public class BookPrice
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public int Amout { get; set; }
        public int Currency { get; set; }
    }
}
