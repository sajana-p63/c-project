using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sajanaproject.models
{
    [Table("tblstudent")] // Overrides the C# class name so the database table is explicitly named "tblstudent"
    public class Studenttbl
    {
        [Key] // Sets this as the Primary Key
        public int Id { get; set; }

        [Column(TypeName = "nvarchar(200)")] // Limits the text field length to 200
        public string Name { get; set; }

        [Column(TypeName = "nvarchar(200)")]
        public string Address { get; set; }

        // Foreign Key Setup: Matches the ClassId from your Class model
        [ForeignKey("Class")]
        public int ClassId { get; set; }

        // Navigation Property: Tells EF Core how these two tables relate to each other
        public Class Class { get; set; }
    }
}