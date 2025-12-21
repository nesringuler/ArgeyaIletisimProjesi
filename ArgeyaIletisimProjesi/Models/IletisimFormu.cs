using System.ComponentModel.DataAnnotations;

namespace ArgeyaletisimProjesi.Models;

public class IletisimFormu
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Ad Soyad zorunludur.")]
    [StringLength(100, ErrorMessage = "Ad Soyad en fazla 100 karakter olabilir.")]
    public string AdSoyad { get; set; } = string.Empty;

    [Required(ErrorMessage = "Telefon zorunludur.")]
    // 10-11 hane sadece rakam (örn: 05xx... için 11 hane)
    [RegularExpression(@"^\d{10,11}$", ErrorMessage = "Telefon sadece rakam olmalı (10-11 hane).")]
    public string Telefon { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-posta zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta giriniz.")]
    [StringLength(200, ErrorMessage = "E-posta en fazla 200 karakter olabilir.")]
    public string Eposta { get; set; } = string.Empty;

    [Required(ErrorMessage = "Departman seçimi zorunludur.")]
    public Department Departman { get; set; }

    [Required(ErrorMessage = "Mesaj zorunludur.")]
    [StringLength(2000, ErrorMessage = "Mesaj en fazla 2000 karakter olabilir.")]
    public string Mesaj { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}
