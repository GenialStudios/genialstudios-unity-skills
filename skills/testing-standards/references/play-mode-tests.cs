using NUnit.Framework;
using UnityEngine;

namespace GenialStudios.Tests.PlayMode
{
    public class TransformMovementTests
    {
        GameObject _testActor;

        [SetUp]
        public void SetUp() => _testActor = new GameObject("TestActor");

        [TearDown]
        public void TearDown() => Object.Destroy(_testActor);

        [Test]
        public async Awaitable Translate_ForwardStep_IncreasesZPosition()
        {
            Vector3 initialPosition = _testActor.transform.position;

            _testActor.transform.Translate(Vector3.forward);
            await Awaitable.NextFrameAsync();

            Assert.That(_testActor.transform.position.z, Is.GreaterThan(initialPosition.z));
        }
    }
}

