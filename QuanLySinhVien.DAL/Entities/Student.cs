using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLySinhVien.DAL.Entities;

[Table("Student")]
public class Student
{
    public int Id { get; set; }
    public required string FullName { get; set; }
    public double Grade { get; set; }

    public int? ClassId { get; set; }
    public Class? Class { get; set; }
}

[Table("Class")]
public class Class
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public List<Student> Students { get; set; } = new();

    public override string ToString() => Name;
}