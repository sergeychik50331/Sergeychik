using Microsoft.AspNetCore.Identity;

namespace Sergeychik.UI.Data
{
    public class ApplicationUser : IdentityUser
    {
        public byte[]? Avatar { get; set; }
    }
}