using System;

namespace AuthLab.API.Models;
public class Role
{
    public int Id { get; set; }
    public string Name { get; set; }  // Admin, User, Manager
}