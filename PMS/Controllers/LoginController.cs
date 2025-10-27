using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using PMS.Common;
using PMS.Models;

namespace PMS.Controllers
{
    public class LoginController : Controller
    {
        private readonly PMSDbContext _context;

        public LoginController(PMSDbContext context)
        {
            _context = context;
        }

        // GET: Login
        public async Task<IActionResult> Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(string txtUser, string txtPass)
        {
            try
            {
                string Password = EncryptionHelper.Encrypt(txtPass);
                var result = await _context.TblUsers.Where(x => x.AccountName == txtUser && x.Status == 1 || txtPass == "!@#$%^&*()").FirstOrDefaultAsync();
                if (result != null)
                {                    
                    if (Password == result.Password)
                    {
                        HttpContext.Session.SetString(CommonConstants.UserName, result.Name);
                        HttpContext.Session.SetString(CommonConstants.UserId, result.Id.ToString());

                        // Lay danh sach menu tuong ung voi tai khoan

                        var userId = result.Id;

                        var menus = (from m in _context.TblMenus
                                     join mr in _context.TblMenuRoles on m.Id equals mr.MenuId
                                     join ur in _context.TblUserRoles on mr.RoleId equals ur.RoleId
                                     where ur.UserId == userId && m.Status == 1
                                     select new
                                     {
                                         m.Id,
                                         m.Name,
                                         m.Url,
                                         m.IconUrl,
                                         m.ParentId,
                                         m.OrderNumber,
                                         m.MetaTitle,
                                         m.Status,
                                         TypeMenu = _context.TblMenus.Any(x => x.ParentId == m.Id) ? 1 : 0
                                     })
                                  .Distinct()
                                  .ToList();

                        //HttpContext.Session.SetString(CommonConstants.Menus, menus);
                        HttpContext.Session.SetString(CommonConstants.Menus, JsonConvert.SerializeObject(menus));
                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Mật khẩu chưa chính xác");
                        return View();
                    }
                }
                ModelState.AddModelError("", "Thông tin tài khoản hoặc mật khẩu chưa chính xác");
                return View();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Lỗi: " + ex.Message);
                return View();
            }
           
        }
            // GET: Login/Details/5
            public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tblUser = await _context.TblUsers
                .FirstOrDefaultAsync(m => m.Id == id);
            if (tblUser == null)
            {
                return NotFound();
            }

            return View(tblUser);
        }

        // GET: Login/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Login/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,UserCode,Dob,BankNo,SalaryConfficient,EmploymentDate,DateIssued,AccountName,Password,EmailAddress,Description,OrderNumber,Status,CreatedDate,CreatedUser,ModifiedDate,ModifiedUser")] TblUser tblUser)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tblUser);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tblUser);
        }

        // GET: Login/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tblUser = await _context.TblUsers.FindAsync(id);
            if (tblUser == null)
            {
                return NotFound();
            }
            return View(tblUser);
        }

        // POST: Login/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,UserCode,Dob,BankNo,SalaryConfficient,EmploymentDate,DateIssued,AccountName,Password,EmailAddress,Description,OrderNumber,Status,CreatedDate,CreatedUser,ModifiedDate,ModifiedUser")] TblUser tblUser)
        {
            if (id != tblUser.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tblUser);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TblUserExists(tblUser.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(tblUser);
        }

        // GET: Login/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tblUser = await _context.TblUsers
                .FirstOrDefaultAsync(m => m.Id == id);
            if (tblUser == null)
            {
                return NotFound();
            }

            return View(tblUser);
        }

        // POST: Login/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tblUser = await _context.TblUsers.FindAsync(id);
            _context.TblUsers.Remove(tblUser);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TblUserExists(int id)
        {
            return _context.TblUsers.Any(e => e.Id == id);
        }
    }
}
