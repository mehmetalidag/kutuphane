using System.ComponentModel.DataAnnotations;

namespace kutuphane.Dtos;

public record KategoriDto(int Id, string Ad, string? Aciklama);

public record KategoriIstek(
    [Required(ErrorMessage = "Ad zorunludur.")]
    [StringLength(100, MinimumLength = 2)]
    string Ad,
    string? Aciklama
);
