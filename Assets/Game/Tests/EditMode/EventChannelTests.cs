using MutationSurvivor.App;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace MutationSurvivor.Tests
{
    public class EventChannelTests
    {
        [Test]
        public void RaiseDeliversToAllListeners()
        {
            var channel = new EventChannel<int>();
            int a = 0, b = 0;
            channel.Subscribe(v => a += v);
            channel.Subscribe(v => b += v * 2);
            channel.Raise(3);
            Assert.AreEqual(3, a);
            Assert.AreEqual(6, b);
        }

        [Test]
        public void UnsubscribeStopsDelivery()
        {
            var channel = new EventChannel<int>();
            int count = 0;
            System.Action<int> listener = _ => count++;
            channel.Subscribe(listener);
            channel.Unsubscribe(listener);
            channel.Raise(1);
            Assert.AreEqual(0, count);
            Assert.AreEqual(0, channel.ListenerCount);
        }

        [Test]
        public void UnsubscribeDuringRaiseIsSafe()
        {
            var channel = new EventChannel<int>();
            int count = 0;
            System.Action<int> self = null;
            self = _ => { count++; channel.Unsubscribe(self); };
            channel.Subscribe(self);
            channel.Subscribe(_ => count++);
            channel.Raise(1);
            channel.Raise(1);
            Assert.AreEqual(3, count);
        }

        [Test]
        public void ThrowingListenerDoesNotBlockOthers()
        {
            var channel = new EventChannel<int>();
            int count = 0;
            channel.Subscribe(_ => throw new System.Exception("boom"));
            channel.Subscribe(_ => count++);
            LogAssert.Expect(UnityEngine.LogType.Exception, new System.Text.RegularExpressions.Regex("boom"));
            channel.Raise(1);
            Assert.AreEqual(1, count);
        }
    }
}
