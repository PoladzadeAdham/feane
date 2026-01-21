using feane.Context;
using feane.Models;
using feane.ViewModel.UserViewModel;
using Microsoft.AspNetCore.Identity;

namespace feane.Helpers
{
    public class DbContextInitializer
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly UserVm _userVm;

        public DbContextInitializer(UserManager<AppUser> userManager, IConfiguration configuration, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _configuration = configuration;
            _roleManager = roleManager;
            _userVm = _configuration.GetSection("UserSetting").Get<UserVm>() ?? new();
        }

        public async Task Initialize()
        {
            await _roleManager.CreateAsync(new IdentityRole
            {
                Name = "Admin"
            });

            await _roleManager.CreateAsync(new IdentityRole
            {
                Name = "Member"
            });

            AppUser admin = new()
            {
                Email = _userVm.Email,
                UserName = _userVm.UserName,
            };

            var result = await _userManager.CreateAsync(admin, _userVm.Password);

            if (!result.Succeeded)
            {
                await _userManager.AddToRoleAsync(admin, "Admin");
            }


        }


    }
}
