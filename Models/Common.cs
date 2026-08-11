namespace G_NET_56_EFCore_02
{
    public enum BadgeTier
    {
        Standard = 1,
        VIP = 2
    }

    // Owned Entity Type / Value Object for Attendee Address
    public class Address
    {
        public string Street { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string PostalCode { get; set; }
    }
}