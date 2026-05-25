// --------------------------------------------------------
// Author: Tim Harvey
// Created: 5/24/26
// 
// Summary: Class to store and handle various text filters.
// --------------------------------------------------------

using System;
using System.Text.RegularExpressions;

public class StringFilters
{
    /// <summary>
    /// Filters out words from a string that contain a vowel in the middle 1-2 letters.
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    public string MiddleVowelFilter(string input)
    {
        string vowels = "aeiouAEIOU";
        
        // Regex search the entire string finding each word regardless of punctuation or spacing.
        input = Regex.Replace(input, @"\b\w+(?:'\w+)?\b", x =>
        {
            foreach (char c in GetMiddleLetters(x.Value))
            {
                // If the 1-2 middle characters are a vowel, then return an empty value.
                if (vowels.Contains(c))
                    return "";
            }

            // Return the original word if conditions were not met.
            return x.Value;
        });

        return input;
    }

    /// <summary>
    /// Filter out words from a string that have less than 3 characters.
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    public string LessThanThreeFilter(string input)
    {
        // Regex search the entire string finding each word regardless of punctuation or spacing.
        input = Regex.Replace(input, @"\b\w+(?:'\w+)?\b", x =>
        {
            //If the word contains lee than 3 characters return an empty value.
            if (x.Value.Length < 3)
                return "";

            // Return the original word if conditions were not met.
            return x.Value;
        });

        return input;
    }

    /// <summary>
    /// Filter out words with upper and lower case 't'.
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    public string CharTFilter(string input)
    {
        // Regex search the entire string finding each word regardless of punctuation or spacing.
        input = Regex.Replace(input, @"\b\w+(?:'\w+)?\b", x =>
        {
            // Efficiently search a word to see if lower or upper case 't' is found and return an empty value.
            if (x.Value.IndexOf('t', StringComparison.OrdinalIgnoreCase) >= 0)
                return "";

            // Return the original word if conditions were not met.
            return x.Value;
        });

        return input;
    }

    /// <summary>
    /// Efficient splitting of a word to get the 1-2 middle characters from a word.
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    public ReadOnlySpan<char> GetMiddleLetters(string input)
    {
        if (string.IsNullOrEmpty(input)) return ReadOnlySpan<char>.Empty;

        int length = input.Length;
        int mid = length / 2;

        return (length % 2 == 0) ? input.AsSpan(mid - 1, 2) : input.AsSpan(mid, 1);
    }

    /// <summary>
    /// Run through all filters and return the final product.
    /// Explenation of order: I'm running the "MiddleVowelFilter last because this is the most advanced filter.
    /// I wanted to run the other filters first to cut down the potential load on a more advanced filter.
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    public string FilterAll(string input)
    {
        input = LessThanThreeFilter(input);
        input = CharTFilter(input);
        input = MiddleVowelFilter(input);

        return input;
    }
}
