using gymmanagement.DAL.Date.Models.Eunms;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gymmanagement.DAL.Date.Models
{
    public abstract class GymUser : Base_Entity
    {
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public DateOnly DateofBirth { get; set; } 
        public Adress Adress { get; set; } 

        public Gender Gender { get; set; } 
    }
    [Owned]// on table
    public class Adress
    { 
        public int BuildingNumber { get; set; } 
        public string  City { get; set; } 
        public string Street { get; set; } 




    }
}
