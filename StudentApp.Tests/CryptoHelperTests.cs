using Xunit;
using StudentApp;

namespace StudentApp.Tests
{
    public class CryptoHelperTests
    {
        [Fact]
        public void Encrypt_ShouldShiftLetters()
        {
            // Проверяем, что "abc" со сдвигом 3 превращается в "def"
            string result = CryptoHelper.Encrypt("abc", 3);
            Assert.Equal("def", result);
        }

        [Fact]
        public void Decrypt_ShouldReturnOriginal()
        {
            // Проверяем обратимость
            string original = "ivanov@mail.ru";
            string encrypted = CryptoHelper.Encrypt(original, 3);
            string decrypted = CryptoHelper.Decrypt(encrypted, 3);
            Assert.Equal(original, decrypted);
        }
    }
}
