using System.ComponentModel.DataAnnotations;

namespace Shared.Contracts;

public enum PositionType
{
    [Display(Name = "Maintenance Engineer")] Maintenance_Engineer,
    [Display(Name = "Maintenance Technician")] Maintenance_Technician,
    [Display(Name = "Welding Technician")] Welding_Technician,
    [Display(Name = "Tire Technician")] Tire_Technician,
    [Display(Name = "Electrician")] Electrician
}
