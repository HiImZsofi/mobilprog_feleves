using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QT55EQ_feleves.Models
{
    public class ReplyRecord
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public int ThreadId { get; set; }
        public string ReplyText { get; set; }
        public DateTime Timestamp { get; set; }
        public string UserName { get; set; }
        public string ImagePath { get; set; }
    }
}
