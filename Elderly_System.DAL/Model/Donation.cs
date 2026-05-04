using Elderly_System.DAL.Enums;
using System.ComponentModel.DataAnnotations;

namespace ElderlySystem.DAL.Model
{
    public class Donation
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم المتبرع مطلوب.")]
        [StringLength(100, ErrorMessage = "اسم المتبرع يجب ألا يتجاوز 100 حرف.")]
        public string DonorName { get; set; } = null!;

        [Required(ErrorMessage = "تاريخ التبرع مطلوب.")]
        public DateTime DonationDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "نوع التبرع مطلوب.")]
        public DonationType DonationType { get; set; }
        public decimal? MonetaryAmount { get; set; }
        public string? Currency { get; set; }

        [Required(ErrorMessage = "الموظف المسؤول مطلوب.")]
        public string AdminId { get; set; } = null!;
        public ApplicationUser Admin { get; set; } = null!;
        public ICollection<Good> Goods { get; set; } = new List<Good>();
    }
}

