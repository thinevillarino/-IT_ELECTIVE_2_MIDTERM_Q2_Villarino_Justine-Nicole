using VehicleServiceMonitor.Models;

namespace VehicleServiceMonitor.Repositories
{
    public class UserRepository
    {
        private static List<User> users = new List<User>();
        private static int nextId = 1;

        public void Add(User user)
        {
            user.Id = nextId;
            nextId++;

            users.Add(user);
        }

        public User? GetByUsername(string username)
        {
            return users.FirstOrDefault(u =>
                u.Username.Equals(username,
                StringComparison.OrdinalIgnoreCase));
        }

        public bool UsernameExists(string username)
        {
            return users.Any(u =>
                u.Username.Equals(username,
                StringComparison.OrdinalIgnoreCase));
        }

        public bool EmailExists(string email)
        {
            return users.Any(u =>
                u.Email.Equals(email,
                StringComparison.OrdinalIgnoreCase));
        }
    }
}