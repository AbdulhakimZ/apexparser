using System.IO;
using ApexSharp.ApexParser;
using ApexSharp.ApexParser.Syntax;
using ApexTestFind;
using NUnit.Framework;
using Array = System.Array;

namespace ApexSharpDemo
{
    [TestFixture]
    public class ApexTestFinderTest
    {
        [Test]
        public void GetApexClassesReferencingAGivenClassReturnsEmptyArrayForEmptyList()
        {
            var result = ApexTestFinder.GetApexClassesReferencingAGivenClass((string[])null, "Something");
            Assert.That(result, Is.Not.Null);
            Assert.That(result, Is.Empty);

            result = ApexTestFinder.GetApexClassesReferencingAGivenClass(Array.Empty<string>(), "Something");
            Assert.That(result, Is.Not.Null);
            Assert.That(result, Is.Empty);
        }

        [Test]
        public void GetCSharpClassesReferencingAGivenClassReturnsEmptyArrayForEmptyList()
        {
            var result = ApexTestFinder.GetApexClassesReferencingAGivenClass((MemberDeclarationSyntax[])null, "Something");
            Assert.That(result, Is.Not.Null);
            Assert.That(result, Is.Empty);

            result = ApexTestFinder.GetApexClassesReferencingAGivenClass(Array.Empty<MemberDeclarationSyntax>(), "Something");
            Assert.That(result, Is.Not.Null);
            Assert.That(result, Is.Empty);
        }

        private static ClassDeclarationSyntax ParseClass(string apexClass)
        {
            var result = ApexSharpParser.GetApexAst(apexClass) as ClassDeclarationSyntax;
            Assert.That(result, Is.Not.Null);
            return result;
        }

        [Test]
        public void IsTestClassReturnsFalseForNullOrEmptyClass()
        {
            Assert.That(ApexTestFinder.IsTestClass(null), Is.False);

            var emptyClass = new ClassDeclarationSyntax { Identifier = "EmptyClass" };
            Assert.That(ApexTestFinder.IsTestClass(emptyClass), Is.False);

            var sampleClass = ParseClass("class SampleClass {}");
            Assert.That(ApexTestFinder.IsTestClass(sampleClass), Is.False);
        }

        [Test]
        public void IsTestClassReturnsTrueForClassDecoratedWithTestAttribute()
        {
            var testFixture = ParseClass("@TestFixture class NUnitSample {}");
            Assert.That(testFixture, Is.Not.Null);
            Assert.That(ApexTestFinder.IsTestClass(testFixture), Is.True);

            testFixture = ParseClass("@Test class MSTestSample {}");
            Assert.That(testFixture, Is.Not.Null);
            Assert.That(ApexTestFinder.IsTestClass(testFixture), Is.True);

            testFixture = ParseClass("@isTest class ApexSample {}");
            Assert.That(testFixture, Is.Not.Null);
            Assert.That(ApexTestFinder.IsTestClass(testFixture), Is.True);

            testFixture = ParseClass("@Dummy class NotATestSample {}");
            Assert.That(testFixture, Is.Not.Null);
            Assert.That(ApexTestFinder.IsTestClass(testFixture), Is.False);
        }

        [Test]
        public void TextReferencesAClass()
        {
            Assert.That(ApexTestFinder.TextReferencesAClass(null, "Foo"), Is.False);
            Assert.That(ApexTestFinder.TextReferencesAClass(" ", "Foo"), Is.False);
            Assert.That(ApexTestFinder.TextReferencesAClass("Foo", null), Is.False);
            Assert.That(ApexTestFinder.TextReferencesAClass("Foo", " "), Is.False);
            Assert.That(ApexTestFinder.TextReferencesAClass("Foo.Bar()", "Foo"), Is.True);
            Assert.That(ApexTestFinder.TextReferencesAClass("NonFoo.Bar()", "Foo"), Is.False);
        }

        [Test]
        public void HasReferencesToReturnsFalseForNullOrEmptyClass()
        {
            Assert.That(ApexTestFinder.HasReferencesTo(null, "Foo"), Is.False);

            var emptyClass = new ClassDeclarationSyntax { Identifier = "EmptyClass" };
            Assert.That(ApexTestFinder.HasReferencesTo(emptyClass, "Foo"), Is.False);

            var sampleClass = ParseClass("class SampleClass {}");
            Assert.That(ApexTestFinder.HasReferencesTo(sampleClass, "Foo"), Is.False);
        }

        [Test]
        public void HasReferencesToReturnsTrueForStaticMethodCallReferences()
        {
            var sampleClass = ParseClass("class SampleClass { void Test() { Foo.Bar(); } }");
            Assert.That(ApexTestFinder.HasReferencesTo(sampleClass, "Foo"), Is.True);

            // commented out
            sampleClass = ParseClass("class SampleClass { void Test() { /* Foo.Bar(); */ } }");
            Assert.That(ApexTestFinder.HasReferencesTo(sampleClass, "Foo"), Is.False);
        }

        [Test]
        public void HasReferencesToReturnsTrueForTheVariableDeclarations()
        {
            var sampleClass = ParseClass("class SampleClass { void Test() { Foo x; } }");
            Assert.That(ApexTestFinder.HasReferencesTo(sampleClass, "Foo"), Is.True);

            // commented out
            sampleClass = ParseClass("class SampleClass { void Test() { /* Foo x; */ } }");
            Assert.That(ApexTestFinder.HasReferencesTo(sampleClass, "Foo"), Is.False);
        }

