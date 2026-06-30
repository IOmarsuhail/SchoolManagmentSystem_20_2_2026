namespace Pioneersacademy.SMS.Domains.DTOs.User
{
    public class AddUserRequest // we are using the DTOs  (Data Transfer Objects) to make a light request object that contains
                                // only the necessary properties for adding a user,
                                // and we will use this object in the service layer to map it to the User entity,
                                // this is called
                                // //*************************    separation of concerns,    *********************************//
                                // it helps to keep the code clean and maintainable,
                                // and it also helps to avoid exposing the internal details of the User entity to the outside world,
                                // which is a good practice in software development.
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public Country Country { get; set; }//complex object
        public UserTypeEnum UserType { get; set; }
    }
}
