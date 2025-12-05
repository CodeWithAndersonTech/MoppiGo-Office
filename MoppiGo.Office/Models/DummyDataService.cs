using MoppiGo.Office.Models.ViewModels;

namespace MoppiGo.Office.Models;

public class DummyDataService
{
    private static List<Partner> _partners = new()
    {
        new Partner { Id = 1, Email = "partner1@moppigo.com", Password = "123456", FullName = "Ahmet Yılmaz", PhoneNumber = "+90 555 123 4567", CompanyName = "Yılmaz Hizmetler" },
        new Partner { Id = 2, Email = "partner2@moppigo.com", Password = "123456", FullName = "Ayşe Demir", PhoneNumber = "+90 555 234 5678", CompanyName = "Demir Çözümler" },
        new Partner { Id = 3, Email = "partner3@moppigo.com", Password = "123456", FullName = "Mehmet Kaya", PhoneNumber = "+90 555 345 6789", CompanyName = "Kaya Servis" }
    };

    private static List<Region> _regions = new()
    {
        new Region { Id = 1, Country = "Türkiye", Name = "Kadıköy", City = "İstanbul", District = "Kadıköy" },
        new Region { Id = 2, Country = "Türkiye", Name = "Beşiktaş", City = "İstanbul", District = "Beşiktaş" },
        new Region { Id = 3, Country = "Türkiye", Name = "Şişli", City = "İstanbul", District = "Şişli" },
        new Region { Id = 4, Country = "Türkiye", Name = "Çankaya", City = "Ankara", District = "Çankaya" },
        new Region { Id = 5, Country = "Türkiye", Name = "Keçiören", City = "Ankara", District = "Keçiören" },
        new Region { Id = 6, Country = "Türkiye", Name = "Konak", City = "İzmir", District = "Konak" },
        new Region { Id = 7, Country = "Türkiye", Name = "Bornova", City = "İzmir", District = "Bornova" }
    };

    private static List<LocationOption> _availableLocations = new()
    {
        new LocationOption { Id = 1, Country = "Türkiye", City = "İstanbul", District = "Kadıköy", RegionName = "Kadıköy" },
        new LocationOption { Id = 2, Country = "Türkiye", City = "İstanbul", District = "Beşiktaş", RegionName = "Beşiktaş" },
        new LocationOption { Id = 3, Country = "Türkiye", City = "İstanbul", District = "Şişli", RegionName = "Şişli" },
        new LocationOption { Id = 4, Country = "Türkiye", City = "Ankara", District = "Çankaya", RegionName = "Çankaya" },
        new LocationOption { Id = 5, Country = "Türkiye", City = "Ankara", District = "Keçiören", RegionName = "Keçiören" },
        new LocationOption { Id = 6, Country = "Türkiye", City = "İzmir", District = "Konak", RegionName = "Konak" },
        new LocationOption { Id = 7, Country = "Türkiye", City = "İzmir", District = "Bornova", RegionName = "Bornova" },
        new LocationOption { Id = 8, Country = "Türkiye", City = "Bursa", District = "Nilüfer", RegionName = "Nilüfer" },
        new LocationOption { Id = 9, Country = "Türkiye", City = "Antalya", District = "Muratpaşa", RegionName = "Muratpaşa" },
        new LocationOption { Id = 10, Country = "Almanya", City = "Berlin", District = "Mitte", RegionName = "Mitte" },
        new LocationOption { Id = 11, Country = "Almanya", City = "Münih", District = "Schwabing", RegionName = "Schwabing" },
        new LocationOption { Id = 12, Country = "Birleşik Krallık", City = "Londra", District = "Camden", RegionName = "Camden" }
    };

    private static List<PartnerRegion> _partnerRegions = new()
    {
        new PartnerRegion { PartnerId = 1, RegionId = 1 },
        new PartnerRegion { PartnerId = 1, RegionId = 2 },
        new PartnerRegion { PartnerId = 1, RegionId = 3 },
        new PartnerRegion { PartnerId = 2, RegionId = 4 },
        new PartnerRegion { PartnerId = 2, RegionId = 5 },
        new PartnerRegion { PartnerId = 3, RegionId = 6 },
        new PartnerRegion { PartnerId = 3, RegionId = 7 }
    };

