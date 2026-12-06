using System;
using UnityEngine.Localization.SmartFormat.Core.Extensions;
using UnityEngine.Localization.SmartFormat.Core.Parsing;

namespace TextHelper
{
	public class ExtendedFormatter : FormatterBase
	{
		public override string[] DefaultNames { get; } = new[] { "extended", "x", "" };

		public ExtendedFormatter()
		{
			Names = DefaultNames;
		}

		public override bool TryEvaluateFormat(IFormattingInfo formattingInfo)
		{
			Format format = formattingInfo.Format;
			object current = formattingInfo.CurrentValue;

			if (format == null)
				return false;

			string[] formats =
				format.RawText.Split(
					':',
					StringSplitOptions.RemoveEmptyEntries
				);

			if (formats.Length == 0)
				return false;

			string result = current.ToString();

			foreach (string format0 in formats)
				result = result.ExtendedFormat(format0);

			formattingInfo.Write(result);

			return true;
		}
	}
}
