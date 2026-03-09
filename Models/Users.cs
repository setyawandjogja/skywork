using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace web_api.Models
{
    [Table("users")]
    public class Users
    {
        [Key]
        [Column("user_id")]
        public string UserId { get; set; }

        [Column("name")]
        public string Name { get; set; }

        [Column("nip")]
        public string Nip { get; set; }

        [Column("branch")]
        public string Branch { get; set; }

        [Column("no_hp")]
        public string NoHp { get; set; }

        [Column("role")]
        public string Role { get; set; }
    }
}