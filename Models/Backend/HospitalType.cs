using System.ComponentModel.DataAnnotations;

namespace medmaptr_admin.Models.Backend;

public enum HospitalType
{
    [Display(Name = "State Hospital")]
    State,

    [Display(Name = "Training & Research")]
    TrainingAndResearch,

    [Display(Name = "City Hospital")]
    CityHospital,

    [Display(Name = "University Hospital")]
    University,

    [Display(Name = "Private Hospital")]
    Private,

    [Display(Name = "Dental Hospital")]
    Dental,

    [Display(Name = "Maternity & Children")]
    MaternityAndChildren,

    [Display(Name = "Psychiatric Hospital")]
    Psychiatric,

    [Display(Name = "Rehabilitation Center")]
    Rehabilitation,

    [Display(Name = "Oncology Center")]
    Oncology,

    [Display(Name = "Emergency Center")]
    Emergency,

    [Display(Name = "Military Hospital")]
    Military,

    [Display(Name = "Specialty Clinic")]
    Specialty
}
