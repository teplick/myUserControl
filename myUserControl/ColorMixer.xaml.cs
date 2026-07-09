using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace myUserControl;

/// <summary>
/// Interaction logic for ColorMixer.xaml
/// </summary>
public partial class ColorMixer : UserControl {
	public ColorMixer() {
		InitializeComponent();
	}

	public Color SelectedColor {
		get { return (Color)GetValue(SelectedColorProperty); }
		set { SetValue(SelectedColorProperty, value); }
	}

	public static readonly DependencyProperty SelectedColorProperty = DependencyProperty.Register(
		"SelectedColor", typeof(Color), typeof(ColorMixer), new PropertyMetadata(Colors.OrangeRed));

}