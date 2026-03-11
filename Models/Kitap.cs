using System.ComponentModel.DataAnnotations;

namespace kutuphane.Models;

public class Kitap
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Kitap adı zorunludur.")]
    [StringLength(300, MinimumLength = 1, ErrorMessage = "Kitap adı en fazla 300 karakter olabilir.")]
    [Display(Name = "Kitap Adı")]
    public string Ad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yazar adı zorunludur.")]
    [StringLength(200, ErrorMessage = "Yazar adı en fazla 200 karakter olabilir.")]
    [Display(Name = "Yazar")]
    public string Yazar { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yayınevi zorunludur.")]
    [StringLength(200, ErrorMessage = "Yayınevi adı en fazla 200 karakter olabilir.")]
    [Display(Name = "Yayınevi")]
    public string Yayinevi { get; set; } = string.Empty;

    [Required(ErrorMessage = "ISBN zorunludur.")]
    [StringLength(13, MinimumLength = 10, ErrorMessage = "ISBN 10 veya 13 karakter olmalıdır.")]
    [RegularExpression(@"^\d{10}(\d{3})?$", ErrorMessage = "Geçerli bir ISBN giriniz (10 veya 13 rakam).")]
    [Display(Name = "ISBN")]
    public string ISBN { get; set; } = string.Empty;

    [Required(ErrorMessage = "Sayfa sayısı zorunludur.")]
    [Range(1, 10000, ErrorMessage = "Sayfa sayısı 1-10000 arasında olmalıdır.")]
    [Display(Name = "Sayfa Sayısı")]
    public int SayfaSayisi { get; set; }

    [Required(ErrorMessage = "Yayın yılı zorunludur.")]
    [Range(1000, 2100, ErrorMessage = "Geçerli bir yayın yılı giriniz.")]
    [Display(Name = "Yayın Yılı")]
    public int YayinYili { get; set; }

    [StringLength(1000, ErrorMessage = "Açıklama en fazla 1000 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }

    [Required(ErrorMessage = "Kategori zorunludur.")]
    [Display(Name = "Kategori")]
    public int KategoriId { get; set; }

    public Kategori? Kategori { get; set; }
}
