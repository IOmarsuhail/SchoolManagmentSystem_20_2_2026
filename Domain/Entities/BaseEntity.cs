namespace Pioneersacademy.SMS.Domains.Entities;

public /*sealed*/ class BaseEntity <T>: System.Object //any class in C# implicitly inherits from System.Object, so we can omit it, but it's included here for clarity.
{
    public T Id { get; set; } //T is a generic type parameter that allows the class to be flexible and work with any data type for the Id property. This means that when you create an instance of BaseEntity, you can specify the type of Id you want to use (e.g., int, Guid, string, etc.).
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public int CreatedBy { get; set; }
    public int UpdatedBy { get; set; }
    public int DeletedBy { get; set; }

}
// sealed => a sealed class cannot be inherited by any other class. This is useful when you want to prevent further derivation of a class, ensuring that its behavior remains unchanged and that it cannot be extended or modified through inheritance.
//sealed mean عقيم
