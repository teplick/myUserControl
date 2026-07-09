using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace myUserControl;

public class ColorToByteConverter : IValueConverter {

	private static Color oldColor = new Color();

	//public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) {
	//	if (value is Color color && parameter is string parameterValue) {
	//		oldColor = color;
	//		return parameterValue switch {  //changed to c#14
	//			"r" => color.R,
	//			"g" => color.G,
	//			"b" => color.B,
	//			_ => color.A,
	//		};
	//	}

	//	return value;
	//}
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture) {
		if (value is Color color && parameter is string parameterValue) {
			oldColor = color;

			switch (parameterValue) {
				case "r":
					return color.R;

				case "g":
					return color.G;

				case "b":
					return color.B;

				default:
					return color.A;
			}
		}

		return value;
	}
	//public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) {
	//	var color = oldColor;
	//	var colorValue = System.Convert.ToByte(value);

	//	if (value is string parameterValue) {
	//		return parameterValue switch //changed to c#14
	//		{
	//			"r" => color.R = (byte)colorValue,
	//			"g" => color.G = (byte)colorValue,
	//			"b" => color.B = (byte)colorValue,
	//			_ => color.A = (byte)colorValue
	//		};

	//	}
	//	oldColor = color;
	//	return color;
	//}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) {
		var color = oldColor;
		var colorValue = System.Convert.ToByte(value);

		if (parameter is string parameterValue) {
			switch (parameterValue) {
				case "r":
					color.R = (byte)colorValue;
					break;

				case "g":
					color.G = (byte)colorValue;
					break;

				case "b":
					color.B = (byte)colorValue;
					break;

				default:
					color.A = (byte)colorValue;
					break;
			}
		}

		oldColor = color;
		return color;
	}
}