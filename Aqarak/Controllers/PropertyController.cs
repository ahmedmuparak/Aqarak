using Aqarak.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Aqarak.Controllers
{
    public class PropertyController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly UserManager<ApplicationUser> _userManager;

        public PropertyController
            (ApplicationDbContext context , IWebHostEnvironment webHostEnvironment, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
            _userManager = userManager;
        }
        [Authorize]
        public async Task<IActionResult> MyProperty()
        {
            var userId = _userManager.GetUserId(User);

            var properties = await _context.Properties
                .Include(p => p.Category)
                .Include(p => p.Governorate)
                .Include(p => p.Images) 
                .Where(p => p.UserId == userId)
                .ToListAsync();

            return View(properties);
        }


        public IActionResult Details(int id)
        {
            var PropertyDetails = _context.Properties
                .Include(p => p.Category)
                .Include(p => p.Governorate)
                .Include(p => p.Images)
                .FirstOrDefault(predicate => predicate.Id == id);

            return View("Details", PropertyDetails);
        }
        [HttpGet]
        [Authorize]
        public IActionResult Create()
        {
            var model = new PropertyViewModel
            {
                categorieList = _context.Categories.ToList(),
                governorateList = _context.Governorates.ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveCreate(PropertyViewModel model)
        {
            model.categorieList = _context.Categories.ToList();
            model.governorateList = _context.Governorates.ToList();

            if (!ModelState.IsValid)
            {
                return View("Create", model);
            }

            try
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Id == userId);

                var property = new Property
                {
                    Name = model.Name,
                    Description = model.Description,
                    Price = model.Price,
                    Insurance = model.Insurance,
                    CategoryId = model.CategoryId,
                    GovernorateId = model.GovernorateId,
                    CreatedAt = DateTime.Now,
                    OwnerName = user.FullName,
                    OwnerPhone = model.OwnerPhone,
                    UserId = userId
                };

                _context.Properties.Add(property);
                await _context.SaveChangesAsync();

                if (model.Images != null && model.Images.Count > 0)
                {
                    var imagesFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images");

                    if (!Directory.Exists(imagesFolder))
                    {
                        Directory.CreateDirectory(imagesFolder);
                    }

                    foreach (var image in model.Images)
                    {
                        if (image.Length > 0)
                        {
                            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(image.FileName);
                            var filePath = Path.Combine(imagesFolder, fileName);

                            using (var stream = new FileStream(filePath, FileMode.Create))
                            {
                                await image.CopyToAsync(stream);
                            }

                            var propertyImage = new PropertyImage
                            {
                                PropertyId = property.Id,
                                ImageUrl = "/images/" + fileName
                            };

                            _context.PropertyImages.Add(propertyImage);
                        }
                    }

                    await _context.SaveChangesAsync();
                }

                return RedirectToAction("MyProperty");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "حدث خطأ أثناء حفظ البيانات");
                return View("Create", model);
            }
        }

        [HttpGet]
        [Authorize]
        public IActionResult Update(int id)
        {
            var property = _context.Properties
                .Include(p => p.Images)
                .FirstOrDefault(p => p.Id == id);

            if (property == null)
                return NotFound();

            var model = new PropertyUpdateViewModel
            {
                Id = property.Id,
                Name = property.Name,
                Description = property.Description,
                Price = property.Price,
                Insurance = property.Insurance,
                CategoryId = property.CategoryId,
                GovernorateId = property.GovernorateId,
                OwnerPhone = property.OwnerPhone,
                Categories = _context.Categories.ToList(),
                Governorates = _context.Governorates.ToList(),
                ExistingImages = property.Images.ToList()
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> SaveUpdate(PropertyUpdateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Categories = _context.Categories.ToList();
                model.Governorates = _context.Governorates.ToList();
                model.ExistingImages = _context.PropertyImages
                    .Where(x => x.PropertyId == model.Id).ToList();
                return View("Update", model);
            }

            var property = await _context.Properties
                .Include(p => p.Images)
                .FirstOrDefaultAsync(p => p.Id == model.Id);

            if (property == null)
                return NotFound();

            property.Name = model.Name;
            property.Description = model.Description;
            property.Price = model.Price;
            property.Insurance = model.Insurance;
            property.CategoryId = model.CategoryId;
            property.GovernorateId = model.GovernorateId;
            property.OwnerPhone = model.OwnerPhone;

            string folderPath = Path.Combine(_webHostEnvironment.WebRootPath, "images");
            Directory.CreateDirectory(folderPath);

            if (model.ImagesToDelete != null && model.ImagesToDelete.Any())
            {
                foreach (var imgId in model.ImagesToDelete)
                {
                    var img = property.Images.FirstOrDefault(x => x.Id == imgId);
                    if (img != null)
                    {
                        var fullPath = Path.Combine(folderPath, Path.GetFileName(img.ImageUrl));
                        if (System.IO.File.Exists(fullPath))
                            System.IO.File.Delete(fullPath);

                        property.Images.Remove(img);
                    }
                }
            }

            if (model.Images != null && model.Images.Any())
            {
                foreach (var file in model.Images)
                {
                    if (file.Length > 0)
                    {
                        var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                        var filePath = Path.Combine(folderPath, fileName);

                        using var stream = new FileStream(filePath, FileMode.Create);
                        await file.CopyToAsync(stream);

                        property.Images.Add(new PropertyImage
                        {
                            PropertyId = property.Id,
                            ImageUrl = "/images/" + fileName
                        });
                    }
                }
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("MyProperty");
        }


        [HttpPost]
        [Authorize]
        public IActionResult Delete(int id)
        {
            var property = _context.Properties
                .Include(p => p.Images)
                .FirstOrDefault(p => p.Id == id);

            if (property == null)
                return NotFound();

            foreach (var img in property.Images)
            {
                var filePath = Path.Combine(_webHostEnvironment.WebRootPath, "images", Path.GetFileName(img.ImageUrl));
                if (System.IO.File.Exists(filePath))
                    System.IO.File.Delete(filePath);
            }

            _context.PropertyImages.RemoveRange(property.Images);
            _context.Properties.Remove(property);
            _context.SaveChanges();

            return RedirectToAction("MyProperty");
        }


    }
}
