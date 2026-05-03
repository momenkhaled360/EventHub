using Microsoft.EntityFrameworkCore;

namespace EventHub.Models
{
    [Owned]
    public class Address
    {

        public string Street { get; set; } = default!;
        public string City { get; set; } = default!;
        public string Country { get; set; } = default!;
        public string PostalCode { get; set; } = default!;
    }
}