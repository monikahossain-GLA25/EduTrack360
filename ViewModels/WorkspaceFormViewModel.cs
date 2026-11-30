using System.ComponentModel.DataAnnotations;

namespace EduTrack360.ViewModels;

public class WorkspaceFormViewModel : IValidatableObject
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Workspace name is required.")]
    [StringLength(150)]
    [Display(Name = "Workspace Name")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [StringLength(300)]
    public string? Goal { get; set; }

    [Range(1, int.MaxValue,
        ErrorMessage = "Select a preparation domain.")]
    [Display(Name = "Preparation Domain")]
    public int PreparationDomainId { get; set; }

    [Display(Name = "Specialization")]
    public int? PreparationOptionId { get; set; }

    [StringLength(100)]
    [Display(Name = "Custom Specialization")]
    public string? CustomOptionName { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Start Date")]
    public DateTime StartDate { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    [Display(Name = "Target Date")]
    public DateTime? TargetDate { get; set; }

    [Display(Name = "Active Workspace")]
    public bool IsActive { get; set; } = true;

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (TargetDate.HasValue &&
            TargetDate.Value.Date < StartDate.Date)
        {
            yield return new ValidationResult(
                "Target date cannot be before start date.",
                new[] { nameof(TargetDate) });
        }
    }
}