namespace tests;


using app;


public class FloydCalculatortest
{
    [Fact]
    public void TestFloydAlgorithm()
    {
        // Arrange
        double[,] matrix = {
            {
                0.0, 1.20, 0.0
            },
            {
                1.20, 0.0, 0.30,
            },
            {
                0.0, 0.30, 0.0
            }
        };
        var pointA = 1;
        var pointB = 2;
        var expected = 1.20;

        // Act
        double[,] shortestPaths = FloydCalculator.FloydPublic(matrix);

        // Assert
        Assert.Equal(expected, shortestPaths[pointA - 1, pointB - 1]);
    }
}
