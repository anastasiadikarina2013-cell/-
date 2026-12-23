using System;
using System.Collections.Generic;
using System.Text;

namespace Лабораторные_по_ОТП.Enums
{
    [Flags]
    public enum WorkShift
    {
        None = 0,
        Day = 1,
        Night = 2,
        Weekend = 4,
        All = Day | Night | Weekend
    }
}
