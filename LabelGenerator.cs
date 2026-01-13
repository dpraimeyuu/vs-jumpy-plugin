using System;
using System.Collections.Generic;

namespace VSJumpyPlugin
{
    /// <summary>
    /// Generates two-letter label combinations for jump targets.
    /// </summary>
    public static class LabelGenerator
    {
        private const string Alphabet = "abcdefghijklmnopqrstuvwxyz";

        /// <summary>
        /// Generates a list of two-letter labels.
        /// </summary>
        /// <param name="count">Number of labels to generate (max 676)</param>
        /// <returns>List of labels in sequence: aa, ab, ac, ..., az, ba, bb, ..., zz</returns>
        public static List<string> GenerateLabels(int count)
        {
            if (count < 0)
            {
                throw new ArgumentException("Count must be non-negative", nameof(count));
            }

            if (count > Alphabet.Length * Alphabet.Length)
            {
                throw new ArgumentException($"Count cannot exceed {Alphabet.Length * Alphabet.Length}", nameof(count));
            }

            var labels = new List<string>(count);

            for (int i = 0; i < count; i++)
            {
                int firstIndex = i / Alphabet.Length;
                int secondIndex = i % Alphabet.Length;

                char firstChar = Alphabet[firstIndex];
                char secondChar = Alphabet[secondIndex];

                labels.Add($"{firstChar}{secondChar}");
            }

            return labels;
        }
    }
}
