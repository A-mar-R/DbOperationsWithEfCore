namespace DbOperationsWithEfCore.Data
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int NoOfPages { get; set; }
        public bool IsActive { get; set; }
        public string Author { get; set; }
        public DateOnly CreatedOn { get; set; }

        public int LanguageID { get; set; }

        public language Language { get; set; }
    }
}
