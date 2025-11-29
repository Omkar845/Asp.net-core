using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryDAL.Entities
{
    public class Member
    {
        public string Id { get; set; } = null!;
        public required string DisplayName { get; set; }
        public DateTime Created { get; set; } = DateTime.UtcNow;
        public DateTime LastActive { get; set; } = DateTime.UtcNow;
        public required string Gender { get; set; }
        public required string City { get; set; }
        public required string Country { get; set; }

        [ForeignKey(nameof(Id))]
        public AppUser User { get; set; } = null!;

    }
}