        [Test]
        public void HasReferencesToReturnsTrueForTheVariableInitializationExpressions()
        {
            var sampleClass = ParseClass("class SampleClass { void Test() { object x = new Foo(); } }");
            Assert.That(ApexTestFinder.HasReferencesTo(sampleClass, "Foo"), Is.True);

            // commented out
            sampleClass = ParseClass("class SampleClass { void Test() { /* object x = new Foo(); */ } }");
            Assert.That(ApexTestFinder.HasReferencesTo(sampleClass, "Foo"), Is.False);
        }

        [Test]
        public void HasReferencesToReturnsTrueForTheConstructorExpressions()
        {
            var sampleClass = ParseClass("class SampleClass { void Test() { new Foo(); } }");
            Assert.That(ApexTestFinder.HasReferencesTo(sampleClass, "Foo"), Is.True);

            // commented out
            sampleClass = ParseClass("class SampleClass { void Test() { /* new Foo(); */ } }");
            Assert.That(ApexTestFinder.HasReferencesTo(sampleClass, "Foo"), Is.False);
        }

        [Test]
        public void HasReferencesToReturnsTrueForTheFieldDeclarations()
        {
            var sampleClass = ParseClass("class SampleClass { Foo f; }");
            Assert.That(ApexTestFinder.HasReferencesTo(sampleClass, "Foo"), Is.True);

            // commented out
            sampleClass = ParseClass("class SampleClass { /* Foo f; */ }");
            Assert.That(ApexTestFinder.HasReferencesTo(sampleClass, "Foo"), Is.False);
        }

        [Test]
        public void HasReferencesToReturnsTrueForTheFieldInitializationExpressions()
        {
            var sampleClass = ParseClass("class SampleClass { object x = new Foo(); }");
            Assert.That(ApexTestFinder.HasReferencesTo(sampleClass, "Foo"), Is.True);

            // commented out
            sampleClass = ParseClass("class SampleClass { /* object x = new Foo(); */ }");
            Assert.That(ApexTestFinder.HasReferencesTo(sampleClass, "Foo"), Is.False);
        }

        [Test]
        public void HasReferencesToReturnsTrueForThePropertyDeclarations()
        {
            var sampleClass = ParseClass("class SampleClass { Foo f { get; } }");
            Assert.That(ApexTestFinder.HasReferencesTo(sampleClass, "Foo"), Is.True);

            // commented out
            sampleClass = ParseClass("class SampleClass { /* Foo f { get; } */ }");
            Assert.That(ApexTestFinder.HasReferencesTo(sampleClass, "Foo"), Is.False);
        }

        [Test]
        public void HasReferencesToReturnsTrueForTheMethodDeclarations()
        {
            var sampleClass = ParseClass("class SampleClass { Foo getSomething() { } }");
            Assert.That(ApexTestFinder.HasReferencesTo(sampleClass, "Foo"), Is.True);

            // commented out
            sampleClass = ParseClass("class SampleClass { /* Foo getSomething() { } */ }");
            Assert.That(ApexTestFinder.HasReferencesTo(sampleClass, "Foo"), Is.False);
        }

        [Test]
        public void GetApexClassesReferencingAGivenClassReturnsClassNames()
        {
            var classes = ApexTestFinder.GetApexClassesReferencingAGivenClass(new[]
            {
                "class NotATestClass { Foo x; }",
                "@isTest class ClassWithNoReferencesToFoo { /* Foo x = commented out */ }",
                "@isTest class MyClass { void Test() { Foo x = new Foo(); } }",
                "@isTest class NotMyClass { void Test() { FooBar x = new FooBar(); } }",
            }, "Foo");

            Assert.That(classes.Length, Is.EqualTo(1));
            Assert.That(classes[0], Is.EqualTo("MyClass"));
        }

        [Test]
        public void GetAllTextClassesReturnsAllTextClassesAsExpected()
        {
            var location = Path.GetDirectoryName(typeof(ApexTestFinderTest).Assembly.Location);
            var subfolder = Path.Combine(location, "..", "..", "..", "ApexClasses");
            var classes = ApexTestFinder.GetAllTestClasses(subfolder, "Dx");

            Assert.That(classes.Count, Is.EqualTo(1));
            Assert.That(classes.Contains("DxTestTwo"), Is.True);
        }

        private static bool IsTestClass(MemberDeclarationSyntax ast)
        {
            var cds = ast as ClassDeclarationSyntax;
            return ApexTestFinder.IsTestClass(cds);
        }

        [Test]
        public void DetectTestClassExample1()
        {
            var ast = ApexSharpParser.GetApexAst("class Example1 {}");
            Assert.That(IsTestClass(ast), Is.False);
        }

        [Test]
        public void DetectTestClassExample2()
        {
            var ast = ApexSharpParser.GetApexAst("@isTest class Example2 {}");
            Assert.That(IsTestClass(ast), Is.True);
        }

        [Test]
        public void DetectTestClassExample3()
        {
            var ast = ApexSharpParser.GetApexAst("@isTest enum Example2 { A, B, C }");
            Assert.That(IsTestClass(ast), Is.False);
        }
    }
}
