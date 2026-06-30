using Pioneersacademy.SMS.Domains.DTOs.User;
using Pioneersacademy.SMS.Domains.Entities;
using Pioneersacademy.SMS.Domains.Enums;
using Pioneersacademy.SMS.Services;
using System.Runtime.Intrinsics.Arm;
using System.IO;
using System.Text.RegularExpressions;
//using Pioneersacademy.SMS.Services;


//when we create a namespace must named it like this company name + project name + folder name if exist,



namespace Pioneersacademy.SMS.UI;

internal class Program
{
    static void Main(string[] args)
    {
        try
        {
            //var user = new User();
            var user = new AddUserRequest();
            var userService = new UserService();

            user.FirstName = "";
            user.LastName = "altoom";
            user.Address = "Amman";
            user.PhoneNumber = "0799999999";
            user.Country = new Country { Name = "Jordan" };
            user.UserType = UserTypeEnum.Student;
            userService.Add(user);

            userService.PrintAll();
        } catch(Exception ex)
        {
            Console.WriteLine(ex.Message); ;
        }



        #region regular expression
        ///^(\+\d{1,2}\s?)?\(?\d{3}\)?[\s.-]?\d{3}[\s.-]?\d{4}$/
        /// Regex rejexName = new Regex(Pattern

        var pattern = @"^[a-zA-Z]{2,}(?:\s[a-zA-Z]{2,})+$";



        Regex rgName = new Regex(pattern);
        Console.WriteLine(rgName.IsMatch("Omar Altoom"));



        Regex regex = new Regex(@"^(\+\d{1,2}\s?)?\(?\d{3}\)?[\s.-]?\d{3}[\s.-]?\d{4}$");
        Console.WriteLine(regex.IsMatch("0799999999"));



        var emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        if(Regex.IsMatch("omar.altoom@example.com", emailPattern))
        {
            Console.WriteLine("Valid email address.");
        } else
        {
            Console.WriteLine("Invalid email address.");
        }

        #endregion


        Console.WriteLine("***********************************************************************");

        #region exception handling 

        try
        {
            //try execute some code that may throw an exception
            int x = 10;
            int y = 0;
            //int z = x / y; // this will throw a DivideByZeroException
        }
        catch (Exception ex)
        {
            //Console.WriteLine(ex);
            Console.WriteLine(ex.Message);// this will re-throw the exception to the caller
        }
        finally
        {
            //allways executed
        }
        #endregion



        #region IO Library

            string path = @"C:\Users\Omar Altoom\OneDrive\Desktop\omar_IO_try\test.txt";
        try
        {
            if (!System.IO.File.Exists(path))
            {
                System.IO.File.Create(path).Close();
            }
            //System.IO.File.WriteAllText(path, "Hello, this is a test file created using C#.");

            System.IO.File.AppendAllText(path, "Hello, this is a test file created using C#.");

            Console.WriteLine(System.IO.File.ReadAllText(path));


            FileInfo fileInfo = new FileInfo(path);
            Directory.CreateDirectory(@"C:\Users\Omar Altoom\OneDrive\Desktop\omar_IO_try\\osama\");// this will create a new directory (Folder)
                                                                                                    // named "osama" in the specified path

            Console.WriteLine(Directory.EnumerateDirectories(@"C:\Users\Omar Altoom\OneDrive\Desktop\omar_IO_try\\osama\"));

            Console.WriteLine(fileInfo.Extension);

        }
        catch (Exception ex) 
        {
            Console.WriteLine("there is an error occurred in IO operations.");
        } finally
        {
            
        }


        #region StreamReader and StreamWriter


        #region the first way for closing the stream is to use the "using" statement which will automatically close the stream after the block of code is executed.
            using (StreamWriter swU = new StreamWriter(@"C:\Users\Omar Altoom\OneDrive\Desktop\omar_IO_try\streamwriter.txt", true))
            {
                swU.Write("Hello, this is a test message.");
            }
        #endregion
        StreamWriter sw = new StreamWriter(@"C:\Users\Omar Altoom\OneDrive\Desktop\omar_IO_try\streamwriter.txt", true);
        try
        {
            sw.Write("Hello, this is a test message.");
            sw.Flush();
        }
        catch
        {
            throw;
        } finally
        {
            sw.Close();
        }

        #endregion
        #endregion


    }
}
