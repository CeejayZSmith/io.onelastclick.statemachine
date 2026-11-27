using System;
using NUnit.Framework;
using OneLastClick.StateMachine;

namespace OneLastClick.StateMachine.Tests
{
    public class StateTypeSurfaceTests
    {
        [Test]
        public void SupportedStateShapes_Exist()
        {
            var assembly = typeof(State).Assembly;

            Assert.That(assembly.GetType("OneLastClick.StateMachine.State`1"), Is.Not.Null);
            Assert.That(assembly.GetType("OneLastClick.StateMachine.StateWithConfig`2"), Is.Not.Null);
            Assert.That(assembly.GetType("OneLastClick.StateMachine.State`3"), Is.Not.Null);
        }

        [Test]
        public void RedundantStateShapes_DoNotExist()
        {
            var assembly = typeof(State).Assembly;

            Assert.That(assembly.GetType("OneLastClick.StateMachine.ContextState`1"), Is.Null);
            Assert.That(assembly.GetType("OneLastClick.StateMachine.ConfigState`1"), Is.Null);
            Assert.That(assembly.GetType("OneLastClick.StateMachine.ContextConfigState`2"), Is.Null);
            Assert.That(assembly.GetType("OneLastClick.StateMachine.State`2"), Is.Null);
        }
    }
}
