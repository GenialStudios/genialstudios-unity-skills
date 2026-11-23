using NUnit.Framework;

namespace GenialStudios.Tests.EditMode
{
    public class ScoreCalculator
    {
        public int CalculateTotalScore(int basePoints, int multiplier) => basePoints * multiplier;
    }

    public class ScoreCalculatorTests
    {
        [Test]
        public void CalculateTotalScore_ValidInputs_ReturnsMultipliedScore()
        {
            ScoreCalculator scoreCalculator = new ScoreCalculator();
            int basePoints = 25;
            int multiplier = 4;

            int totalScore = scoreCalculator.CalculateTotalScore(basePoints, multiplier);

            Assert.That(totalScore, Is.EqualTo(100));
        }
    }
}

