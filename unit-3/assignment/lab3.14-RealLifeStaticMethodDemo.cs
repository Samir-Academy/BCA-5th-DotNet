// using System;

// namespace RealLifeStaticMethodDemo
// {
//     class CurrencyConverter
//     {
//         // Static exchange rates
//         private static readonly double UsdToNprRate = 132.00;
//         private static readonly double InrToNprRate = 1.60;

//         // Static method to convert USD to NPR
//         public static double ConvertUsdToNpr(double amountInUsd)
//         {
//             return amountInUsd * UsdToNprRate;
//         }

//         // Static method to convert INR to NPR
//         public static double ConvertInrToNpr(double amountInInr)
//         {
//             return amountInInr * InrToNprRate;
//         }
//     }

//     // class Program
//     // {
//     //     static void Main(string[] args)
//     //     {
//     //         Console.WriteLine("=== Currency Converter ===\n");

//     //         double usdAmount = 100;
//     //         double inrAmount = 5000;

//     //         double convertedUsd = CurrencyConverter.ConvertUsdToNpr(usdAmount);
//     //         double convertedInr = CurrencyConverter.ConvertInrToNpr(inrAmount);

//     //         Console.WriteLine($"${usdAmount} USD = Rs. {convertedUsd:N2} NPR");
//     //         Console.WriteLine($"₹{inrAmount} INR = Rs. {convertedInr:N2} NPR");

//     //         Console.WriteLine("\nThank you for using Currency Converter!");
//     //     }
//     // }
// }
