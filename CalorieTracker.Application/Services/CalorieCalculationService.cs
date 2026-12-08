using CalorieTracker.Application.DTO.Day;
using CalorieTracker.Application.Interfaces.Services;
using CalorieTracker.Domain.Calculations;
using CalorieTracker.Domain.Entities;
using CalorieTracker.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace CalorieTracker.Application.Services
{
    public class CalorieCalculationService : ICalorieCalcualtionService
    {
        public DayTotalsDto CalculateDay(DayEntry day)
        {
            var total = new NutritionValues();

            foreach(var entry in day.Entries)
            {
                if (entry.FoodItem == null) continue;
                total = total.Add(NutritionCalculator.ForItem(entry.Quantity, entry.FoodItem));
            }

            return new DayTotalsDto
            {
                Date = day.Date,
                Status = ResolveStatus(day),
                Calories = total.Calories,
                Protein = total.Protein,
                Carbs = total.Carbs,
                Fat = total.Fat
            };
        }

        private static DayStatus ResolveStatus(DayEntry day)
        {
            if (day.Entries.Count > 0) return DayStatus.Logged;
            return day.IsFasting ? DayStatus.Fasting : DayStatus.Untracked;
        }
    }
}