    private static List<ServiceCategory> _categories = new()
    {
        new ServiceCategory { Id = 1, Name = "Araç", Description = "Araç ile ilgili tüm hizmetler", Icon = "🚗" }
    };

    // Sistem hizmetleri - tüm partnerlar için kullanılabilir
    private static List<SystemService> _systemServices = new()
    {
        // Araç Hizmetleri
        new SystemService { Id = 1, Name = "Araç Detaylı Temizlik", Description = "İç ve dış detaylı araç temizliği, cila, parlatma", CategoryId = 1 },
        new SystemService { Id = 2, Name = "Araç İç Temizlik", Description = "Koltuk, halı ve iç mekan temizliği", CategoryId = 1 },
        new SystemService { Id = 3, Name = "Araç Dış Yıkama", Description = "Dış yüzey yıkama ve kurulama", CategoryId = 1 },
        new SystemService { Id = 4, Name = "Araç Cila İşlemi", Description = "Profesyonel cila ve koruma", CategoryId = 1 },
        new SystemService { Id = 5, Name = "Araç Motor Temizliği", Description = "Motor bölümü temizlik ve bakım", CategoryId = 1 },
        new SystemService { Id = 6, Name = "Araç Ozonlama", Description = "Dezenfeksiyon ve koku giderme", CategoryId = 1 }
    };

    // Partner'ın seçtiği hizmetler
    private static List<PartnerService> _partnerServices = new()
    {
        // Partner 1 seçmiş
        new PartnerService { Id = 1, PartnerId = 1, SystemServiceId = 1, IsActive = true },
        new PartnerService { Id = 2, PartnerId = 1, SystemServiceId = 2, IsActive = true },
        new PartnerService { Id = 3, PartnerId = 1, SystemServiceId = 3, IsActive = true },
        
        // Partner 2 seçmiş
        new PartnerService { Id = 4, PartnerId = 2, SystemServiceId = 1, IsActive = true },
        new PartnerService { Id = 5, PartnerId = 2, SystemServiceId = 5, IsActive = true },
        
        // Partner 3 seçmiş
        new PartnerService { Id = 6, PartnerId = 3, SystemServiceId = 1, IsActive = true },
        new PartnerService { Id = 7, PartnerId = 3, SystemServiceId = 3, IsActive = true },
        new PartnerService { Id = 8, PartnerId = 3, SystemServiceId = 6, IsActive = true }
    };

    // Partner hizmetleri için bölge fiyatları (PartnerServiceId kullanarak)
    private static List<ServiceRegionPrice> _partnerServiceRegionPrices = new()
    {
        // Partner 1 - Service 1 (Araç Detaylı Temizlik) için bölge fiyatları
        new ServiceRegionPrice { ServiceId = 1, RegionId = 1, Price = 850 }, // PartnerServiceId = 1
        new ServiceRegionPrice { ServiceId = 1, RegionId = 2, Price = 900 },
        new ServiceRegionPrice { ServiceId = 1, RegionId = 3, Price = 920 },
        
        // Partner 1 - Service 2 (Araç İç Temizlik) için bölge fiyatları
        new ServiceRegionPrice { ServiceId = 2, RegionId = 1, Price = 420 }, // PartnerServiceId = 2
        new ServiceRegionPrice { ServiceId = 2, RegionId = 2, Price = 430 },
        
        // Partner 2 - Service 1 (Araç Detaylı Temizlik) için bölge fiyatları
        new ServiceRegionPrice { ServiceId = 4, RegionId = 4, Price = 780 }, // PartnerServiceId = 4
        new ServiceRegionPrice { ServiceId = 4, RegionId = 5, Price = 760 },
        
        // Partner 3 - Service 1 (Araç Detaylı Temizlik) için bölge fiyatları
        new ServiceRegionPrice { ServiceId = 6, RegionId = 6, Price = null }, // PartnerServiceId = 6
        new ServiceRegionPrice { ServiceId = 6, RegionId = 7, Price = null }
    };

