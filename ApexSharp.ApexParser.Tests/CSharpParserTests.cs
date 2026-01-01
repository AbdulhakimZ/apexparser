using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ApexSharp.ApexParser;
using ApexSharp.ApexParser.Visitors;
using ApexSharp.CSharpToApex;
using ApexSharp.CSharpToApex.Visitors;
using NUnit.Framework;

namespace ApexSharp.ApexParser.Tests
{
    [TestFixture]
    public class CSharpParserTests : TestFixtureBase
    {
        [Test]
        public void CSharpHelperParsesTheCSharpCodeAndReturnsTheSyntaxTree()
        {
            var unit = CSharpToApexHelpers.ParseText(
                @"using System;
                using System.Collections;
                using System.Linq.Think;
                using System.Text;
                using system.debug;

                namespace HelloWorld
                {
                    class Program
                    {
                        static void Main(string[] args)
                        {
                            Console.WriteLine(""Hello, World!"");
                        }
                    }
                }");

            Assert.That(unit, Is.Not.Null);

            var txt = CSharpToApexHelpers.ConvertToCSharp(unit);
            Assert.That(txt, Is.Not.Null);
        }

        [Test]
        public void SampleWalkerDisplaysTheSyntaxTreeStructure()
        {
            var unit = CSharpToApexHelpers.ParseText(
                @"using System;
                using System.Collections;
                using System.Linq.Think;
                using System.Text;
                using system.debug;

                namespace Demo
                {
                    struct Program
                    {
                        static void Main(string[] args)
                        {
                            Console.WriteLine(""Hello, World!"");
                        }
                    }
                }");

            var walker = new SampleWalker();
            unit.Accept(walker);

            var tree = walker.ToString();
            Assert.That(string.IsNullOrWhiteSpace(tree), Is.False);
        }

        [Test]
        public void CSharpHelperConvertsCSharpTextsToApex()
        {
            var csharp = "class Test1 { public Test1(int x) { } } class Test2 : Test1 { private int x = 10; }";
            var apexClasses = CSharpToApexHelpers.ConvertToApex(csharp);
            Assert.That(apexClasses.Length, Is.EqualTo(2));

            CompareLineByLine(
                @"class Test1
                {
                    public Test1(Integer x)
                    {
                    }
                }", apexClasses[0]);

            CompareLineByLine(
                @"class Test2 extends Test1
                {
                    private Integer x = 10;
                }", apexClasses[1]);
        }

        [Test]
        public void CSharpHelperConvertsCSharpTextsToApexDictionary()
        {
            var csharp = @"
                class Test1 { public Test1(int x) { } }
                class Test2 : Test1 { private int x = 10; }
                enum SomeEnum { None, Unknown, Default }";

            var apexClasses = CSharpToApexHelpers.ConvertToApexCode(csharp);
            Assert.That(apexClasses.Count, Is.EqualTo(3));

            CompareLineByLine(
                @"class Test1
                {
                    public Test1(Integer x)
                    {
                    }
                }", apexClasses["Test1"]);

            CompareLineByLine(
                @"class Test2 extends Test1
                {
                    private Integer x = 10;
                }", apexClasses["Test2"]);

            CompareLineByLine(
                @"enum SomeEnum
                {
                    None,
                    Unknown,
                    Default
                }", apexClasses["SomeEnum"]);
        }
    }
}
