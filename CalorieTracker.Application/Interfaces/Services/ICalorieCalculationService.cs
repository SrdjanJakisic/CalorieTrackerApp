using CalorieTracker.Application.DTO.Day;
using CalorieTracker.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace CalorieTracker.Application.Interfaces.Services
{
    public interface ICalorieCalculationService
    {
        DayTotalsDto CalculateDay(DayEntry day);
    }
}
