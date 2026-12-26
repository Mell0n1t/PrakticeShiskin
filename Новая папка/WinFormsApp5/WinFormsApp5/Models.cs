namespace WinFormsApp5
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Role { get; set; }
    }

    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string Supplier { get; set; }
        public string Contacts { get; set; }
    }

    public class LogEntry
    {
        public string Time { get; set; }
        public string Username { get; set; }
        public string Level { get; set; }
        public string Action { get; set; }
        public string Details { get; set; }
    }
}