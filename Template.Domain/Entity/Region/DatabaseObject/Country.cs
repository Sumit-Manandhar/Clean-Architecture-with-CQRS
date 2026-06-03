using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Template.Domain.Entity.Region.DatabaseObject
{
    [Table("Country", Schema = "Region")]
    public class Country
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; protected set; }
        public string CountryName { get; set; } = null!;
        public string? Alpha2Code { get; set; }
        public string? Alpha3Code { get; set; }
        public string? CurrencyCode { get; set; }
        public string? FlagURL { get; set; }
        public bool IsActive { get; set; } = true;

    }
}
