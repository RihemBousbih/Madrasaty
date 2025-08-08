using System;
using MadrasatyBackend.Domain.Constants;

namespace MadrasatyBackend.Infrastructure.Persistence.Seed;

public static class DataGenerator
{
    private static readonly Random r = new Random();

    public static DateTime GenerateRandomDate()
    {
        return new DateTime(r.Next(2000, 2023), r.Next(1, 12), r.Next(1, 28));
    }

    public static DateTime GeneratePastDate(int FromMonthsBack, int ToMonthsBack)
    {
        FromMonthsBack = FromMonthsBack < ToMonthsBack ? FromMonthsBack : 0;
        return DateTime.UtcNow.AddMonths(-1 * r.Next(FromMonthsBack, ToMonthsBack));
    }

    public static DateTime GenerateFutureDate(int FromMonthsBack, int ToMonthsBack)
    {
        return DateTime.UtcNow.AddMonths(r.Next(FromMonthsBack, ToMonthsBack));
    }

    public static string GetRandomPhone()
    {
        return $"({r.Next(1, 9)}{r.Next(1, 9)}{r.Next(1, 9)}) " +
                $"{r.Next(1, 9)}{r.Next(1, 9)}{r.Next(1, 9)}-" +
                $"{r.Next(1, 9)}{r.Next(1, 9)}{r.Next(1, 9)}{r.Next(1, 9)}";
    }

    public static string GetRandomStreet()
    {
        return r.Next(1, 999).ToString() + " " +
               SeedConsts.StreetNames[r.Next(SeedConsts.StreetNames.Length)];
    }

    internal static string GetRandomZipCode()
    {
        return r.Next(1000, 999999).ToString();
    }
}