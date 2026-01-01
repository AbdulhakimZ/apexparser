using System;
using System.Collections.Generic;
using System.Text;
using NUnit.Framework;

namespace ApexSharpDemo.FindRelatedClasses
{
    [TestFixture]
    public class RelatedClassHelperTests
    {
        [Test]
        public void InvalidRelatedClasses()
        {
            Assert.That(() =>
            {
                Assert.That(RelatedClassHelper.IsRelated(null, null), Is.False);
                Assert.That(RelatedClassHelper.IsRelated(null, string.Empty), Is.False);
                Assert.That(RelatedClassHelper.IsRelated(string.Empty, null), Is.False);
                Assert.That(RelatedClassHelper.IsRelated(string.Empty, string.Empty), Is.False);
                Assert.That(RelatedClassHelper.IsRelated(null, "   "), Is.False);
                Assert.That(RelatedClassHelper.IsRelated("   ", null), Is.False);
                Assert.That(RelatedClassHelper.IsRelated("   ", "  "), Is.False);
            }, Throws.Nothing);
        }

        private string SampleClass { get; } = @"
            @ThatsPerfect('IsTest')
            global class SomethingGreat {
                static void main() {
                    GreatUtility x = null;
                    Object y = new CoolStuff('Hello'); // don't use BadStuff
                }

                public Something Wonderful { get; set; }

                public SomethingGreat(WhatElse x) {
                    Wonderful = new AwesomeStuff(x);
                }
            }";

        [Test]
        public void RelatedClassUseCases()
        {
            // positives
            Assert.That(RelatedClassHelper.IsRelated(SampleClass, "GreatUtility"), Is.True); // variable
            Assert.That(RelatedClassHelper.IsRelated(SampleClass, "CoolStuff"), Is.True); // expression
            Assert.That(RelatedClassHelper.IsRelated(SampleClass, "Object"), Is.True); // variable
            Assert.That(RelatedClassHelper.IsRelated(SampleClass, "Something"), Is.True); // property
            Assert.That(RelatedClassHelper.IsRelated(SampleClass, "AwesomeStuff"), Is.True); // expression
            Assert.That(RelatedClassHelper.IsRelated(SampleClass, "ThatsPerfect"), Is.True); // annotation
            Assert.That(RelatedClassHelper.IsRelated(SampleClass, "WhatElse"), Is.True); // parameter

            // incomplete matches
            Assert.That(RelatedClassHelper.IsRelated(SampleClass, "Great"), Is.False); // partial name
            Assert.That(RelatedClassHelper.IsRelated(SampleClass, "Utility"), Is.False); // partial name
            Assert.That(RelatedClassHelper.IsRelated(SampleClass, "Awesome"), Is.False); // partial name
            Assert.That(RelatedClassHelper.IsRelated(SampleClass, "Perfect"), Is.False); // partial name

            // negatives
            Assert.That(RelatedClassHelper.IsRelated(SampleClass, "IsTest"), Is.False); // string constant
            Assert.That(RelatedClassHelper.IsRelated(SampleClass, "global"), Is.False); // keyword
            Assert.That(RelatedClassHelper.IsRelated(SampleClass, "Hello"), Is.False); // string constant
            Assert.That(RelatedClassHelper.IsRelated(SampleClass, "BadStuff"), Is.False); // commented out
            Assert.That(RelatedClassHelper.IsRelated(SampleClass, "main"), Is.False); // method name
            Assert.That(RelatedClassHelper.IsRelated(SampleClass, "SomethingGreat"), Is.False); // itself
            Assert.That(RelatedClassHelper.IsRelated(SampleClass, "Else"), Is.False); // property name
        }
    }
}