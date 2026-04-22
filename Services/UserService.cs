using MVCProject.Data;
using MVCProject.Models;
using MVCProject.Response;

namespace MVCProject.Services;

public class UserService
{
    private readonly MysqlDbContext _context;
    
    public UserService(MysqlDbContext context)
    {
        _context = context;
    }

    public ServiceResponse<IEnumerable<User>> GetAllUsers()
    {
        var users = _context.users.ToList();
        return new ServiceResponse<IEnumerable<User>>()
        {
            Success = true,
            Data = users

        };
    }

    public ServiceResponse<User> GetUserById(int id)
    {
        var response = _context.users.FirstOrDefault(x => x.Id == id);
        if (response == null)
        {
            return new ServiceResponse<User>()
            {
                Success = false,
                Message = "User not found"
            };
        }
        return new ServiceResponse<User>()
        {
            Success = true,
            Data = response
        };
    }

    public ServiceResponse<User> CreateUser(User user)
    {
        _context.users.Add(user);
        var response = _context.SaveChanges();

        if (response > 0)
        {
            return new ServiceResponse<User>()
            {
                Success = true,
                Data = user,
                Message = "User created"
            };
        }

        return new ServiceResponse<User>()
        {
            Success = false,
            Message = "User creation failed"
        };
    }

    public ServiceResponse<User> UpdateUser(User user)
    {
        var existingUser = _context.users.FirstOrDefault(x => x.Id == user.Id);
        if (existingUser == null)
        {
            return new ServiceResponse<User>()
            {
                Success = false,
                Message = "User not found"
            };
        }
        existingUser.Name = user.Name;
        existingUser.Lastname = user.Lastname;
        existingUser.Age = user.Age;
        var response = _context.SaveChanges();
        if (response > 0)
        {
            return new ServiceResponse<User>()
            {
                Success = true,
                Data = existingUser,
                Message = "User updated"
            };
        }
        return new ServiceResponse<User>()
        {
            Success = false,
            Message = "User update failed"
        };
    }

    public ServiceResponse<User> DeleteUser(int id)
    {
        var user = _context.users.FirstOrDefault(x => x.Id == id);
        if (user == null)
        {
            return new ServiceResponse<User>()
            {
                Success = false,
                Message = "User not found"
            };
        }
        _context.users.Remove(user);
        var response = _context.SaveChanges();
        if (response > 0)
        {
            return new ServiceResponse<User>()
            {
                Success = true,
                Data = user,
                Message = "User deleted"
            };
        }
        return new ServiceResponse<User>()
        {
            Success = false,
            Message = "User deletion failed"
        };
    }
    
}