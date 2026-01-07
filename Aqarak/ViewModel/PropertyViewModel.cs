public class PropertyViewModel
{
    [Required(ErrorMessage = "اسم العقار مطلوب")]
    public string Name { get; set; }

    [Required(ErrorMessage = "الوصف مطلوب")]
    public string Description { get; set; }

    [Required(ErrorMessage = "السعر مطلوب")]
    [Range(1, double.MaxValue, ErrorMessage = "السعر يجب أن يكون أكبر من صفر")]
    public decimal Price { get; set; }

    public decimal Insurance { get; set; }
    [Required(ErrorMessage = "اختر الفئة")]

    public int CategoryId { get; set; }
    [Required(ErrorMessage = "اختر المحافظة")]
    public int GovernorateId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;


    [DataType(DataType.Upload)]
    [Required(ErrorMessage = "يجب رفع صورة واحدة على الأقل")]
    public List<IFormFile> Images { get; set; }

    public List<Category> categorieList { get; set; } = new List<Category>();
    public List<Governorate> governorateList { get; set; } = new List<Governorate>();

    [Required(ErrorMessage = "رقم الهاتف مطلوب")]
    [RegularExpression(@"^01[0-2,5]{1}[0-9]{8}$",
    ErrorMessage = "رقم الهاتف يجب أن يكون رقم موبايل صحيح مكون من 11 رقم")]
    [StringLength(11, MinimumLength = 11,
    ErrorMessage = "رقم الهاتف يجب أن يكون 11 رقم")]
    public string OwnerPhone { get; set; }

}