using DataAccessLayer.Model;
using Microsoft.AspNetCore.Mvc;
using PresentationLayer.Models;

namespace PresentationLayer.Controllers
{
    public class AdminController : Controller
    {
        private readonly IRepository _repo;
        public AdminController(IRepository repo)
        {
            this._repo = repo;
        }
        //1.Admin login page
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        //2. Login logic
        [HttpPost]
        public IActionResult Login(Admin user)
        {
            if (ModelState.IsValid)
            {
                var admin=_repo.ValidateAdminUser(user.EmailId, user.Password);
                if(admin != null)
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.Message = "Invalid Credentials";
                }
            }
            return View(user);
        }
        //3. Disaply all user Details
        public IActionResult Index()
        {
            List<UserDetail> users = _repo.GetUserList();
            List<User> list=new List<User>();
            foreach (UserDetail u in users)
            {
                User vm = new User { 
                    Id= u.Id,
                    FirstName= u.FirstName,
                    LastName= u.LastName,
                    EmailId= u.EmailId,
                    Max_Budget = u.Max_Budget,
                    Phone= u.Phone,
                    Location = u.Location,
                    Property_type =u.Property_type
                };
                list.Add(vm);
            }
            return View(list);
        }
        //4. Edit get
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var user = _repo.GetUser(id);
            if (user == null) return NotFound();
            User vm = new User
            {
                Id = id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                EmailId = user.EmailId,
                Max_Budget = user.Max_Budget,
                Phone = user.Phone,
                Location = user.Location,
                Property_type = user.Property_type
            };
            return View(vm);
        }
        //5. Edit logic
        [HttpPost]
        public IActionResult Edit(User user)
        {
            if (ModelState.IsValid)
            {
                UserDetail updatedUser = new UserDetail {
                    Id = user.Id,
                    FirstName= user.FirstName,
                    LastName= user.LastName,
                    EmailId= user.EmailId,
                    Max_Budget = user.Max_Budget,
                    Phone = user.Phone,
                    Location = user.Location,
                    Property_type=user.Property_type
                };
                if (_repo.EditUserDetail(updatedUser))
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    ModelState.AddModelError("", "Error while updating the user");
                }
            }
            return View(user);
        }
        //6. Create redirect page
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        //7. Create user logic
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(User model)
        {
            if (ModelState.IsValid)
            {
                UserDetail user = new UserDetail {
                    Id = model.Id,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    EmailId= model.EmailId,
                    Max_Budget = model.Max_Budget,
                    Phone = model.Phone,
                    Location = model.Location,
                    Property_type=model.Property_type
                };
                if(_repo.AddUserDetail(user))
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.Message = "Error while adding user";
                }
            }
            return View(model);
        }
        //8. Get user by id
        [HttpGet]
        public IActionResult Details(int id)
        {
            var user = _repo.GetUser(id);
            if (user == null) return NotFound();
            User vm = new User
            {
                Id = id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                EmailId = user.EmailId,
                Max_Budget = user.Max_Budget,
                Phone = user.Phone,
                Location = user.Location,
                Property_type = user.Property_type
            };
            return View(vm);
        }
    }
}
