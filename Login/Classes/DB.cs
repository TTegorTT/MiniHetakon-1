using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Login.Models;

namespace Login.Classes
{
    internal static class DB
    {
        public static UsersEntities context = new UsersEntities();
    }
}
