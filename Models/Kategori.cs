using System.ComponentModel.DataAnnotations;

namespace kutuphane.Models;

public class Kategori
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Kategori adı zorunludur.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Kategori adı 2-100 karakter arasında olmalıdır.")]
    [Display(Name = "Kategori Adı")]
    public string Ad { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }

    public ICollection<Kitap>? Kitaplar { get; set; }
}