    private static List<Service> _services = new()
    {
        // Partner 1 - Araç Hizmetleri
        new Service { Id = 1, Name = "Araç Detaylı Temizlik", Description = "İç ve dış detaylı araç temizliği, cila, parlatma", Price = 800, PartnerId = 1, CategoryId = 1, IsActive = true },
        new Service { Id = 2, Name = "Araç İç Temizlik", Description = "Koltuk, halı ve iç mekan temizliği", Price = 400, PartnerId = 1, CategoryId = 1, IsActive = true },
        new Service { Id = 3, Name = "Araç Dış Yıkama", Description = "Dış yüzey yıkama ve kurulama", Price = 200, PartnerId = 1, CategoryId = 1, IsActive = true },
        new Service { Id = 4, Name = "Araç Cila İşlemi", Description = "Profesyonel cila ve koruma", Price = 600, PartnerId = 1, CategoryId = 1, IsActive = true },
        
        // Partner 2 - Araç Hizmetleri
        new Service { Id = 5, Name = "Araç Detaylı Temizlik", Description = "İç ve dış detaylı araç temizliği, cila, parlatma", Price = 750, PartnerId = 2, CategoryId = 1, IsActive = true },
        new Service { Id = 6, Name = "Araç Motor Temizliği", Description = "Motor bölümü temizlik ve bakım", Price = 350, PartnerId = 2, CategoryId = 1, IsActive = true },
        new Service { Id = 7, Name = "Araç İç Temizlik", Description = "Koltuk, halı ve iç mekan temizliği", Price = 450, PartnerId = 2, CategoryId = 1, IsActive = true },
        
        // Partner 3 - Araç Hizmetleri
        new Service { Id = 8, Name = "Araç Detaylı Temizlik", Description = "İç ve dış detaylı araç temizliği, cila, parlatma", Price = null, PartnerId = 3, CategoryId = 1, IsActive = true },
        new Service { Id = 9, Name = "Araç Dış Yıkama", Description = "Dış yüzey yıkama ve kurulama", Price = 180, PartnerId = 3, CategoryId = 1, IsActive = true },
        new Service { Id = 10, Name = "Araç Ozonlama", Description = "Dezenfeksiyon ve koku giderme", Price = 500, PartnerId = 3, CategoryId = 1, IsActive = true }
    };

    private static List<ServiceRegionPrice> _serviceRegionPrices = new()
    {
        // Service 1 (Partner 1 -> Regions 1-3)
        new ServiceRegionPrice { ServiceId = 1, RegionId = 1, Price = 850 },
        new ServiceRegionPrice { ServiceId = 1, RegionId = 2, Price = 900 },
        new ServiceRegionPrice { ServiceId = 1, RegionId = 3, Price = 920 },
        new ServiceRegionPrice { ServiceId = 2, RegionId = 1, Price = 420 },
        new ServiceRegionPrice { ServiceId = 2, RegionId = 2, Price = 430 },
        new ServiceRegionPrice { ServiceId = 3, RegionId = 1, Price = 220 },
        new ServiceRegionPrice { ServiceId = 3, RegionId = 2, Price = 210 },
        new ServiceRegionPrice { ServiceId = 4, RegionId = 3, Price = 610 },

        // Service 5-7 (Partner 2 -> Regions 4-5)
        new ServiceRegionPrice { ServiceId = 5, RegionId = 4, Price = 780 },
        new ServiceRegionPrice { ServiceId = 5, RegionId = 5, Price = 760 },
        new ServiceRegionPrice { ServiceId = 6, RegionId = 4, Price = 360 },
        new ServiceRegionPrice { ServiceId = 7, RegionId = 5, Price = 480 },

        // Service 8-10 (Partner 3 -> Regions 6-7)
        new ServiceRegionPrice { ServiceId = 8, RegionId = 6, Price = null },
        new ServiceRegionPrice { ServiceId = 8, RegionId = 7, Price = null },
        new ServiceRegionPrice { ServiceId = 9, RegionId = 6, Price = 190 },
        new ServiceRegionPrice { ServiceId = 10, RegionId = 7, Price = 520 },
    };

