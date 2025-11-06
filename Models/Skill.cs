namespace website.Models;

public class Skill
{
    public int Id { get; set; }
    public string? SkillName { get; set; }  // Örn: C#, React, Matlab
    public int SkillCategoryId { get; set; }

    public SkillCategory? SkillCategory { get; set; }   // Navigasyon
}