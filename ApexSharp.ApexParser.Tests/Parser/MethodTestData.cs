using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApexSharp.ApexParser.Parser;
using ApexSharp.ApexParser.Syntax;
using NUnit.Framework;
using Sprache;

namespace ApexSharp.ApexParser.Tests.Parser
{
    [TestFixture]
    public class MethodTestData
    {
        private ApexGrammar Apex { get; } = new ApexGrammar();

        [Test]
        public void MethodSigTestOne()
        {
            var methodSig = "public static void GetNumber(string name) { /* Comment */ }";

            MethodDeclarationSyntax methodSyntax = new MethodDeclarationSyntax();
            methodSyntax.Modifiers.Add("public");
            methodSyntax.Modifiers.Add("static");
            methodSyntax.ReturnType = new TypeSyntax("void");
            methodSyntax.Identifier = "GetNumber";
            methodSyntax.Parameters.Add(new ParameterSyntax("string", "name"));

            var method = Apex.MethodDeclaration.Parse(methodSig);

            Assert.That(method.Modifiers.Count, Is.EqualTo(2));
            Assert.That(method.Modifiers[0], Is.EqualTo("public"));
            Assert.That(method.Modifiers[1], Is.EqualTo("static"));
            Assert.That(method.ReturnType.Identifier, Is.EqualTo("void"));
            Assert.That(method.Identifier, Is.EqualTo("GetNumber"));

            Assert.That(method.Parameters.Count, Is.EqualTo(1));
            Assert.That(method.Parameters[0].Type.Identifier, Is.EqualTo("String"));
            Assert.That(method.Parameters[0].Identifier, Is.EqualTo("name"));

            var block = method.Body as BlockSyntax;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Any(), Is.False);
            Assert.That(block.InnerComments.Count, Is.EqualTo(1));
            Assert.That(block.InnerComments[0], Is.EqualTo(" Comment "));
        }

        [Test]
        public void MethodWithSomeDummyBody()
        {
            var methodSig = @"public testMethod void MethodWithSomeDummyBody()
            {
                final string methodSig = 'Something'; // method contents might not be valid
                return new List<string>(); /* comments */
            }";

            var method = Apex.MethodDeclaration.Parse(methodSig);

            Assert.That(method.Modifiers.Count, Is.EqualTo(2));
            Assert.That(method.Modifiers[0], Is.EqualTo("public"));
            Assert.That(method.Modifiers[1], Is.EqualTo("testMethod"));
            Assert.That(method.ReturnType.Identifier, Is.EqualTo("void"));
            Assert.That(method.Identifier, Is.EqualTo("MethodWithSomeDummyBody"));

            Assert.That(method.Parameters.Any(), Is.False);

            var block = method.Body as BlockSyntax;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(2));
            Assert.That(block.Statements[0].Body, Is.EqualTo("final string methodSig = 'Something'"));
            Assert.That((block.Statements[1] as ReturnStatementSyntax).Expression.ExpressionString, Is.EqualTo("new List<String>()"));
        }
    }
}
