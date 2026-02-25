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
    }
}
