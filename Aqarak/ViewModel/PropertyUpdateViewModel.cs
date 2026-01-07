public class PropertyUpdateViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "اسم العقار مطلوب")]
    public string Name { get; set; }

    [Required(ErrorMessage = "الوصف مطلوب")]
    public string Description { get; set; }

    [Required(ErrorMessage = "السعر مطلوب")]
    [Range(1, double.MaxValue, ErrorMessage = "السعر يجب أن يكون أكبر من صفر")]
    public decimal Price { get; set; }

    public decimal Insurance { get; set; }

    [Required(ErrorMessage = "الفئة مطلوبة")]
    public int CategoryId { get; set; }

    [Required(ErrorMessage = "المحافظة مطلوبة")]
    public int GovernorateId { get; set; }

    public string OwnerPhone { get; set; }

    // القوائم للاختيار في الفورم
    public List<Category> Categories { get; set; } = new();
    public List<Governorate> Governorates { get; set; } = new();

    // للصور الجديدة
    [DataType(DataType.Upload)]
    public List<IFormFile>? Images { get; set; }

    public List<int>? ImagesToDelete { get; set; }

    // الصور القديمة للعرض والحذف
    public List<PropertyImage> ExistingImages { get; set; } = new();
}