    private static Service AttachNavigationData(Service service)
    {
        service.Category = _categories.FirstOrDefault(c => c.Id == service.CategoryId);
        service.RegionPrices = _serviceRegionPrices
            .Where(p => p.ServiceId == service.Id)
            .Select(p =>
            {
                p.Region = _regions.FirstOrDefault(r => r.Id == p.RegionId);
                return p;
            })
            .ToList();
        return service;
    }

    public static Partner? GetPartnerByEmail(string email)
    {
        return _partners.FirstOrDefault(p => p.Email == email);
    }

    public static Partner? GetPartnerById(int id)
    {
        return _partners.FirstOrDefault(p => p.Id == id);
    }

    public static Partner? GetPartnerByOAuthProvider(string provider, string providerId)
    {
        return _partners.FirstOrDefault(p => p.OAuthProvider == provider && p.OAuthProviderId == providerId);
    }

    public static Partner AddPartner(Partner partner)
    {
        partner.Id = _partners.Any() ? _partners.Max(p => p.Id) + 1 : 1;
        _partners.Add(partner);
        return partner;
    }

    public static List<Region> GetRegionsByPartnerId(int partnerId)
    {
        var regionIds = _partnerRegions.Where(pr => pr.PartnerId == partnerId).Select(pr => pr.RegionId).ToList();
        return _regions.Where(r => regionIds.Contains(r.Id)).ToList();
    }

    public static List<Service> GetServicesByPartnerId(int partnerId)
    {
        return _services
            .Where(s => s.PartnerId == partnerId)
            .Select(AttachNavigationData)
            .ToList();
    }

    public static List<Service> GetServicesByPartnerIdAndCategory(int partnerId, int categoryId)
    {
        return _services
            .Where(s => s.PartnerId == partnerId && s.CategoryId == categoryId)
            .Select(AttachNavigationData)
            .ToList();
    }

    public static List<LocationOption> GetAvailableLocations()
    {
        return _availableLocations.ToList();
    }

    public static List<ServiceCategory> GetAllCategories()
    {
        return _categories.ToList();
    }

    public static ServiceCategory? GetCategoryById(int categoryId)
    {
        return _categories.FirstOrDefault(c => c.Id == categoryId);
    }

    public static List<ServiceRegionPrice> GetRegionPricesForService(int serviceId)
    {
        return _serviceRegionPrices
            .Where(p => p.ServiceId == serviceId)
            .Select(p =>
            {
                p.Region = _regions.FirstOrDefault(r => r.Id == p.RegionId);
                return p;
            })
            .ToList();
    }

    public static Service? GetServiceById(int serviceId)
    {
        var service = _services.FirstOrDefault(s => s.Id == serviceId);
        return service == null ? null : AttachNavigationData(service);
    }

    public static void SetRegionPrice(int serviceId, int regionId, decimal? price)
    {
        var regionPrice = _serviceRegionPrices.FirstOrDefault(p => p.ServiceId == serviceId && p.RegionId == regionId);
        if (regionPrice == null)
        {
            regionPrice = new ServiceRegionPrice { ServiceId = serviceId, RegionId = regionId, Price = price };
            _serviceRegionPrices.Add(regionPrice);
        }
        else
        {
            regionPrice.Price = price;
        }
    }

    public static void UpdateServicePrice(int serviceId, decimal price)
    {
        var service = _services.FirstOrDefault(s => s.Id == serviceId);
        if (service != null)
        {
            service.Price = price;
        }
    }

    public static Service AddService(Service service)
    {
        service.Id = _services.Any() ? _services.Max(s => s.Id) + 1 : 1;
        _services.Add(service);

        var partnerRegions = GetRegionsByPartnerId(service.PartnerId);
        foreach (var region in partnerRegions)
        {
            _serviceRegionPrices.Add(new ServiceRegionPrice
            {
                ServiceId = service.Id,
                RegionId = region.Id,
                Price = null
            });
        }

        return AttachNavigationData(service);
    }

