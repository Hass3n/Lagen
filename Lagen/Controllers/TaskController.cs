using Lagen.DAL.Data;
using Lagen.DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lagen.Controllers
{
    public class TaskController : Controller
    {

        private readonly AppDbContext appDbContext;

        public TaskController(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }

        public IActionResult Index()
        {
           
            return View();
        }


        public IActionResult Create()
        {

            ViewBag.Users = appDbContext.Employees.ToList();

            return View();
        }


        [HttpPost]
        public IActionResult Create(Tasks task ,int[] assignedUsers)
        {

            task.Status = "New";
            appDbContext.Add(task);
            appDbContext.SaveChanges();

            foreach (var userId in assignedUsers)
            {
                appDbContext.TaskAssignments.Add(new TaskAssignment
                {
                    TaskId = task.Id,
                    AssignedToId=userId,
                    Progress=0,
                    DateAssigned=DateTime.Now,


                });


                
            }

            appDbContext.SaveChanges();

            TempData["Message"] = "تم انشاء المهمة";

            return RedirectToAction("Index");

        }
    }
}
