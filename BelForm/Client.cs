namespace BeltelecomApp
{
    public class Client
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public decimal Balance { get; set; }
        public byte[] Photo { get; set; }
    }
}
