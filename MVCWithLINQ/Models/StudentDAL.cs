using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Linq.Expressions;
using MVCWithLINQ.Models;


public class StudentDAL
{
    MVCDBDataContext context;
    public StudentDAL()
    {
        string con = ConfigurationManager.ConnectionStrings["MVCDBConnectionString"].ConnectionString;
        context = new MVCDBDataContext(con);
    }
    public List<Student> GetStudent(bool? Status)
    {
        List<Student> student;
        if (Status == null)
            student = context.Students.ToList();
        else
            student = (from s in context.Students where s.Status == Status select s).ToList();
        return student;
    }
    public void AddStudent(Student student)
    {
        try
        {
            context.Students.InsertOnSubmit(student);
            context.SubmitChanges();
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    public Student GetStudent(int Sid, bool? Status)
    {
        Student student;
        try
        {
            if (Status == null)
                student = (from s in context.Students where s.Sid == Sid select s).Single();
            else
                student = (from s in context.Students where s.Sid == Sid && s.Status == Status select s).Single();
            return student;
        }
        catch (Exception ex)
        {
            throw ex;
        }

    }
    public void UpdateStudent(Student student)
    {
        try
        {
            Student OldStudent = context.Students.SingleOrDefault(S => S.Sid == student.Sid);
            OldStudent.Sid = student.Sid;
            OldStudent.Name = student.Name;
            OldStudent.Fees = student.Fees;
            OldStudent.Photo = student.Photo;
            OldStudent.Status = student.Status;
            context.SubmitChanges();
        }
        catch (Exception ex)
        {
            throw ex; 
        }
    }
    public void DeleteStudent(Student student)
    {
        try
        {
            Student OldStudent = context.Students.SingleOrDefault(S => S.Sid == student.Sid);
            //context.Students.DeleteOnSubmit(OldStudent);

            OldStudent.Status =false; 
            context.SubmitChanges();
        }
        catch (Exception ex)
        {
            throw ex; 
        }
    }
    
}
