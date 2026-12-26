namespace BonusPlus.Common.Constants
{
    // Имената на ролите, както се пазят в таблицата AspNetRoles.
    public static class RoleNames
    {
        public const string Administrator = "Администратор";
        public const string Manager = "Мениджър";
        public const string Employee = "Служител";

        // За екрани, които са общи за администратора и мениджъра.
        public const string AdministratorOrManager = Administrator + "," + Manager;

        public static readonly string[] All = { Administrator, Manager, Employee };

        // Коя пчела от илюстрациите показва ролята (файловете са в wwwroot/img).
        public static string GetBee(string role) => role switch
        {
            Administrator => "queen-bee",
            Manager => "bee-manager",
            _ => "bee-worker"
        };
    }
}
