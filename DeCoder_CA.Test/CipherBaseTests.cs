using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DeCoderApp.Ciphers;

namespace DeCoder_CA.Test
{
    public class CipherBaseTests
    {
        [TestCase("5", true)]
        [TestCase("0", false)]
        [TestCase("26", false)]
        [TestCase("-1", false)]
        
        public void IsValidKey_ValidAndInvalidKeys_ReturnsExpectedResult(string key, bool result)
        {
            CipherBase.Key = key;
            bool actualResult = CipherBase.IsValidKey();
            Assert.That(actualResult, Is.EqualTo(result));
        }

        [TestCase("E", true)]
        [TestCase("D", true)]
        [TestCase("X", false)]
        [TestCase("1", false)]
        [TestCase("#", false)]
        public void IsValidAction_ValidAndInvalidActions_ReturnsExpectedResult(string action, bool result)
        {
            CipherBase.Action = action;
            bool actualResult = CipherBase.IsValidAction();
            Assert.That(actualResult, Is.EqualTo(result));
        }
    }
}
