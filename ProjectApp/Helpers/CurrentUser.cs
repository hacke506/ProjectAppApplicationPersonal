using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectApp.Helpers
{
    public static class CurrentUser
    {
        public static Users User { get; set; }

        public static bool IsAdmin
        {
            get { return User != null && User.RoleID == 1; }
        }

        public static bool IsManager
        {
            get { return User != null && User.RoleID == 2; }
        }

        public static bool IsCandidate
        {
            get { return User != null && User.RoleID == 3; }
        }

        public static void Clear()
        {
            User = null;
        }
    }
}
