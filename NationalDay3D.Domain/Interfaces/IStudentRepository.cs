using NationalDay3D.Domain.Models;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NationalDay3D.Domain.Interfaces
{
    public interface IStudentRepository : IRepository<Student>
    {
        //一些Student独有的接口        
        Student GetByEmail(string email);
    }
}
