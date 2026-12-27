// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ListListOperatorTests.cs" company="PropertyTools">
//   Copyright (c) 2014 PropertyTools contributors
// </copyright>
// --------------------------------------------------------------------------------------------------------------------

namespace PropertyTools.Wpf.Tests
{
    using System.Collections.Generic;

    using NUnit.Framework;

    using PropertyTools.Wpf;

    [TestFixture]
    [Apartment(System.Threading.ApartmentState.STA)]
    public class ListListOperatorTests
    {
        [TestCase(true)]
        [TestCase(false)]
        public void CanInsertColumns_ListOfLists_ReturnsOwnerCanInsert(bool canInsert)
        {
            // Arrange
            var dataGrid = CreateDataGrid();
            dataGrid.CanInsert = canInsert;

            // Act
            var result = dataGrid.Operator.CanInsertColumns();

            // Assert
            Assert.That(dataGrid.Operator, Is.InstanceOf<ListListOperator>());
            Assert.That(result, Is.EqualTo(canInsert));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void CanDeleteColumns_ListOfLists_ReturnsOwnerCanDelete(bool canDelete)
        {
            // Arrange
            var dataGrid = CreateDataGrid();
            dataGrid.CanDelete = canDelete;

            // Act
            var result = dataGrid.Operator.CanDeleteColumns();

            // Assert
            Assert.That(dataGrid.Operator, Is.InstanceOf<ListListOperator>());
            Assert.That(result, Is.EqualTo(canDelete));
        }

        private static DataGrid CreateDataGrid()
        {
            return new DataGrid
            {
                ItemsSource = new List<List<int>>
                {
                    new List<int> { 1, 2, 3 },
                    new List<int> { 4, 5, 6 }
                }
            };
        }
    }
}
