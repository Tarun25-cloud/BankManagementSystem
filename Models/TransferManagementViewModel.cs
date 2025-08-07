using System.ComponentModel.DataAnnotations;

namespace TransferManagement.Models
{
    public class TransferManagementViewModel
    {
        // Employee Details
        [Required]
        public string EmployeeId { get; set; } = string.Empty;
        
        [Required]
        public string EmployeeName { get; set; } = string.Empty;
        
        [Required]
        public string Department { get; set; } = string.Empty;
        
        [Required]
        public string Position { get; set; } = string.Empty;

        // Travel Details
        [Required]
        public string FromLocation { get; set; } = string.Empty;
        
        [Required]
        public string ToLocation { get; set; } = string.Empty;
        
        [Required]
        public DateTime TransferDate { get; set; }
        
        public string TravelMode { get; set; } = string.Empty;

        // Skill & Role
        [Required]
        public string CurrentRole { get; set; } = string.Empty;
        
        [Required]
        public string NewRole { get; set; } = string.Empty;
        
        public string Skills { get; set; } = string.Empty;
        
        public string Qualifications { get; set; } = string.Empty;

        // Documents & Remarks
        public IFormFile? Form1196 { get; set; }
        
        public IFormFile? Resume { get; set; }
        
        public string OverallRemarks { get; set; } = string.Empty;

        // Step tracking
        public int CurrentStep { get; set; } = 1;
        
        public bool IsEmployeeDetailsComplete { get; set; }
        
        public bool IsTravelDetailsComplete { get; set; }
        
        public bool IsSkillRoleComplete { get; set; }
    }
}