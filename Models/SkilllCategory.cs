namespace website.Models;

public class SkillCategory
{
    public int Id { get; set; }
    public string? CategoryName { get; set; }  // Örn: Teknik Bilgiler, Ek Beceriler

    public ICollection<Skill> Skills { get; set; } = null!;  // İlişki
}