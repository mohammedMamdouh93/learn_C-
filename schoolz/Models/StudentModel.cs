using System;

namespace schoolz.Models;

public class StudentModel
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public char Gender { get; set; } 
    public int Age { get; set; }
    public string Grade { get; set; } = string.Empty;
}
