namespace StudentManagementWinForms
{
    public static class UserSession
    {
        public static long UserId { get; private set; }

        public static string Username { get; private set; } = string.Empty;

        public static string Role { get; private set; } = string.Empty;

        public static long? LecturerId { get; private set; }

        public static long? StudentId { get; private set; }

        public static bool IsAuthenticated =>
            UserId > 0 &&
            !string.IsNullOrWhiteSpace(Username);

        public static void Start(
            long userId,
            string username,
            string role,
            long? lecturerId = null,
            long? studentId = null)
        {
            UserId = userId;
            Username = username;
            Role = role;
            LecturerId = lecturerId;
            StudentId = studentId;
        }

        public static void End()
        {
            UserId = 0;
            Username = string.Empty;
            Role = string.Empty;
            LecturerId = null;
            StudentId = null;
        }
    }
}