using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GB.Core.Domain;
using Microsoft.AspNetCore.Identity;

namespace GB.Infrastructure.Identity
{
    public partial class ExtendedUser : IdentityUser
    {
        public int ApplicationUserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }
    }
}
