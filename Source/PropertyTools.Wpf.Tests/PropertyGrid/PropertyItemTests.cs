// --------------------------------------------------------------------------------------------------------------------
// <copyright file="PropertyItemTests.cs" company="PropertyTools">
//   Copyright (c) 2014 PropertyTools contributors
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

namespace PropertyTools.Wpf.Tests.PropertyGridNamespace
{
    using System.ComponentModel;
    using System.Threading;
    using System.Windows;

    using NUnit.Framework;

    [TestFixture]
    [Apartment(ApartmentState.STA)]
    public class PropertyItemTests
    {
        [TestCase(nameof(TextModel.Text), TextWrapping.Wrap)]
        [TestCase(nameof(TextModel.Number), TextWrapping.NoWrap)]
        [TestCase(nameof(TextModel.NullableNumber), TextWrapping.NoWrap)]
        public void TextWrapping_DefaultValue_DependsOnPropertyType(string propertyName, TextWrapping expected)
        {
            // Act
            var property = CreatePropertyItem(propertyName);

            // Assert
            Assert.That(property.TextWrapping, Is.EqualTo(expected));
        }

        [TestCase(nameof(TextModel.Text), TextWrapping.Wrap)]
        [TestCase(nameof(TextModel.Number), TextWrapping.NoWrap)]
        public void TextWrapping_DefaultValue_IsAppliedToTextBox(string propertyName, TextWrapping expected)
        {
            // Arrange
            var property = CreatePropertyItem(propertyName);
            var factory = new PropertyGridControlFactory();

            // Act
            var control = factory.CreateControl(property, new PropertyControlFactoryOptions());

            // Assert
            Assert.That(control, Is.InstanceOf<TextBoxEx>());
            Assert.That(((TextBoxEx)control).TextWrapping, Is.EqualTo(expected));
        }

        private static PropertyItem CreatePropertyItem(string propertyName)
        {
            var properties = TypeDescriptor.GetProperties(typeof(TextModel));
            return new PropertyItem(properties.Find(propertyName, false), properties);
        }

        private class TextModel
        {
            public string Text { get; set; }

            public double Number { get; set; }

            public double? NullableNumber { get; set; }
        }
    }
}
