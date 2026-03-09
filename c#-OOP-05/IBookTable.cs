using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace c__OOP_05
{
    internal interface IBookTable
    {
        bool IsBooked { get; }
        void Book();

        void Cancel();
    }
}
