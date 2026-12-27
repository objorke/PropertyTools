// --------------------------------------------------------------------------------------------------------------------
// <copyright file="PropertyGridControlFactoryTests.cs" company="PropertyTools">
//   Copyright (c) 2014 PropertyTools contributors
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

namespace PropertyTools.Wpf.Tests.PropertyGridNamespace
{
    using System.ComponentModel;
    using System.Globalization;
    using System.Threading;
    using System.Windows;
    using System.Windows.Controls;
    using System.Windows.Controls.Primitives;
    using System.Windows.Threading;

    using NUnit.Framework;

    using PropertyTools.DataAnnotations;

    [TestFixture]
    [Apartment(ApartmentState.STA)]
    public class PropertyGridControlFactoryTests
    {
        [Test]
        public void CreateDefaultControl_AutoUpdateFloatingPointProperty_AllowsEnteringDecimalSeparator()
        {
            // Arrange
            var originalCulture = Thread.CurrentThread.CurrentCulture;
            Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;
            var model = new FloatingPointModel();
            var propertyDescriptor = TypeDescriptor.GetProperties(model).Find(nameof(FloatingPointModel.Value), false);
            var property = new PropertyItem(propertyDescriptor, TypeDescriptor.GetProperties(model))
            {
                AutoUpdateText = true
            };
            var factory = new TestablePropertyGridControlFactory();

            try
            {
                // Act
                var control = (TextBoxEx)factory.CreateDefaultControlForTesting(property);
                control.DataContext = model;
                control.Text = "1";
                control.Text = "1.";
                var valueAfterDecimalSeparator = model.Value;
                control.Text = "1.5";

                // Assert
                Assert.That(valueAfterDecimalSeparator, Is.EqualTo(1d));
                Assert.That(control.Text, Is.EqualTo("1.5"));
                Assert.That(model.Value, Is.EqualTo(1.5d));
            }
            finally
            {
                Thread.CurrentThread.CurrentCulture = originalCulture;
            }
        }

        [TestCase(SelectorStyle.ComboBox)]
        [TestCase(SelectorStyle.ListBox)]
        public void CreateEnumControl_ValuesWithDescriptions_DisplaysDescriptions(SelectorStyle selectorStyle)
        {
            // Arrange
            var property = CreateEnumProperty(nameof(EnumModel.Described), selectorStyle);
            var factory = new TestablePropertyGridControlFactory();

            // Act
            var control = (Selector)factory.CreateEnumControlForTesting(property);

            // Assert
            Assert.That(control.ItemTemplate, Is.Not.Null);
            Assert.That(GetDisplayedText(control, DescribedEnum.First), Is.EqualTo("The first"));
            Assert.That(GetDisplayedText(control, DescribedEnum.Second), Is.EqualTo("Second"));
        }

        [TestCase(SelectorStyle.ComboBox)]
        [TestCase(SelectorStyle.ListBox)]
        public void CreateEnumControl_NullableEnumWithDescriptions_IncludesNullAndDisplaysDescriptions(SelectorStyle selectorStyle)
        {
            // Arrange
            var property = CreateEnumProperty(nameof(EnumModel.NullableDescribed), selectorStyle);
            var factory = new TestablePropertyGridControlFactory();

            // Act
            var control = (Selector)factory.CreateEnumControlForTesting(property);

            // Assert
            Assert.That(control.Items.Contains(null), Is.True);
            Assert.That(GetDisplayedText(control, DescribedEnum.First), Is.EqualTo("The first"));
        }

        [TestCase(SelectorStyle.ComboBox)]
        [TestCase(SelectorStyle.ListBox)]
        public void CreateEnumControl_ValuesWithoutDescriptions_KeepsDefaultPresentation(SelectorStyle selectorStyle)
        {
            // Arrange
            var property = CreateEnumProperty(nameof(EnumModel.Plain), selectorStyle);
            var factory = new TestablePropertyGridControlFactory();

            // Act
            var control = (Selector)factory.CreateEnumControlForTesting(property);

            // Assert
            Assert.That(control.ItemTemplate, Is.Null);
        }

        [TestCase(SelectorStyle.ComboBox)]
        [TestCase(SelectorStyle.ListBox)]
        public void CreateEnumControl_SelectItem_UpdatesPropertyWithEnumValue(SelectorStyle selectorStyle)
        {
            // Arrange
            var model = new EnumModel();
            var property = CreateEnumProperty(nameof(EnumModel.Described), selectorStyle);
            var factory = new TestablePropertyGridControlFactory();
            var control = (Selector)factory.CreateEnumControlForTesting(property);
            control.DataContext = model;
            ProcessPendingBindings();

            // Act
            control.SelectedItem = DescribedEnum.Second;

            // Assert
            Assert.That(model.Described, Is.EqualTo(DescribedEnum.Second));
        }

        private static PropertyItem CreateEnumProperty(string propertyName, SelectorStyle selectorStyle)
        {
            var properties = TypeDescriptor.GetProperties(typeof(EnumModel));
            return new PropertyItem(properties.Find(propertyName, false), properties) { SelectorStyle = selectorStyle };
        }

        private static string GetDisplayedText(ItemsControl control, object item)
        {
            // The template is normally sealed when it is applied to an item container.
            control.ItemTemplate.Seal();
            var textBlock = (TextBlock)control.ItemTemplate.LoadContent();
            textBlock.DataContext = item;
            ProcessPendingBindings();
            return textBlock.Text;
        }

        /// <summary>
        /// Runs the pending dispatcher operations, since bindings created without a data context are activated by the dispatcher.
        /// </summary>
        private static void ProcessPendingBindings()
        {
            Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.Background);
        }

        private class TestablePropertyGridControlFactory : PropertyGridControlFactory
        {
            public FrameworkElement CreateDefaultControlForTesting(PropertyItem property)
            {
                return this.CreateDefaultControl(property);
            }

            public FrameworkElement CreateEnumControlForTesting(PropertyItem property)
            {
                return this.CreateEnumControl(property, new PropertyControlFactoryOptions());
            }
        }

        private enum DescribedEnum
        {
            [System.ComponentModel.Description("The first")]
            First,

            Second
        }

        private enum PlainEnum
        {
            First,

            Second
        }

        private class EnumModel
        {
            public DescribedEnum Described { get; set; }

            public DescribedEnum? NullableDescribed { get; set; }

            public PlainEnum Plain { get; set; }
        }

        private class FloatingPointModel
        {
            public double Value { get; set; }
        }
    }
}
