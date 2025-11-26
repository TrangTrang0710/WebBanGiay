using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebBanGiay.Areas.Admin.Models; // Phải có dòng này để nhận UserViewModel
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;
using WebBanGiay.Models;

namespace WebBanGiay.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")] // Chỉ Admin mới vào được
    public class QuanLyUserController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly AppDbContext _context;

        public QuanLyUserController(UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager, AppDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        // 1. DANH SÁCH USER (NÂNG CẤP)
        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users.ToListAsync();
            var userViewModels = new List<UserViewModel>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                // Đếm số đơn hàng của user này
                int orderCount = await _context.DonHangs.CountAsync(d => d.UserId == user.Id);

                userViewModels.Add(new UserViewModel
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    Role = roles.FirstOrDefault() ?? "Khách hàng",
                    IsLocked = await _userManager.IsLockedOutAsync(user),
                    TotalOrders = orderCount // Gán số đơn hàng
                });
            }

            return View(userViewModels);
        }

        // 2. XEM CHI TIẾT USER (MỚI)
        public async Task<IActionResult> Details(string id)
        {
            if (id == null) return NotFound();
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            // Lấy danh sách đơn hàng của người này
            var donHangs = await _context.DonHangs
                .Where(d => d.UserId == id)
                .OrderByDescending(d => d.NgayDat)
                .ToListAsync();

            ViewBag.UserOrders = donHangs; // Truyền danh sách đơn qua View
            return View(user);
        }

        // 3. SỬA USER (GET) - NÂNG CẤP
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null) return NotFound();
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var roles = await _userManager.GetRolesAsync(user);

            var model = new EditUserViewModel
            {
                Id = user.Id,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Role = roles.FirstOrDefault() ?? "Customer",
                IsLocked = await _userManager.IsLockedOutAsync(user)
            };

            return View(model);
        }

        // 4. SỬA USER (POST) - NÂNG CẤP
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditUserViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null) return NotFound();

            // 1. Cập nhật thông tin cơ bản
            user.Email = model.Email;
            user.UserName = model.Email;
            user.PhoneNumber = model.PhoneNumber;

            // 2. Xử lý Khóa/Mở khóa
            if (model.IsLocked)
            {
                await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddYears(100));
            }
            else
            {
                await _userManager.SetLockoutEndDateAsync(user, null);
            }

            // 3. Xử lý Đổi Mật Khẩu (Nếu Admin có nhập)
            if (!string.IsNullOrEmpty(model.NewPassword))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var resultPass = await _userManager.ResetPasswordAsync(user, token, model.NewPassword);

                if (!resultPass.Succeeded)
                {
                    foreach (var error in resultPass.Errors) ModelState.AddModelError("", error.Description);
                    return View(model);
                }
            }

            // 4. Xử lý Đổi Quyền (Role)
            var currentRoles = await _userManager.GetRolesAsync(user);
            string currentRole = currentRoles.FirstOrDefault();

            if (currentRole != model.Role)
            {
                // Xóa quyền cũ
                if (currentRoles.Any()) await _userManager.RemoveFromRolesAsync(user, currentRoles);
                // Thêm quyền mới
                await _userManager.AddToRoleAsync(user, model.Role);
            }

            // Lưu cập nhật User
            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                TempData["Message"] = $"Cập nhật tài khoản {user.Email} thành công!";
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }
        // 2. KHÓA TÀI KHOẢN
        [HttpPost]
        public async Task<IActionResult> LockUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            if (user.UserName == User.Identity.Name)
            {
                TempData["Error"] = "Không thể tự khóa chính mình!";
                return RedirectToAction(nameof(Index));
            }

            // Khóa vĩnh viễn (đến năm 2999)
            await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.UtcNow.AddYears(100));
            TempData["Message"] = $"Đã khóa tài khoản {user.UserName}";

            return RedirectToAction(nameof(Index));
        }


        // 3. MỞ KHÓA
        [HttpPost]
        public async Task<IActionResult> UnlockUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            await _userManager.SetLockoutEndDateAsync(user, null);
            TempData["Message"] = $"Đã mở khóa tài khoản {user.UserName}";

            return RedirectToAction(nameof(Index));
        }

        // 5. XÓA AN TOÀN (NÂNG CẤP)
        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            // Điều kiện 1: Không được xóa chính mình
            if (user.UserName == User.Identity.Name)
            {
                TempData["Error"] = "Không thể tự xóa tài khoản đang đăng nhập!";
                return RedirectToAction(nameof(Index));
            }

            // Điều kiện 2: Không được xóa nếu ĐÃ CÓ ĐƠN HÀNG
            bool hasOrders = await _context.DonHangs.AnyAsync(d => d.UserId == id);
            if (hasOrders)
            {
                TempData["Error"] = "Không thể xóa! Người dùng này đã có lịch sử mua hàng. Hãy dùng chức năng Khóa tài khoản.";
                return RedirectToAction(nameof(Index));
            }

            // Nếu sạch sẽ -> Xóa
            await _userManager.DeleteAsync(user);
            TempData["Message"] = "Đã xóa tài khoản vĩnh viễn.";

            return RedirectToAction(nameof(Index));
        }

        // 5. ĐỔI QUYỀN (SET ADMIN / KHÁCH)
        [HttpPost]
        public async Task<IActionResult> ChangeRole(string id, string newRole)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            // Lấy quyền cũ và xóa đi
            var oldRoles = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, oldRoles);

            // Thêm quyền mới. Lưu ý: DB phải có Role "Admin" hoặc "Customer" rồi
            // Nếu chưa có, bạn phải tạo Role trước.
            try
            {
                await _userManager.AddToRoleAsync(user, newRole);
                TempData["Message"] = $"Cập nhật quyền thành công: {newRole}";
            }
            catch
            {
                TempData["Error"] = $"Lỗi: Role '{newRole}' chưa tồn tại trong Database.";
            }

            return RedirectToAction(nameof(Index));
        }

        // 6. TẠO USER MỚI (GET)
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // 7. TẠO USER MỚI (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateUserViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Tạo user mới
                var user = new IdentityUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber,
                    EmailConfirmed = true // Mặc định xác thực luôn để đăng nhập được ngay
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    // Gán quyền (Role)
                    // Lưu ý: Đảm bảo Role "Admin" và "Customer" đã có trong Database
                    await _userManager.AddToRoleAsync(user, model.Role);

                    TempData["Message"] = $"Tạo tài khoản {model.Email} thành công!";
                    return RedirectToAction(nameof(Index));
                }

                // Nếu lỗi (ví dụ mật khẩu yếu, trùng email...)
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }
            return View(model);
        }
    }
}