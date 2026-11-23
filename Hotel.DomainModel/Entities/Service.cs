using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Runtime.CompilerServices;

namespace Hotel.DomainModel.Entities;

[Table("services")]
public class Service : INotifyPropertyChanged
{
    [Key]
    [Column("service_id")]
    public int ServiceId { get; set; }

    [Required]
    [StringLength(50)]
    [Column("name")]
    public string Name { get; set; } = "";

    [Column("price", TypeName = "numeric(10,2)")]
    public decimal Price { get; set; }

    [Column("description")]
    public string? Description { get; set; }

    private bool _isSelected;
    [NotMapped]
    public bool IsSelected
    {
        get => _isSelected;
        set { _isSelected = value; OnPropertyChanged(); }
    }

    private bool _isPerDay;
    [NotMapped]
    public bool IsPerDay
    {
        get => _isPerDay;
        set { _isPerDay = value; OnPropertyChanged(); }
    }

    private string _displayPrice = "";
    [NotMapped]
    public string DisplayPrice
    {
        get => _displayPrice;
        set { _displayPrice = value; OnPropertyChanged(); }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}