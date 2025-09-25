using FluentAssertions;

namespace MockTestApi.Tests
{
    public class SampleTest
    {
        [Fact]
        public void SampleTest_ShouldPass()
        {
            // Arrange
            var expected = "Hello World";

            // Act
            var actual = "Hello World";

            // Assert
            actual.Should().Be(expected);
        }
    }
}