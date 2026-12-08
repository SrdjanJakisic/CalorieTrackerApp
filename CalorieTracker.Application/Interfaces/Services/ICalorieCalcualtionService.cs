using CalorieTracker.Application.DTO.Day;
using CalorieTracker.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CalorieTracker.Application.Interfaces.Services
{
    public interface ICalorieCalcualtionService
    {
        DayTotalsDto CalculateDay(DayEntry day);
    }
}
