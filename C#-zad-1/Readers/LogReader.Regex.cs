using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace C__zad_1
{
    internal sealed partial class LogReader
    {
        public const int RegexLineLimit = 4 * 1024 * 1024;

        private IEnumerable<SearchHit> FindRegex(
            SearchLine source, Regex pattern, string text, long column)
        {
            if (text == null || column > text.Length || token.IsCancellationRequested)
            {
                yield break;
            }
            // \G zależy od końca poprzedniego dopasowania, również na granicy stron.
            int start = column > 0 && pattern.ToString().Contains(@"\G") ? 0 : (int)column;
            for (Match match = pattern.Match(text, start); match.Success; match = match.NextMatch())
            {
                if (token.IsCancellationRequested)
                {
                    yield break;
                }
                if (match.Index < column)
                {
                    continue;
                }
                int length = Math.Min(match.Length, LineFragment.Size);
                if (length > 0 && length < match.Length && char.IsHighSurrogate(text[match.Index + length - 1]))
                {
                    length--;
                }
                string context = text.Length <= LineFragment.Size ? text
                    : MatchContext(text, match.Index, 0, ContextSize(length), true);
                string selected = text.Substring(match.Index, length).Replace('\0', '␀');
                yield return new SearchHit(source, match.Index, context, selected);
            }
        }
    }
}
