using Lagen.DAL.Data;
using Lagen.DAL.Models;
using Lagen.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lagen.Controllers
{
    public class CommitteesController : Controller  
    {

        private readonly AppDbContext dbContext;

        public CommitteesController(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }


        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Create()
        {
            ViewBag.Roles = dbContext.Roles.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
         public IActionResult Create(Committee committe, List<CommitteeParticipant> participants, List<IFormFile> files)
{

    // أولًا: حفظ بيانات اللجنة
    dbContext.committees.Add(committe);
    dbContext.SaveChanges(); // لتوليد CommitteeId

    // ثانيًا: حفظ المشاركين
    foreach (var p in participants)
    {
        bool exists = dbContext.committeeParticipants
            .Any(cp => cp.CommitteeId == committe.CommitteeId && cp.EmployeeId == p.EmployeeId);

        if (!exists)
        {
            dbContext.committeeParticipants.Add(new CommitteeParticipant
            {
                CommitteeId = committe.CommitteeId,
                EmployeeId = p.EmployeeId,
                RoleId = p.RoleId
            });
        }
    }

    dbContext.SaveChanges();

    // ثالثًا: حفظ الملفات
    if (files != null && files.Count > 0)
    {
        string uploadDir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads/committees");
        if (!Directory.Exists(uploadDir))
                Directory.CreateDirectory(uploadDir);

        foreach (var file in files)
        {
            if (file.Length > 0)
            {
                string uniqueName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
                string fullPath = Path.Combine(uploadDir, uniqueName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    file.CopyTo(stream);
                }

                // إضافة السجل في قاعدة البيانات
                var committeeFile = new CommitteeFile
                {
                    CommitteeId = committe.CommitteeId,
                    FileName = file.FileName,
                    FilePath = $"/uploads/committees/{uniqueName}",
                    UploadDate = DateTime.Now
                };

                dbContext.CommitteeFiles.Add(committeeFile);
            }
        }

        dbContext.SaveChanges();
    }

    TempData["sucess"] = "تم إنشاء اللجنة ورفع الملفات بنجاح ✅";
    return RedirectToAction("Index");
}

        [HttpGet] 
        public JsonResult SearchEmployee(string Name)
        {

            var employee = dbContext.Employees.Where(e => e.fullName.Contains(Name))
                .Select(e => new { e.EmployeeId, e.fullName, e.jobtitle }).ToList();


            return Json(employee);
                 

        }



        /// pagnation for get Employee

        [HttpGet]
        public JsonResult GetPaged(int page=1,int pagesize=3)
        {

            int Totalcount = dbContext.Employees.Count();

            int totalpages = (int) Math.Ceiling(Totalcount /(double) pagesize);

            var data = dbContext.Employees.Skip((page - 1) * pagesize).Take(pagesize).ToList();

            return Json(new { data, page, totalpages });

        }
    }
}
