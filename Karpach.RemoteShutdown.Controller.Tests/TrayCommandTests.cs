using System;
using System.Windows.Forms;
using Karpach.RemoteShutdown.Controller.Helpers;
using Karpach.RemoteShutdown.Controller.Interfaces;
using Moq;
using NUnit.Framework;

namespace Karpach.RemoteShutdown.Controller.Tests
{
    [TestFixture]
    public class TrayCommandTests
    {
        private Mock<IPowerHelper> _powerHelper;
        private TrayCommandHelper _commandHelper;
        private string _failure;

        [SetUp]
        public void SetUp()
        {
            _powerHelper = new Mock<IPowerHelper>();
            _commandHelper = new TrayCommandHelper(_powerHelper.Object);
            _failure = null;
            _commandHelper.CommandFailed += (s, message) => _failure = message;
        }

        [Test, Explicit("Local test for commands")]
        public void TestTurnScreenOff()
        {
            new TrayCommandHelper(new PowerHelper()).RunCommand(TrayCommandType.TurnScreenOff);
        }

        [Test]
        public void Suspend_ModernStandby_TurnsScreenOffInsteadOfSuspending()
        {
            _powerHelper.SetupGet(x => x.IsModernStandby).Returns(true);

            _commandHelper.RunCommand(TrayCommandType.Suspend);

            _powerHelper.Verify(x => x.TurnScreenOff(), Times.Once);
            _powerHelper.Verify(x => x.SetSuspendState(It.IsAny<PowerState>(), It.IsAny<bool>()), Times.Never);
            Assert.That(_failure, Is.Null);
        }

        [Test]
        public void Suspend_ClassicSleep_Suspends()
        {
            _powerHelper.SetupGet(x => x.IsModernStandby).Returns(false);
            _powerHelper.Setup(x => x.SetSuspendState(PowerState.Suspend, It.IsAny<bool>())).Returns(true);

            _commandHelper.RunCommand(TrayCommandType.Suspend);

            _powerHelper.Verify(x => x.SetSuspendState(PowerState.Suspend, It.IsAny<bool>()), Times.Once);
            _powerHelper.Verify(x => x.TurnScreenOff(), Times.Never);
            Assert.That(_failure, Is.Null);
        }

        [Test]
        public void Suspend_WindowsRefuses_ReportsFailure()
        {
            _powerHelper.SetupGet(x => x.IsModernStandby).Returns(false);
            _powerHelper.Setup(x => x.SetSuspendState(PowerState.Suspend, It.IsAny<bool>())).Returns(false);

            _commandHelper.RunCommand(TrayCommandType.Suspend);

            Assert.That(_failure, Is.Not.Null);
        }

        [Test]
        public void Hibernate_WindowsRefuses_ReportsFailure()
        {
            _powerHelper.Setup(x => x.SetSuspendState(PowerState.Hibernate, It.IsAny<bool>())).Returns(false);

            _commandHelper.RunCommand(TrayCommandType.Hibernate);

            Assert.That(_failure, Does.Contain("hibernate"));
        }
    }
}
 