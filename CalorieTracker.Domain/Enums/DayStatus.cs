using System;
using System.Collections.Generic;
using System.Text;

namespace CalorieTracker.Domain.Enums
{
    public enum DayStatus
    {
        Untracked = 0, //ако нема ништа унето
        Logged = 1, //ако је бар нешто унето 
        Fasting = 2 //ако је стиснуто да је фастинг онда свесно даје нулу
    }
}
