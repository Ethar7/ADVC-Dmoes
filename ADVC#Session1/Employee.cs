using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ADVC_Session1
{
    internal class Employee : IEquatable<Employee>, IComparable<Employee>
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Salary { get; set; }


        public Employee(int _id, string _name, decimal _salary)
        {
            Id = _id;
            Name = _name;
            Salary = _salary;
        }

        public override string ToString()
        {
            return $"ID : {Id} | Name : {Name} | Salary : {Salary}";
        }

        // public override bool Equals(object? obj)
        // {
        //     // compare object State [values] with object state values
        #region unsafe way
        //     // Employee? emp = (Employee?)obj; // Explicit casting may throw exception
        //     // if (emp != null)
        //     // {
        //     //     return
        //     //         Id == emp.Id && Name == emp.Name && Salary == emp.Salary;
        //     // }
        //     // else
        //     //     return false;

            #endregion

        #region Safe Way
        //     // 1. IS Operator

        //     //      Return True => Obj is Employee
        //     //      Return False => Obj is not an emp

        //     // emp => Pattern Matching

        //     // if (obj is Employee emp)
        //     // {
        //     //     return Id == emp.Id && Name == emp.Name && Salary == emp.Salary;
        //     // }

        //     // else
        //     // {
        //     //     return false;
        //     // }

        //     // as. Operator
        //     // Employee? emp = obj as Employee;

        //     // if (emp != null)
        //     // {
        //     //     return Id == emp.Id && Name == emp.Name && Salary == emp.Salary;
        //     // }
        //     // else
        //     // {
        //     //     return false;
        //     // }
        #endregion

        // }

        public override int GetHashCode() // Hash set
        {
            return HashCode.Combine(Id, Name, Salary);
        }

        public bool Equals(Employee? emp)
        {
            if (emp != null)
            {
                return Id == emp.Id && Name == emp.Name && Salary == emp.Salary;
            }
            else
            {
                return false;
            }
        }

        public int CompareTo(Employee? emp)
        {
            if (emp is null)
            {
                return -1;
            }
            else
            {
                return this.Salary.CompareTo(emp.Salary);
            }
        }
    }
}