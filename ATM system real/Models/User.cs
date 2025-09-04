namespace ATM_system_real.Models
{
  
    public class User
    {
        public int Id { get; set; }
        public string ?Username { get; set; }
        public string ?Pin { get; set; }
        public Account ?Account { get; set; }
    }
    public class Account
    {
        public int Id { get; set; }
        public decimal Balance { get; set; }
    }
    public class Transaction
    {
        public int Id { get; set; }
        public int AccountId { get; set; }
        public string? Type { get; set; } // Deposit or Withdraw
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
    }
}

  
  