    public static void DeleteService(int serviceId)
    {
        _services.RemoveAll(s => s.Id == serviceId);
        _serviceRegionPrices.RemoveAll(p => p.ServiceId == serviceId);
    }

    public static bool TryAddRegionForPartner(int partnerId, int locationId, out string? errorMessage)
    {
        errorMessage = null;
        var location = _availableLocations.FirstOrDefault(l => l.Id == locationId);
        if (location == null)
        {
            errorMessage = "Seçilen bölge bulunamadı.";
            return false;
        }

        var region = _regions.FirstOrDefault(r =>
            r.Country == location.Country &&
            r.City == location.City &&
            r.District == location.District &&
            r.Name == location.RegionName);

        if (region == null)
        {
            region = new Region
            {
                Id = _regions.Any() ? _regions.Max(r => r.Id) + 1 : 1,
                Country = location.Country,
                City = location.City,
                District = location.District,
                Name = location.RegionName
            };
            _regions.Add(region);
        }

        var alreadyAssigned = _partnerRegions.Any(pr => pr.PartnerId == partnerId && pr.RegionId == region.Id);
        if (alreadyAssigned)
        {
            errorMessage = "Bu bölge zaten portföyünüzde mevcut.";
            return false;
        }

        _partnerRegions.Add(new PartnerRegion { PartnerId = partnerId, RegionId = region.Id });

        // Eski sistem için (geriye dönük uyumluluk)
        var partnerServices = _services.Where(s => s.PartnerId == partnerId).ToList();
        foreach (var service in partnerServices)
        {
            if (!_serviceRegionPrices.Any(p => p.ServiceId == service.Id && p.RegionId == region.Id))
            {
                _serviceRegionPrices.Add(new ServiceRegionPrice
                {
                    ServiceId = service.Id,
                    RegionId = region.Id,
                    Price = null
                });
            }
        }

        // Yeni sistem için - partner hizmetleri için fiyat kayıtları oluştur
        AddRegionPricesForPartnerServices(partnerId, region.Id);

        return true;
    }

    // Sistem hizmetleri metodları
    public static List<SystemService> GetSystemServicesByCategory(int categoryId)
    {
        return _systemServices
            .Where(s => s.CategoryId == categoryId)
            .Select(s =>
            {
                s.Category = _categories.FirstOrDefault(c => c.Id == s.CategoryId);
                return s;
            })
            .ToList();
    }

    public static SystemService? GetSystemServiceById(int systemServiceId)
    {
        var service = _systemServices.FirstOrDefault(s => s.Id == systemServiceId);
        if (service != null)
        {
            service.Category = _categories.FirstOrDefault(c => c.Id == service.CategoryId);
        }
        return service;
    }

    // Partner hizmet seçimleri metodları
    public static List<PartnerService> GetPartnerServicesByPartnerId(int partnerId)
    {
        return _partnerServices
            .Where(ps => ps.PartnerId == partnerId)
            .Select(ps =>
            {
                ps.SystemService = GetSystemServiceById(ps.SystemServiceId);
                return ps;
            })
            .ToList();
    }

    public static List<PartnerService> GetPartnerServicesByPartnerIdAndCategory(int partnerId, int categoryId)
    {
        return _partnerServices
            .Where(ps => ps.PartnerId == partnerId)
            .Select(ps =>
            {
                ps.SystemService = GetSystemServiceById(ps.SystemServiceId);
                return ps;
            })
            .Where(ps => ps.SystemService?.CategoryId == categoryId)
            .ToList();
    }

    public static PartnerService? GetPartnerServiceById(int partnerServiceId)
    {
        var partnerService = _partnerServices.FirstOrDefault(ps => ps.Id == partnerServiceId);
        if (partnerService != null)
        {
            partnerService.SystemService = GetSystemServiceById(partnerService.SystemServiceId);
        }
        return partnerService;
    }

