using System;
using System.Collections.Generic;
using System.Text;

namespace GB.Core.Models
{
    public class Message
    {
        public int Id { get; set; }
        public string MessageString { get; set; }
        public bool IsSeen { get; set; }
        public bool IsArchived { get; set; }
        public bool IsDeleted { get; set; }
        public bool IsSent { get; set; }
        public DateTime DateAdded { get; set; }

        #region TableRelations
        public int SenderId { get; set; }
        public ApplicationUser Sender { get; set; }
        public int RecieverId { get; set; }
        public ApplicationUser Reciever { get; set; }
        #endregion
    }
}
