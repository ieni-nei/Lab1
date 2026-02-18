using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1
{
    public static class TextAnalysisService
    {
        public struct WordLengthResult
        {
            public int shortestLength;
            public int longestLength;
        }

        public static WordLengthResult analyzeText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new Exception("Текст не має бути порожнім.");

            // відділити пробіли та знаки пунктуації
            string[] words = text.Split(
                new char[] { ' ', ',', '.', ';', ':', '!', '?', '\t', '\n' },
                StringSplitOptions.RemoveEmptyEntries
            );

            if (words.Length == 0)
                throw new Exception("Відповідних слів не знайдено.");

            int minLength = words[0].Length;
            int maxLength = words[0].Length;

            foreach (string word in words)
            {
                int length = word.Length;

                if (length < minLength)
                    minLength = length;

                if (length > maxLength)
                    maxLength = length;
            }

            WordLengthResult result;
            result.shortestLength = minLength;
            result.longestLength = maxLength;

            return result;
        }
    }
}