    public static bool IsServiceSelectedByPartner(int partnerId, int systemServiceId)
    {
        return _partnerServices.Any(ps => ps.PartnerId == partnerId && ps.SystemServiceId == systemServiceId && ps.IsActive);
    }

    public static PartnerService AddPartnerService(int partnerId, int systemServiceId)
    {
        // Zaten seçilmiş mi kontrol et
        var existing = _partnerServices.FirstOrDefault(ps => ps.PartnerId == partnerId && ps.SystemServiceId == systemServiceId);
        if (existing != null)
        {
            existing.IsActive = true;
            return existing;
        }

        var partnerService = new PartnerService
        {
            Id = _partnerServices.Any() ? _partnerServices.Max(ps => ps.Id) + 1 : 1,
            PartnerId = partnerId,
            SystemServiceId = systemServiceId,
            IsActive = true
        };
        _partnerServices.Add(partnerService);

        // Partner'ın bölgeleri için fiyat kayıtları oluştur
        var partnerRegions = GetRegionsByPartnerId(partnerId);
        foreach (var region in partnerRegions)
        {
            if (!_partnerServiceRegionPrices.Any(p => p.ServiceId == partnerService.Id && p.RegionId == region.Id))
            {
                _partnerServiceRegionPrices.Add(new ServiceRegionPrice
                {
                    ServiceId = partnerService.Id,
                    RegionId = region.Id,
                    Price = null
                });
            }
        }

        return partnerService;
    }

    public static void RemovePartnerService(int partnerServiceId)
    {
        var partnerService = _partnerServices.FirstOrDefault(ps => ps.Id == partnerServiceId);
        if (partnerService != null)
        {
            partnerService.IsActive = false;
            // Fiyat kayıtlarını sil
            _partnerServiceRegionPrices.RemoveAll(p => p.ServiceId == partnerServiceId);
        }
    }

    public static void SetPartnerServiceRegionPrice(int partnerServiceId, int regionId, decimal? price)
    {
        var regionPrice = _partnerServiceRegionPrices.FirstOrDefault(p => p.ServiceId == partnerServiceId && p.RegionId == regionId);
        if (regionPrice == null)
        {
            regionPrice = new ServiceRegionPrice { ServiceId = partnerServiceId, RegionId = regionId, Price = price };
            _partnerServiceRegionPrices.Add(regionPrice);
        }
        else
        {
            regionPrice.Price = price;
        }
    }

    public static List<ServiceRegionPrice> GetRegionPricesForPartnerService(int partnerServiceId)
    {
        return _partnerServiceRegionPrices
            .Where(p => p.ServiceId == partnerServiceId)
            .Select(p =>
            {
                p.Region = _regions.FirstOrDefault(r => r.Id == p.RegionId);
                return p;
            })
            .ToList();
    }

    // Yeni bölge eklendiğinde partner hizmetleri için fiyat kayıtları oluştur
    public static void AddRegionPricesForPartnerServices(int partnerId, int regionId)
    {
        var partnerServices = _partnerServices.Where(ps => ps.PartnerId == partnerId && ps.IsActive).ToList();
        foreach (var partnerService in partnerServices)
        {
            if (!_partnerServiceRegionPrices.Any(p => p.ServiceId == partnerService.Id && p.RegionId == regionId))
            {
                _partnerServiceRegionPrices.Add(new ServiceRegionPrice
                {
                    ServiceId = partnerService.Id,
                    RegionId = regionId,
                    Price = null
                });
            }
        }
    }

