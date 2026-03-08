namespace Domain.Aggregates.Customers
{
    public class Customer
    {
        public Guid CustomerId { get; private set; }
        public string Email { get; private set; }
        public string PasswordHash { get; private set; }
        public bool IsVerified { get; private set; }
        public Customer(string email, string passwordHash)
        {
            CustomerId = Guid.NewGuid();
            Email = email;
            PasswordHash = passwordHash;
            IsVerified = false;
        }

        public void VerifyEmail()
        {
            IsVerified = true;
        }
    }
}
