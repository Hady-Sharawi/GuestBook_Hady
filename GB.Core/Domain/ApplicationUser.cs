using System;
using System.Collections.Generic;
using System.Text;

namespace GB.Core.Domain
{
    public class ApplicationUser
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public DateTime DateAdded { get; set; }
        public bool IsDeleted{ get; set; }

        #region TableRelations
        public virtual ICollection<Message> Messages { get; set; }
        #endregion
    }
}
