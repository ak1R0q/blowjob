using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace blowjob
{
    internal static class CountId
    {
        private static int idid = 0;
        public static int Idid()
        {
            idid += 1;
            return idid;
        }
    }
}
