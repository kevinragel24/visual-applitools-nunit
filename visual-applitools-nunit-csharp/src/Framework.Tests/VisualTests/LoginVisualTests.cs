using NUnit.Framework;
using Framework.Tests.Base;

namespace Framework.Tests.VisualTests
{
    [TestFixture]
    public class LoginVisualTests : TestBase
    {
        [Test]
        public void ValidateLoginPageUI()
        {
            // Perform standard NUnit assertions here if necessary

            // Applitools Visual Validation
            VisualAI.CheckWindow("Login Page - Initial State");
        }
    }
}
