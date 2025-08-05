using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Web;
using System.Web.Mvc;
using MVCWithLINQ.Models;
public class StudentController : Controller
{
    StudentDAL dal = new StudentDAL();

    #region Select
    public ViewResult DisplayStudents()
    {
        var student = dal.GetStudent(null);
        return View(student);
    }
    public ViewResult DisplayStudent(int Sid)
    {
        var Student = dal.GetStudent(Sid, true);
        return View(Student);
    }

    #endregion

    #region Insert
    [HttpGet]
    public ViewResult AddStudent()
    {
        return View();
    }
    [HttpPost]
    public RedirectToRouteResult AddStudent(Student student, HttpPostedFileBase selectedFile)
    {
        if (selectedFile != null)
        {
            string PhysicalPath = Server.MapPath("~/Uploads/");
            if (!Directory.Exists(PhysicalPath))
                Directory.CreateDirectory(PhysicalPath);
            selectedFile.SaveAs(PhysicalPath + selectedFile.FileName);
            student.Photo = selectedFile.FileName;
        }
        else
        {
            student.Photo = "~/Uploads/Person Logo.png";
        }
            student.Status = true;
        dal.AddStudent(student);
        return RedirectToAction("DisplayStudents");
    }
    #endregion

    #region Update
    public ViewResult EditStudent (int Sid)
    {
        var Student = dal.GetStudent(Sid, true);
        return View(Student);  
    }
    public RedirectToRouteResult UpdateStudent(Student student ,HttpPostedFileBase selectedFile)
    {
        if (selectedFile != null)
        {
            string PhysicalPath = Server.MapPath("~/Uploads/");
            if (!Directory.Exists(PhysicalPath))
                Directory.CreateDirectory(PhysicalPath);
            selectedFile.SaveAs(PhysicalPath + selectedFile.FileName);
            student.Photo = selectedFile.FileName;
        }
        else if (TempData["Photo"] != null)
        {
            student.Photo = TempData["Photo"].ToString(); // keep old photo
        }
        else
        {
            student.Photo = "Person Logo.png"; // fallback
        }


        student.Status = true;
        dal.UpdateStudent(student);
        return RedirectToAction("DisplayStudents");
    }

    #endregion

    #region Delete 
    public RedirectToRouteResult DeleteStudent(int Sid)
    {
        var Student = dal.GetStudent(Sid, true);
        return RedirectToAction("DisplayStudents");
    }
    #endregion
}

