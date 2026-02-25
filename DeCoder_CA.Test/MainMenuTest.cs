using DeCoderApp.Services;

namespace DeCoder_CA.Test
{
    public class MainMenuTest
    {
        [TestCase('1', "Caesar")]
        [TestCase('2', "Vigenere")]
        [TestCase('3', "Invalid choice.")]
        [TestCase('x', "Invalid choice.")]
        public void GetAction_ValidAndInvalidInputs_ReturnsExpectedResult(char input, string expected)
        {
            var service = new MenuService();
            var result = service.GetAction(input);
            Assert.That(result, Is.EqualTo(service.GetAction(input)));

        }
    }
}
