using System.ComponentModel.DataAnnotations;

namespace Shared.Contracts;

public enum MaintenanceType
{
    [Display(Name = "Oil Only")] OilOnly = 1,
    [Display(Name = "Oil With Filters")] OilWithFilters,
    [Display(Name = "Without Oil Or Filters")] WithoutOilOrFilters,
    [Display(Name = "50H Maintenance")] _50HourMaintenance,
    [Display(Name = "1000H Maintenance")] _1000HourMaintenance,
    [Display(Name = "1200H Maintenance")] _1200HourMaintenance,
    [Display(Name = "2000H Maintenance")] _2000HourMaintenance,
}
