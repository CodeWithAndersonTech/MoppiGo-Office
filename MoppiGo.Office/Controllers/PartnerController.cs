using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Mvc;
using MoppiGo.Office.Models;
using MoppiGo.Office.Models.ViewModels;

namespace MoppiGo.Office.Controllers;

[Route("partner")]
public class PartnerController : Controller
{

    [HttpGet("register")]
    public IActionResult Register()
    {
        var partnerId = HttpContext.Session.GetInt32("PartnerId");
        if (partnerId.HasValue)
        {
            return RedirectToAction("Dashboard");
        }
        return View();
    }

    [HttpPost("register")]
    public IActionResult Register(string fullName, string email, string phoneNumber, string companyName, string password, string confirmPassword)
    {
        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) || 
            string.IsNullOrWhiteSpace(phoneNumber) || string.IsNullOrWhiteSpace(companyName) || 
            string.IsNullOrWhiteSpace(password))
        {
            ViewBag.Error = "Tüm alanlar zorunludur!";
            return View();
        }

        if (password != confirmPassword)
        {
            ViewBag.Error = "Şifreler eşleşmiyor!";
            return View();
        }

        if (password.Length < 6)
        {
            ViewBag.Error = "Şifre en az 6 karakter olmalıdır!";
            return View();
        }

        var existingPartner = DummyDataService.GetPartnerByEmail(email);
        if (existingPartner != null)
        {
            ViewBag.Error = "Bu e-posta adresi zaten kullanılıyor!";
            return View();
        }

        var partner = new Partner
        {
            FullName = fullName.Trim(),
            Email = email.Trim().ToLower(),
            PhoneNumber = phoneNumber.Trim(),
            CompanyName = companyName.Trim(),
            Password = password,
            OAuthProvider = null,
            OAuthProviderId = null
        };

        DummyDataService.AddPartner(partner);
        
        ViewBag.Success = "Kayıt başarılı! Giriş yapabilirsiniz.";
        return View();
    }
    
    [HttpGet("login")]
    public IActionResult Login()
    {
        var partnerId = HttpContext.Session.GetInt32("PartnerId");
        if (partnerId.HasValue)
        {
            return RedirectToAction("Dashboard");
        }
        return View();
    }

    [HttpPost("login")]
    public IActionResult Login(string email, string password)
    {
        var partner = DummyDataService.GetPartnerByEmail(email);
        
        if (partner != null && partner.Password == password)
        {
            HttpContext.Session.SetInt32("PartnerId", partner.Id);
            HttpContext.Session.SetString("PartnerName", partner.FullName);
            return RedirectToAction("Dashboard");
        }

        ViewBag.Error = "E-posta veya şifre hatalı!";
        return View();
    }

    [HttpGet("logout")]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }

    [HttpGet("dashboard")]
    public IActionResult Dashboard()
    {
        var partnerId = HttpContext.Session.GetInt32("PartnerId");
        if (!partnerId.HasValue)
        {
            return RedirectToAction("Login");
        }

        var partner = DummyDataService.GetPartnerById(partnerId.Value);
        if (partner == null)
        {
            return RedirectToAction("Login");
        }

        var regions = DummyDataService.GetRegionsByPartnerId(partnerId.Value);
        var services = DummyDataService.GetServicesByPartnerId(partnerId.Value);
        var partnerServices = DummyDataService.GetPartnerServicesByPartnerId(partnerId.Value);

        ViewBag.Partner = partner;
        ViewBag.RegionsCount = regions.Count;
        ViewBag.ServicesCount = partnerServices.Count(ps => ps.IsActive);
        ViewBag.ActiveServicesCount = partnerServices.Count(ps => ps.IsActive);

        return View();
    }

    [HttpGet("regions")]
    public IActionResult Regions()
    {
        var partnerId = HttpContext.Session.GetInt32("PartnerId");
        if (!partnerId.HasValue)
        {
            return RedirectToAction("Login");
        }

        var regions = DummyDataService.GetRegionsByPartnerId(partnerId.Value);
        return View(regions);
    }

    [HttpGet("regions/add")]
    public IActionResult AddRegion()
    {
        var partnerId = HttpContext.Session.GetInt32("PartnerId");
        if (!partnerId.HasValue)
        {
            return RedirectToAction("Login");
        }

        var locations = DummyDataService.GetAvailableLocations();
        return View(locations);
    }

    [HttpPost("regions/add")]
    public IActionResult AddRegion(int locationId)
    {
        var partnerId = HttpContext.Session.GetInt32("PartnerId");
        if (!partnerId.HasValue)
        {
            return RedirectToAction("Login");
        }

        if (DummyDataService.TryAddRegionForPartner(partnerId.Value, locationId, out var error))
        {
            return RedirectToAction("Regions");
        }

        var locations = DummyDataService.GetAvailableLocations();
        ViewBag.Error = error ?? "Bilinmeyen bir hata oluştu.";
        return View(locations);
    }

    [HttpGet("services")]
    public IActionResult Services()
    {
        var partnerId = HttpContext.Session.GetInt32("PartnerId");
        if (!partnerId.HasValue)
        {
            return RedirectToAction("Login");
        }

        var categories = DummyDataService.GetAllCategories();
        return View(categories);
    }

    [HttpGet("services/category/{categoryId}")]
    public IActionResult CategoryServices(int categoryId)
    {
        var partnerId = HttpContext.Session.GetInt32("PartnerId");
        if (!partnerId.HasValue)
        {
            return RedirectToAction("Login");
        }

        var category = DummyDataService.GetCategoryById(categoryId);
        if (category == null)
        {
            return NotFound();
        }

        // Sistem hizmetlerini getir
        var systemServices = DummyDataService.GetSystemServicesByCategory(categoryId);
        
        // Partner'ın seçtiği hizmetleri getir
        var partnerServices = DummyDataService.GetPartnerServicesByPartnerIdAndCategory(partnerId.Value, categoryId);
        var selectedServiceIds = partnerServices.Where(ps => ps.IsActive).Select(ps => ps.SystemServiceId).ToHashSet();

        ViewBag.Category = category;
        ViewBag.SelectedServiceIds = selectedServiceIds;
        ViewBag.PartnerServices = partnerServices;
        
        return View(systemServices);
    }

    [HttpPost("services/category/{categoryId}/select")]
    public IActionResult SelectServices(int categoryId, List<int> selectedServiceIds)
    {
        var partnerId = HttpContext.Session.GetInt32("PartnerId");
        if (!partnerId.HasValue)
        {
            return RedirectToAction("Login");
        }

        // Mevcut seçimleri al
        var existingPartnerServices = DummyDataService.GetPartnerServicesByPartnerIdAndCategory(partnerId.Value, categoryId);
        var existingServiceIds = existingPartnerServices.Select(ps => ps.SystemServiceId).ToHashSet();

        // Yeni seçilenleri ekle
        if (selectedServiceIds != null)
        {
            foreach (var systemServiceId in selectedServiceIds)
            {
                if (!existingServiceIds.Contains(systemServiceId))
                {
                    DummyDataService.AddPartnerService(partnerId.Value, systemServiceId);
                }
            }
        }

        // Seçimi kaldırılanları pasif yap
        foreach (var existingService in existingPartnerServices)
        {
            if (selectedServiceIds == null || !selectedServiceIds.Contains(existingService.SystemServiceId))
            {
                DummyDataService.RemovePartnerService(existingService.Id);
            }
        }

        return RedirectToAction("CategoryServices", new { categoryId });
    }

    [HttpGet("services/category/{categoryId}/add")]
    public IActionResult AddService(int categoryId)
    {
        var partnerId = HttpContext.Session.GetInt32("PartnerId");
        if (!partnerId.HasValue)
        {
            return RedirectToAction("Login");
        }

        var category = DummyDataService.GetCategoryById(categoryId);
        if (category == null)
        {
            return NotFound();
        }

        ViewBag.Category = category;
        return View();
    }

    [HttpPost("services/category/{categoryId}/add")]
    public IActionResult AddService(int categoryId, string name, string description, bool isActive = true)
    {
        var partnerId = HttpContext.Session.GetInt32("PartnerId");
        if (!partnerId.HasValue)
        {
            return RedirectToAction("Login");
        }

        var category = DummyDataService.GetCategoryById(categoryId);
        if (category == null)
        {
            return NotFound();
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            ViewBag.Category = category;
            ViewBag.Error = "Hizmet adı zorunludur.";
            return View();
        }

        var service = new Service
        {
            Name = name.Trim(),
            Description = description?.Trim() ?? string.Empty,
            PartnerId = partnerId.Value,
            CategoryId = categoryId,
            IsActive = isActive,
            Price = null
        };

        DummyDataService.AddService(service);
        return RedirectToAction("CategoryServices", new { categoryId });
    }

    [HttpPost("service/{id}/delete")]
    public IActionResult DeleteService(int id)
    {
        var partnerId = HttpContext.Session.GetInt32("PartnerId");
        if (!partnerId.HasValue)
        {
            return RedirectToAction("Login");
        }

        var service = DummyDataService.GetServiceById(id);
        if (service == null || service.PartnerId != partnerId.Value)
        {
            return NotFound();
        }

        var categoryId = service.CategoryId;
        DummyDataService.DeleteService(id);
        return RedirectToAction("CategoryServices", new { categoryId });
    }

    [HttpGet("partner-service/{partnerServiceId}/price")]
    public IActionResult SetPartnerServicePrice(int partnerServiceId, int? regionId = null)
    {
        var partnerId = HttpContext.Session.GetInt32("PartnerId");
        if (!partnerId.HasValue)
        {
            return RedirectToAction("Login");
        }

        var partnerService = DummyDataService.GetPartnerServiceById(partnerServiceId);
        if (partnerService == null || partnerService.PartnerId != partnerId.Value)
        {
            return NotFound();
        }

        var partnerRegions = DummyDataService.GetRegionsByPartnerId(partnerId.Value);
        var regionPrices = DummyDataService.GetRegionPricesForPartnerService(partnerServiceId);

        var viewModel = new ServicePriceViewModel
        {
            ServiceId = partnerServiceId,
            ServiceName = partnerService.SystemService?.Name ?? "Bilinmeyen Hizmet",
            ServiceDescription = partnerService.SystemService?.Description ?? "",
            CategoryId = partnerService.SystemService?.CategoryId ?? 0,
            RegionPrices = partnerRegions.Select(region =>
            {
                var price = regionPrices.FirstOrDefault(rp => rp.RegionId == region.Id);
                return new RegionPriceViewModel
                {
                    RegionId = region.Id,
                    City = region.City,
                    District = region.District,
                    RegionName = region.Name,
                    Price = price?.Price
                };
            }).ToList()
        };

        ViewBag.RegionId = regionId;
        return View("SetPrice", viewModel);
    }

    [HttpPost("partner-service/{partnerServiceId}/price")]
    public IActionResult SetPartnerServicePrice(int partnerServiceId, List<RegionPriceInput> regionPrices, int? regionId = null)
    {
        var partnerId = HttpContext.Session.GetInt32("PartnerId");
        if (!partnerId.HasValue)
        {
            return RedirectToAction("Login");
        }

        var partnerService = DummyDataService.GetPartnerServiceById(partnerServiceId);
        if (partnerService == null || partnerService.PartnerId != partnerId.Value)
        {
            return NotFound();
        }

        if (regionPrices != null)
        {
            foreach (var regionPrice in regionPrices)
            {
                DummyDataService.SetPartnerServiceRegionPrice(partnerServiceId, regionPrice.RegionId, regionPrice.Price);
            }
        }

        // Eğer belirli bir bölgeden geliyorsa, o bölgeye geri dön
        if (regionId.HasValue)
        {
            return RedirectToAction("RegionServiceDetail", new { regionId = regionId.Value });
        }

        return RedirectToAction("CategoryServices", new { categoryId = partnerService.SystemService?.CategoryId ?? 0 });
    }

    [HttpGet("service/{id}/price")]
    public IActionResult SetPrice(int id)
    {
        var partnerId = HttpContext.Session.GetInt32("PartnerId");
        if (!partnerId.HasValue)
        {
            return RedirectToAction("Login");
        }

        var service = DummyDataService.GetServiceById(id);
        if (service == null || service.PartnerId != partnerId.Value)
        {
            return NotFound();
        }

        var partnerRegions = DummyDataService.GetRegionsByPartnerId(partnerId.Value);
        var regionPrices = DummyDataService.GetRegionPricesForService(id);

        var viewModel = new ServicePriceViewModel
        {
            ServiceId = service.Id,
            ServiceName = service.Name,
            ServiceDescription = service.Description,
            CategoryId = service.CategoryId,
            RegionPrices = partnerRegions.Select(region =>
            {
                var price = regionPrices.FirstOrDefault(rp => rp.RegionId == region.Id);
                return new RegionPriceViewModel
                {
                    RegionId = region.Id,
                    City = region.City,
                    District = region.District,
                    RegionName = region.Name,
                    Price = price?.Price
                };
            }).ToList()
        };

        return View(viewModel);
    }

    [HttpPost("service/{id}/price")]
    public IActionResult SetPrice(int id, List<RegionPriceInput> regionPrices)
    {
        var partnerId = HttpContext.Session.GetInt32("PartnerId");
        if (!partnerId.HasValue)
        {
            return RedirectToAction("Login");
        }

        var service = DummyDataService.GetServiceById(id);
        if (service == null || service.PartnerId != partnerId.Value)
        {
            return NotFound();
        }

        if (regionPrices != null)
        {
            foreach (var regionPrice in regionPrices)
            {
                DummyDataService.SetRegionPrice(id, regionPrice.RegionId, regionPrice.Price);
            }
        }

        return RedirectToAction("CategoryServices", new { categoryId = service.CategoryId });
    }

    [HttpGet("external-login")]
    public IActionResult ExternalLogin(string provider, string? returnUrl = null)
    {
        var redirectUrl = Url.Action("ExternalLoginCallback", "Partner", new { returnUrl });
        var properties = new AuthenticationProperties { RedirectUri = redirectUrl };

        if (provider == "Google")
        {
            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
        }
        else if (provider == "Apple")
        {
            return Challenge(properties, "Apple");
        }

        return RedirectToAction("Login");
    }

    [HttpGet("external-login-callback")]
    public async Task<IActionResult> ExternalLoginCallback(string? returnUrl = null)
    {
        // Try to get from external authentication (Google or Apple)
        var externalResult = await HttpContext.AuthenticateAsync(GoogleDefaults.AuthenticationScheme);
        string providerName = "Google";
        
        if (!externalResult.Succeeded)
        {
            externalResult = await HttpContext.AuthenticateAsync("Apple");
            providerName = "Apple";
        }

        if (externalResult.Succeeded)
        {
            var claims = externalResult.Principal?.Claims.ToList();
            var email = claims?.FirstOrDefault(c => c.Type == ClaimTypes.Email || c.Type == "email")?.Value;
            var name = claims?.FirstOrDefault(c => c.Type == ClaimTypes.Name || c.Type == "name")?.Value;
            var providerId = claims?.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(email))
            {
                TempData["Error"] = "E-posta adresi alınamadı. Lütfen tekrar deneyin.";
                await HttpContext.SignOutAsync(GoogleDefaults.AuthenticationScheme);
                await HttpContext.SignOutAsync("Apple");
                return RedirectToAction("Login");
            }

            // Check if user exists by OAuth provider
            var partner = DummyDataService.GetPartnerByOAuthProvider(providerName, providerId ?? "");
            
            if (partner == null)
            {
                // Check if email exists with different provider or regular login
                partner = DummyDataService.GetPartnerByEmail(email);
                if (partner != null)
                {
                    if (!string.IsNullOrEmpty(partner.OAuthProvider) && partner.OAuthProvider != providerName)
                    {
                        TempData["Error"] = "Bu e-posta adresi farklı bir giriş yöntemi ile kayıtlı.";
                        await HttpContext.SignOutAsync(GoogleDefaults.AuthenticationScheme);
                        await HttpContext.SignOutAsync("Apple");
                        return RedirectToAction("Login");
                    }
                    // If partner exists but doesn't have OAuth, update it
                    if (string.IsNullOrEmpty(partner.OAuthProvider))
                    {
                        partner.OAuthProvider = providerName;
                        partner.OAuthProviderId = providerId;
                    }
                }
                else
                {
                    // Create new partner (registration via OAuth)
                    partner = new Partner
                    {
                        Email = email.ToLower(),
                        FullName = name ?? email.Split('@')[0],
                        PhoneNumber = "",
                        CompanyName = "",
                        Password = "", // OAuth users don't need password
                        OAuthProvider = providerName,
                        OAuthProviderId = providerId
                    };
                    
                    DummyDataService.AddPartner(partner);
                }
            }

            // Sign in using session
            HttpContext.Session.SetInt32("PartnerId", partner.Id);
            HttpContext.Session.SetString("PartnerName", partner.FullName);
            
            // Clean up external authentication
            await HttpContext.SignOutAsync(GoogleDefaults.AuthenticationScheme);
            await HttpContext.SignOutAsync("Apple");

            return RedirectToAction("Dashboard");
        }

        TempData["Error"] = "Giriş başarısız. Lütfen tekrar deneyin.";
        return RedirectToAction("Login");
    }

    [HttpGet("region-services")]
    public IActionResult RegionServices()
    {
        var partnerId = HttpContext.Session.GetInt32("PartnerId");
        if (!partnerId.HasValue)
        {
            return RedirectToAction("Login");
        }

        var regionStats = DummyDataService.GetRegionServiceStatsByPartnerId(partnerId.Value);
        return View(regionStats);
    }

    [HttpGet("region-services/{regionId}")]
    public IActionResult RegionServiceDetail(int regionId)
    {
        var partnerId = HttpContext.Session.GetInt32("PartnerId");
        if (!partnerId.HasValue)
        {
            return RedirectToAction("Login");
        }

        var regionDetail = DummyDataService.GetRegionServiceDetails(partnerId.Value, regionId);
        if (regionDetail == null)
        {
            return NotFound();
        }

        return View(regionDetail);
    }

    [HttpPost("region-services/{regionId}/toggle")]
    public IActionResult ToggleRegionService(int regionId, int partnerServiceId, bool isActive)
    {
        var partnerId = HttpContext.Session.GetInt32("PartnerId");
        if (!partnerId.HasValue)
        {
            return RedirectToAction("Login");
        }

        // Eğer aktif yapılıyorsa ve fiyat yoksa, fiyat ekleme sayfasına yönlendir
        if (isActive)
        {
            var regionPrice = DummyDataService.GetRegionPricesForPartnerService(partnerServiceId)
                .FirstOrDefault(p => p.RegionId == regionId);
            
            if (regionPrice?.Price == null)
            {
                // Fiyat belirleme sayfasına yönlendir
                return RedirectToAction("SetPartnerServicePrice", new { partnerServiceId, regionId });
            }
        }

        return RedirectToAction("RegionServiceDetail", new { regionId });
    }

    [HttpGet("region-services/edit")]
    public IActionResult EditRegionServices()
    {
        var partnerId = HttpContext.Session.GetInt32("PartnerId");
        if (!partnerId.HasValue)
        {
            return RedirectToAction("Login");
        }

        var regionServices = DummyDataService.GetRegionServicesByPartnerId(partnerId.Value);
        return View(regionServices);
    }

    [HttpPost("region-services/update")]
    public IActionResult UpdateRegionServicePrice(int regionId, int partnerServiceId, decimal? price)
    {
        var partnerId = HttpContext.Session.GetInt32("PartnerId");
        if (!partnerId.HasValue)
        {
            return RedirectToAction("Login");
        }

        DummyDataService.UpdateRegionServicePrice(partnerId.Value, regionId, partnerServiceId, price);
        return Json(new { success = true });
    }

    [HttpPost("region-services/update-all")]
    public IActionResult UpdateAllRegionServicePrices([FromBody] List<RegionServicePriceUpdate> updates)
    {
        var partnerId = HttpContext.Session.GetInt32("PartnerId");
        if (!partnerId.HasValue)
        {
            return RedirectToAction("Login");
        }

        if (updates != null)
        {
            foreach (var update in updates)
            {
                DummyDataService.UpdateRegionServicePrice(partnerId.Value, update.RegionId, update.PartnerServiceId, update.Price);
            }
        }

        return RedirectToAction("RegionServices");
    }
}