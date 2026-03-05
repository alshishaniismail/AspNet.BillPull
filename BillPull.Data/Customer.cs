using System.ComponentModel.DataAnnotations.Schema;

namespace BillPull.Data
{
    public class Customer
    {
        public Guid Id { get; set; }
        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        public string? FreeText { get; set; }



        [NotMapped]
        public string CustName
        {
            get
            {
                return $"{FirstName} {LastName}";
            }
        }

        public ICollection<AdditionalInfo> AdditionalInfos { get; set; }

        public List<Payment> Payments { get; set; } = new();
    }
}