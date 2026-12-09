using CalorieTracker.Application.Services;
using CalorieTracker.Domain.Entities;
using CalorieTracker.Domain.Enums;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Text;

namespace CalorieTracker.Tests.Services
{
    public class CalorieCalculationServiceTests
    {
        private readonly CalorieCalculationService _service = new();
        private static FoodItem Food(float calories, float protein = 0, float carbs = 0, float fat = 0)
            => new FoodItem 
            { 
                Calories = calories, 
                Protein = protein, 
                Carbs = carbs,
                Fat = fat 
            };
        private static DayEntry Day(bool fasting = false, params FoodLogEntry[] entries)
            => new DayEntry
            {
                Date = new DateOnly(2026, 11, 12),
                IsFasting = fasting,
                Entries = entries.ToList()
            };

        [Fact]
        public void CalculateDay_NoEntries_IsUntrackedWithZero()
        {
            var result = _service.CalculateDay(Day());

            result.Status.Should().Be(Domain.Enums.DayStatus.Untracked);
            result.Calories.Should().Be(0);
        }

        [Fact]
        public void CalculateDay_TwoEntries_SumsAllMacros()
        {
            var day = Day(entries: new[]
            {
                new FoodLogEntry { Quantity = 200, FoodItem = Food(165, protein: 31, fat: 3.6f) },
                new FoodLogEntry { Quantity = 150, FoodItem = Food(130, carbs: 28) }
            });

            var result = _service.CalculateDay(day);

            result.Status.Should().Be(DayStatus.Logged);
            result.Calories.Should().BeApproximately(525f, 0.01f);
            result.Protein.Should().BeApproximately(62f, 0.01f);
            result.Carbs.Should().BeApproximately(42f, 0.01f);
            result.Fat.Should().BeApproximately(7.2f, 0.01f);
        }

        [Fact]
        public void CalucalteDay_SameFoodTwice_CountsBothEntries()
        {
            var rice = Food(130);
            var day = Day(entries: new[]
            {
                new FoodLogEntry { Quantity = 100, FoodItem = rice },
                new FoodLogEntry { Quantity = 100, FoodItem = rice }
            });

            _service.CalculateDay(day).Calories.Should().BeApproximately(260f, 0.01f);
        }

        [Fact]
        public void CalculateDay_FastingWithoutEntries_IsFasting()
        {
            var result = _service.CalculateDay(Day(fasting: true));

            result.Status.Should().Be(DayStatus.Fasting);
            result.Calories.Should().Be(0);
        }

        [Fact]
        public void CalculateDay_FastingFlagButHasEntries_IsLogged()
        {
            var day = Day(fasting: true,
                new FoodLogEntry { Quantity = 100, FoodItem = Food(100) });

            _service.CalculateDay(day).Status.Should().Be(DayStatus.Logged);
        }

        [Fact]
        public void CalculateDay_EntryWithoutFoodItem_IsSkippedNotThrown()
        {
            var day = Day(entries: new[]
            {
                new FoodLogEntry { Quantity = 100, FoodItem = null },
                new FoodLogEntry { Quantity = 100, FoodItem = Food(100) }
            });
        }
    }
}
