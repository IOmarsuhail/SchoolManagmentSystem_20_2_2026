using Pioneersacademy.SMS.Domains.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Pioneersacademy.SMS.Domains.Entities;

public class User : BaseEntity<string>
{
    [Obsolete("the FirstName property is deprecated, please use the FullName property instead.")]
    public string FirstName { get; set; }
    [Obsolete("the LastName property is deprecated, please use the FullName property instead.")]
    public string LastName { get; set; }

    [Required]
    [MaxLength(100)]
    public string FullName => $"{FirstName} {LastName}";

    public string Address { get; set; }
    public string PhoneNumber { get; set; }
    public Country Country { get; set; }//complex object
    public UserTypeEnum UserType { get; set; }
    /*
     1 => Admin
     2 => Teacher
     3 => Student
    */
}


//  inheritance => we have derived and base classes, the derived class inherits the properties and methods of the base class, and can also have its own properties and methods.

//derived class => child class
//base class => parent class