using System;
using System.Collections.Generic;
using System.Text;

namespace GB.Core.Models
{
    public class ApplicationUser
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public DateTime DateAdded { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsBlocked { get; set; }
        public bool IsBanned { get; set; }

        #region TableRelations
        public Account Account { get; set; }
        public virtual ICollection<Message> MessagesSent { get; set; }
        public virtual ICollection<Message> MessagesRecieved { get; set; }
        #endregion
    }
}
