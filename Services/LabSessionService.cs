using studing.Model.Labs;

namespace studing.Services
{
    public class LabSessionService : ILabSessionService
    {
        private readonly Dictionary<string, object> _storage = new();

        private static string GetKey(int userId, int labNumber) => $"{userId}_{labNumber}";

        public LabSession<T>? Get<T>(int userId, int labNumber)
        {
            if (_storage.TryGetValue(GetKey(userId, labNumber), out var value) &&
                value is LabSession<T> typed)
            {
                return typed;
            }

            return null;
        }

        public void Save<T>(LabSession<T> session)
        {
            _storage[GetKey(session.UserId, session.LabNumber)] = session;
        }

        public void Clear(int userId, int labNumber)
        {
            _storage.Remove(GetKey(userId, labNumber));
        }
    }
}