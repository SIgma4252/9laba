using System.Collections.Generic;
using System.Data.Entity;
using System.Runtime.Remoting.Contexts;

namespace _9laba.Models
{
    public class StudentContext : DbContext
    {
        public StudentContext()
            : base("StudentConnection")
        {

        }

        public DbSet<Student> Students { get; set; }
    }
}