using CalorieTracker.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace CalorieTracker.Application.DTO.Day
{
    public class DayTotalsDto
    {
        public DateOnly Date { get; set; }
        public DayStatus Status { get; set; }
        public float Calories { get; set; }
        public float Protein { get; set; }
        public float Carbs { get; set; }
        public float Fat { get; set; }
    }
}
