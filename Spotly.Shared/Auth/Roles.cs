namespace Spotly.Auth
{
    public static class Roles
    {
        public const string Member = "Member";
        public const string Admin = "Admin";

        public static readonly string[] All = { Member, Admin };
    }

    public static class Policies
    {
        public const string MemberOrAdmin = "MemberOrAdmin";
        public const string AdminOnly = "AdminOnly";
    }
}