    // Bölge bazlı hizmet fiyatlarını getir
    public static List<RegionServiceViewModel> GetRegionServicesByPartnerId(int partnerId)
    {
        var regions = GetRegionsByPartnerId(partnerId);
        var partnerServices = GetPartnerServicesByPartnerId(partnerId).Where(ps => ps.IsActive).ToList();
        
        var result = new List<RegionServiceViewModel>();
        
        foreach (var region in regions)
        {
            var viewModel = new RegionServiceViewModel
            {
                RegionId = region.Id,
                RegionName = region.Name,
                City = region.City,
                District = region.District,
                Services = new List<ServicePriceInfo>()
            };
            
            foreach (var partnerService in partnerServices)
            {
                var regionPrice = _partnerServiceRegionPrices
                    .FirstOrDefault(p => p.ServiceId == partnerService.Id && p.RegionId == region.Id);
                
                viewModel.Services.Add(new ServicePriceInfo
                {
                    PartnerServiceId = partnerService.Id,
                    SystemServiceId = partnerService.SystemServiceId,
                    ServiceName = partnerService.SystemService?.Name ?? "Bilinmeyen Hizmet",
                    Price = regionPrice?.Price,
                    HasPrice = regionPrice?.Price.HasValue ?? false
                });
            }
            
            result.Add(viewModel);
        }
        
        return result;
    }

    // Bölge ve hizmet için fiyat güncelle
    public static void UpdateRegionServicePrice(int partnerId, int regionId, int partnerServiceId, decimal? price)
    {
        var partnerService = _partnerServices.FirstOrDefault(ps => ps.Id == partnerServiceId && ps.PartnerId == partnerId);
        if (partnerService == null) return;
        
        SetPartnerServiceRegionPrice(partnerServiceId, regionId, price);
    }

    // Bölge bazlı hizmet istatistiklerini getir
    public static List<RegionServiceStatsViewModel> GetRegionServiceStatsByPartnerId(int partnerId)
    {
        var regions = GetRegionsByPartnerId(partnerId);
        var partnerServices = GetPartnerServicesByPartnerId(partnerId);
        var result = new List<RegionServiceStatsViewModel>();

        foreach (var region in regions)
        {
            var activeCount = 0;
            var inactiveCount = 0;

            foreach (var partnerService in partnerServices)
            {
                var regionPrice = _partnerServiceRegionPrices
                    .FirstOrDefault(p => p.ServiceId == partnerService.Id && p.RegionId == region.Id);
                
                if (regionPrice?.Price.HasValue == true)
                {
                    activeCount++;
                }
                else if (partnerService.IsActive)
                {
                    inactiveCount++;
                }
            }

            result.Add(new RegionServiceStatsViewModel
            {
                RegionId = region.Id,
                RegionName = region.Name,
                City = region.City,
                District = region.District,
                ActiveServicesCount = activeCount,
                InactiveServicesCount = inactiveCount,
                TotalServicesCount = activeCount + inactiveCount
            });
        }

        return result;
    }

    // Belirli bir bölge için hizmet detaylarını getir
    public static RegionServiceDetailViewModel? GetRegionServiceDetails(int partnerId, int regionId)
    {
        var region = _regions.FirstOrDefault(r => r.Id == regionId);
        if (region == null) return null;

        var partnerRegions = GetRegionsByPartnerId(partnerId);
        if (!partnerRegions.Any(r => r.Id == regionId)) return null;

        var partnerServices = GetPartnerServicesByPartnerId(partnerId);
        var services = new List<RegionServiceItem>();

        foreach (var partnerService in partnerServices)
        {
            var regionPrice = _partnerServiceRegionPrices
                .FirstOrDefault(p => p.ServiceId == partnerService.Id && p.RegionId == regionId);

            services.Add(new RegionServiceItem
            {
                PartnerServiceId = partnerService.Id,
                SystemServiceId = partnerService.SystemServiceId,
                ServiceName = partnerService.SystemService?.Name ?? "Bilinmeyen Hizmet",
                ServiceDescription = partnerService.SystemService?.Description ?? "",
                Price = regionPrice?.Price,
                HasPrice = regionPrice?.Price.HasValue ?? false,
                IsActive = partnerService.IsActive && (regionPrice?.Price.HasValue ?? false)
            });
        }

        return new RegionServiceDetailViewModel
        {
            RegionId = region.Id,
            RegionName = region.Name,
            City = region.City,
            District = region.District,
            Services = services
        };
    }
}

