using Microsoft.VisualStudio.TestTools.UnitTesting;
using MathLibrary;

namespace DataServiceTest
{
    [TestClass]
    public class MathCalculatorTests
    {
        [TestMethod]
        public void CalculateExpression_WithX3_ReturnsCorrectValue()
        {
            // Arrange
            double x = 3;
            double expected = System.Math.Log((3 + 1.0) / (3 + 2.0)); // ln(4/5)

            // Act
            double result = MathCalculator.CalculateExpression(x);

            // Assert
            Assert.AreEqual(expected, result, 0.0001);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void CalculateExpression_WithXMinus15_ThrowsArgumentException()
        {
            // Arrange
            double x = -1.5;

            // Act
            MathCalculator.CalculateExpression(x);
        }

        [TestMethod]
        public void FormatResult_WithX3And3Decimals_ReturnsFormattedString()
        {
            // Arrange
            double x = 3;

            // Act
            string result = MathCalculator.FormatResult(x, 3);

            // Assert
            Assert.AreEqual("-0.223", result);
        }

        [TestMethod]
        public void CalculateExpression_WithX0_ReturnsCorrectValue()
        {
            // Arrange
            double x = 0;
            double expected = System.Math.Log(0.5);

            // Act
            double result = MathCalculator.CalculateExpression(x);

            // Assert
            Assert.AreEqual(expected, result, 0.0001);
        }
    }
}