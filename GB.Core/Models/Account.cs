using System;
using System.Collections.Generic;
using System.Text;

namespace GB.Core.Models
{
    public class Account
    {
        public int Id { get; set; }
        public bool IsBanned { get; set; }

        #region TableRelations
        public int ApplicationUserId { get; set; }
        public ApplicationUser ApplicationUser { get; set; }
        #endregion
    }
}
