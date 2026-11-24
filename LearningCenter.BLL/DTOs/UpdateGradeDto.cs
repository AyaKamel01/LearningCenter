using System.ComponentModel.DataAnnotations;

namespace LearningCenter.BLL.DTOs;

public class UpdateGradeDto
{
    [Range(typeof(decimal), "0", "1000")]
    public decimal Score { get; set; }

    public string? Notes { get; set; }
}