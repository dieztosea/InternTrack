namespace InternTrack.Models
{
    public static class Roles
    {
        public const string Student = "Student";
        public const string Coordinator = "Coordinator";
        public const string Supervisor = "Supervisor";
        public const string Administrator = "Administrator";

        // Used in [Authorize(Roles = ...)]
        public const string Staff = "Coordinator,Administrator";
        public const string StudentOrStaff = "Student,Coordinator,Administrator";
        public const string AllRoles = "Student,Coordinator,Supervisor,Administrator";

        public static readonly string[] All =
            { Student, Coordinator, Supervisor, Administrator };
    }

    public static class RequirementTypes
    {
        public static readonly string[] All =
            { "Resume", "Waiver", "Medical Certificate" };
    }
}
