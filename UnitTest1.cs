using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Lab1.ComplexNumbers;

namespace Lab1.ComplexNumbers.Tests
{
    [TestClass]
    public class ComplexNumberTests
    {
        private const double Epsilon = 1e-9;

        // Тест 1: (2+3i) + (4-1i) = 6+2i
        [TestMethod]
        public void Add_TwoComplexNumbers_ReturnsSum()
        {
            // Arrange
            var a = new ComplexNumber(2, 3);
            var b = new ComplexNumber(4, -1);

            // Act
            var result = a.Add(b);

            // Assert
            Assert.AreEqual(6.0, result.Real, Epsilon);
            Assert.AreEqual(2.0, result.Imaginary, Epsilon);
        }

        // Тест 2: (5+2i) - (2+7i) = 3-5i
        [TestMethod]
        public void Subtract_TwoComplexNumbers_ReturnsDifference()
        {
            // Arrange
            var a = new ComplexNumber(5, 2);
            var b = new ComplexNumber(2, 7);

            // Act
            var result = a.Subtract(b);

            // Assert
            Assert.AreEqual(3.0, result.Real, Epsilon);
            Assert.AreEqual(-5.0, result.Imaginary, Epsilon);
        }

        // Тест 3: (1+2i) * (3-4i) = 11+2i
        [TestMethod]
        public void Multiply_TwoComplexNumbers_ReturnsProduct()
        {
            // Arrange
            var a = new ComplexNumber(1, 2);
            var b = new ComplexNumber(3, -4);

            // Act
            var result = a.Multiply(b);

            // Assert
            Assert.AreEqual(11.0, result.Real, Epsilon);
            Assert.AreEqual(2.0, result.Imaginary, Epsilon);
        }

        // Тест 4: (2+5i) + 3.5 = 5.5+5i
        [TestMethod]
        public void Add_RealNumber_AddsToRealPart()
        {
            // Arrange
            var z = new ComplexNumber(2, 5);

            // Act
            var result = z.Add(3.5);

            // Assert
            Assert.AreEqual(5.5, result.Real, Epsilon);
            Assert.AreEqual(5.0, result.Imaginary, Epsilon);
        }

        // Тест 5: (2-3i) * 2 = 4-6i
        [TestMethod]
        public void Multiply_RealNumber_ScalesBothParts()
        {
            // Arrange
            var z = new ComplexNumber(2, -3);

            // Act
            var result = z.Multiply(2.0);

            // Assert
            Assert.AreEqual(4.0, result.Real, Epsilon);
            Assert.AreEqual(-6.0, result.Imaginary, Epsilon);
        }

        // Тест 6: |3 + 4i| = 5
        [TestMethod]
        public void Magnitude_StandardNumber_ReturnsFive()
        {
            // Arrange
            var z = new ComplexNumber(3, 4);

            // Act
            var magnitude = z.Magnitude();

            // Assert
            Assert.AreEqual(5.0, magnitude, Epsilon);
        }

        // Тест 7: arg(1 + 1i) = pi/4
        [TestMethod]
        public void Argument_FirstQuadrant_ReturnsPiOverFour()
        {
            // Arrange
            var z = new ComplexNumber(1, 1);

            // Act
            var arg = z.Argument();

            // Assert
            Assert.AreEqual(Math.PI / 4.0, arg, Epsilon);
        }

        // Тест 8: arg(0 + 0i) -> InvalidOperationException
        [TestMethod]
        [ExpectedException(typeof(InvalidOperationException))]
        public void Argument_ZeroComplexNumber_ThrowsInvalidOperationException()
        {
            // Arrange
            var z = new ComplexNumber(0, 0);

            // Act
            z.Argument();
        }

        // Тест 9: Equals для одинаковых чисел
        [TestMethod]
        public void Equals_EqualComplexNumbers_ReturnsTrue()
        {
            // Arrange
            var a = new ComplexNumber(1.0, 2.0);
            var b = new ComplexNumber(1.0, 2.0);

            // Act
            var areEqual = a.Equals(b);

            // Assert
            Assert.IsTrue(areEqual);
        }

        // Тест 10: Equals для разных чисел
        [TestMethod]
        public void Equals_DifferentComplexNumbers_ReturnsFalse()
        {
            // Arrange
            var a = new ComplexNumber(1.0, 2.0);
            var b = new ComplexNumber(1.0, -2.0);

            // Act
            var areEqual = a.Equals(b);

            // Assert
            Assert.IsFalse(areEqual);
        }

        // Тест 11: ToString для положительной мнимой части
        [TestMethod]
        public void ToString_PositiveImaginary_FormatsWithPlus()
        {
            // Arrange
            var z = new ComplexNumber(3, 4);

            // Act
            var text = z.ToString();

            // Assert
            Assert.AreEqual("3 + 4i", text);
        }

        // Тест 12: ToString для отрицательной мнимой части
        [TestMethod]
        public void ToString_NegativeImaginary_FormatsWithMinus()
        {
            // Arrange
            var z = new ComplexNumber(3, -4);

            // Act
            var text = z.ToString();

            // Assert
            Assert.AreEqual("3 - 4i", text);
        }
    }
}