using Authentication.Entity.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Authentication.Entity
{
    [Table("Drivers")]
    public class Driver
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }

        public long UserId { get; set; }

        public User User { get; set; } = null!;

        public string LicenseNumber { get; set; } = string.Empty;

        public string VehicleNumber { get; set; } = string.Empty;

        public DriverStatus Status { get; set; }

    }
}
