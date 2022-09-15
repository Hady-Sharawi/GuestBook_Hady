using System;
using System.Collections.Generic;
using System.Text;

namespace GB.Core.Domain
{
    public class Message
    {
        public int Id { get; set; }
        public string MessageString { get; set; }
        public bool IsSeen { get; set; }
        public DateTime DateAdded { get; set; }

        #region TableRelations
        public int ApplicationUserId { get; set; }
        public ApplicationUser ApplicationUser{ get; set; }
        #endregion
    }
}
