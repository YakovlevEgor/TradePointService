using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    /// <summary>
    /// Базовая сущность
    /// </summary>
    public class AEntity
    {
        private DateTime createdAt;
        private DateTime editAt;
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Required(ErrorMessage = "Поле 'ИД' обязательно для заполнения")]
        public virtual Guid Id { get; set; }
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public DateTime CreatedAt { get => createdAt; set => createdAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc); }
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime EditAt { get => editAt; set => editAt = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc); }
        public string? InternalId { get; set; }

    }
}
