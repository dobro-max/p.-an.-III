using SilvaCinegetica.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SilvaCinegetica.Helpers
{
    internal class AuthHelper
    {
        public static bool HasPermission(Utilizator user, string requiredPermission)
        {
            if (user.Rol == "Administrator")
                return true;

            if (user.Rol == "Manager")
                return requiredPermission != "ManageUsers";

            var permissions = GetRolePermissions(user.Rol);
            return permissions.Contains(requiredPermission);
        }

        private static List<string> GetRolePermissions(string role)
        {
            var permissions = new Dictionary<string, List<string>>
            {
                ["Angajat"] = new List<string> { "ViewOwnData", "ViewReports" },
                ["Guest"] = new List<string> { "ViewPublicData" }
            };

            return permissions.TryGetValue(role, out var rolePermissions)
                ? rolePermissions
                : new List<string>();
        }
    }
}
