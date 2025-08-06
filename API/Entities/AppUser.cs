using System;

namespace API.Entities;

public class AppUser
{
  public required string Id { get; set; } = Guid.NewGuid().ToString();

  public required string DispayName { get; set; }

  public required string Email { get; set; }

}
