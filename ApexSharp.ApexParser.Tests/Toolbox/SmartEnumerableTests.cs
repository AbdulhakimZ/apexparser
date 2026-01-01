using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApexSharp.ApexParser.Toolbox;
using NUnit.Framework;

namespace ApexSharp.ApexParser.Tests.Toolbox
{
    [TestFixture]
    public class SmartEnumerableTests
    {
        [Test]
        public void SmartEnumerableForNullDoesntThrowExceptions()
        {
            var enumerable = default(string[]);
            Assert.That(() =>
            {
                var smart = enumerable.AsSmartEnumerable();
                Assert.That(smart, Is.Not.Null);
                Assert.That(smart.Any(), Is.False);

                smart = enumerable.AsSmart();
                Assert.That(smart, Is.Not.Null);
                Assert.That(smart.Any(), Is.False);
            }, Throws.Nothing);
        }

        [Test]
        public void SmartEnumerableWorksForEmptyCollection()
        {
            var enumerable = new string[0];
            Assert.That(() =>
            {
                var smart = enumerable.AsSmartEnumerable();
                Assert.That(smart, Is.Not.Null);
                Assert.That(smart.Any(), Is.False);

                smart = enumerable.AsSmart();
                Assert.That(smart, Is.Not.Null);
                Assert.That(smart.Any(), Is.False);
            }, Throws.Nothing);
        }

        [Test]
        public void SmartEnumerableWorksForCollectionWithASingleElement()
        {
            var enumerable = new string[] { "Hello" };
            Assert.That(() =>
            {
                var smart = enumerable.AsSmartEnumerable();
                Assert.That(smart, Is.Not.Null);
                Assert.That(smart.Any(), Is.True);
                Assert.That(smart.Count(), Is.EqualTo(1));

                foreach (var item in smart)
                {
                    Assert.That(item.IsFirst, Is.True);
                    Assert.That(item.IsLast, Is.True);
                    Assert.That(item.Index, Is.EqualTo(0));
                    Assert.That(item.Value, Is.EqualTo("Hello"));
                }
            }, Throws.Nothing);
        }

        [Test]
        public void SmartEnumerableWorksForCollectionWithMultipleElement()
        {
            var enumerable = new string[] { "Hello", "Cruel", "World" };
            Assert.That(() =>
            {
                var smart = enumerable.AsSmartEnumerable();
                Assert.That(smart, Is.Not.Null);
                Assert.That(smart.Any(), Is.True);
                Assert.That(smart.Count(), Is.EqualTo(3));

                var items = smart.ToArray();
                var enumerator = smart.GetEnumerator();
                Assert.That(enumerator.MoveNext(), Is.True);

                var item = enumerator.Current;
                Assert.That(item.Value, Is.EqualTo("Hello"));
                Assert.That(item.Index, Is.EqualTo(0));
                Assert.That(item.IsFirst, Is.True);
                Assert.That(item.IsLast, Is.False);
                Assert.That(enumerator.MoveNext(), Is.True);

                item = enumerator.Current;
                Assert.That(item.Value, Is.EqualTo("Cruel"));
                Assert.That(item.Index, Is.EqualTo(1));
                Assert.That(item.IsFirst, Is.False);
                Assert.That(item.IsLast, Is.False);
                Assert.That(enumerator.MoveNext(), Is.True);

                item = enumerator.Current;
                Assert.That(item.Value, Is.EqualTo("World"));
                Assert.That(item.Index, Is.EqualTo(2));
                Assert.That(item.IsFirst, Is.False);
                Assert.That(item.IsLast, Is.True);
                Assert.That(enumerator.MoveNext(), Is.False);
            }, Throws.Nothing);
        }
    }
}
