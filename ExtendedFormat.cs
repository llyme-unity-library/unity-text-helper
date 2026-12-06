namespace TextHelper
{
	public enum ExtendedFormat
	{
		Default,
		/// <summary>
		/// Uses `Mathf.Abs` if a number.
		/// </summary>
		Abs,
		/// <summary>
		/// 1.0 - [Value]
		/// </summary>
		OneMinus,
		one_minus,
		/// <summary>
		/// [Value] - 1.0
		/// </summary>
		MinusOne,
		minus_one,
		/// <summary>
		/// Shows the number sign when not zero.
		/// Only shows decimals if it has one.
		/// <br/>
		/// +1, -1, 0, +1.1, -0.1
		/// </summary>
		Stat,
		/// <summary>
		/// Shows the number sign when not zero.
		/// Only shows decimals if it has one.
		/// <br/>
		/// +1%, -1%, 0%, +1.1%, -0.1%
		/// </summary>
		StatPercent,
		stat_percent,
		Negate
	}

	public delegate string ExtendedFormatSelector(string format, string text);
}
