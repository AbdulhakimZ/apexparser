using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApexSharp.ApexParser.Syntax;
using NUnit.Framework;
using static ApexSharp.ApexParser.Tests.Properties.Resources;

namespace ApexSharp.ApexParser.Tests.Parser
{
    [TestFixture]
    public class ApexSyntaxTests
    {
        [Test]
        public void DescendantNodesAndSelfForClassEnumReturnsDescendantNodesAndSelf()
        {
            var syntax = ApexParser.ApexSharpParser.GetApexAst(ClassEnum);
            var nodes = syntax.DescendantNodesAndSelf().ToArray();
            Assert.That(nodes.Length, Is.EqualTo(4));
            Assert.That(nodes[0], Is.InstanceOf<EnumDeclarationSyntax>());
            Assert.That(nodes[1], Is.InstanceOf<EnumMemberDeclarationSyntax>());
            Assert.That(nodes[2], Is.InstanceOf<EnumMemberDeclarationSyntax>());
            Assert.That(nodes[3], Is.InstanceOf<EnumMemberDeclarationSyntax>());
        }

        [Test]
        public void DescendantNodesForClassEnumReturnsDescendantNodesWithoutSelf()
        {
            var syntax = ApexParser.ApexSharpParser.GetApexAst(ClassEnum);
            var nodes = syntax.DescendantNodes().ToArray();
            Assert.That(nodes.Length, Is.EqualTo(3));
            Assert.That(nodes[0], Is.InstanceOf<EnumMemberDeclarationSyntax>());
            Assert.That(nodes[1], Is.InstanceOf<EnumMemberDeclarationSyntax>());
            Assert.That(nodes[2], Is.InstanceOf<EnumMemberDeclarationSyntax>());
        }

        [Test]
        public void DescendantNodesAndSelfForClassInterfaceReturnsDescendantNodesAndSelf()
        {
            var syntax = ApexParser.ApexSharpParser.GetApexAst(ClassInterface);
            var nodes = syntax.DescendantNodesAndSelf().ToArray();
            Assert.That(nodes.Length, Is.EqualTo(12));
            Assert.That(nodes[0], Is.InstanceOf<ClassDeclarationSyntax>());
            Assert.That(nodes[1], Is.InstanceOf<TypeSyntax>());
            Assert.That(nodes[2], Is.InstanceOf<MethodDeclarationSyntax>());
            Assert.That(nodes[3], Is.InstanceOf<TypeSyntax>());
            Assert.That(nodes[4], Is.InstanceOf<BlockSyntax>());
            Assert.That(nodes[5], Is.InstanceOf<ReturnStatementSyntax>());
            Assert.That(nodes[6], Is.InstanceOf<ExpressionSyntax>());
            Assert.That(nodes[7], Is.InstanceOf<MethodDeclarationSyntax>());
            Assert.That(nodes[8], Is.InstanceOf<TypeSyntax>());
            Assert.That(nodes[9], Is.InstanceOf<BlockSyntax>());
            Assert.That(nodes[10], Is.InstanceOf<ReturnStatementSyntax>());
            Assert.That(nodes[11], Is.InstanceOf<ExpressionSyntax>());
        }

        [Test]
        public void DescendantNodesForClassInterfaceReturnsDescendantNodesWithoutSelf()
        {
            var syntax = ApexParser.ApexSharpParser.GetApexAst(ClassInterface);
            var nodes = syntax.DescendantNodes().ToArray();
            Assert.That(nodes.Length, Is.EqualTo(11));
            Assert.That(nodes[0], Is.InstanceOf<TypeSyntax>());
            Assert.That(nodes[1], Is.InstanceOf<MethodDeclarationSyntax>());
            Assert.That(nodes[2], Is.InstanceOf<TypeSyntax>());
            Assert.That(nodes[3], Is.InstanceOf<BlockSyntax>());
            Assert.That(nodes[4], Is.InstanceOf<ReturnStatementSyntax>());
            Assert.That(nodes[5], Is.InstanceOf<ExpressionSyntax>());
            Assert.That(nodes[6], Is.InstanceOf<MethodDeclarationSyntax>());
            Assert.That(nodes[7], Is.InstanceOf<TypeSyntax>());
            Assert.That(nodes[8], Is.InstanceOf<BlockSyntax>());
            Assert.That(nodes[9], Is.InstanceOf<ReturnStatementSyntax>());
            Assert.That(nodes[10], Is.InstanceOf<ExpressionSyntax>());
        }

        [Test]
        public void DescendantNodesAndSelfForClassInterfaceWithFilterReturnsDescendantNodesAndSelf()
        {
            var syntax = ApexParser.ApexSharpParser.GetApexAst(ClassInterface);
            var nodes = syntax.DescendantNodesAndSelf(x => !(x is BlockSyntax)).ToArray();
            Assert.That(nodes.Length, Is.EqualTo(8));
            Assert.That(nodes[0], Is.InstanceOf<ClassDeclarationSyntax>());
            Assert.That(nodes[1], Is.InstanceOf<TypeSyntax>());
            Assert.That(nodes[2], Is.InstanceOf<MethodDeclarationSyntax>());
            Assert.That(nodes[3], Is.InstanceOf<TypeSyntax>());
            Assert.That(nodes[4], Is.InstanceOf<BlockSyntax>());
            Assert.That(nodes[5], Is.InstanceOf<MethodDeclarationSyntax>());
            Assert.That(nodes[6], Is.InstanceOf<TypeSyntax>());
            Assert.That(nodes[7], Is.InstanceOf<BlockSyntax>());
        }

        [Test]
        public void DescendantNodesAndSelfForClassTwoReturnsDescendantNodesAndSelf()
        {
            var syntax = ApexParser.ApexSharpParser.GetApexAst(ClassTwo);
            var nodes = syntax.DescendantNodesAndSelf().ToArray();
            Assert.That(nodes.Length, Is.EqualTo(10));
            Assert.That(nodes[0], Is.InstanceOf<ClassDeclarationSyntax>());
            Assert.That(nodes[1], Is.InstanceOf<ConstructorDeclarationSyntax>());
            Assert.That(nodes[2], Is.InstanceOf<TypeSyntax>());
            Assert.That(nodes[3], Is.InstanceOf<BlockSyntax>());
            Assert.That(nodes[4], Is.InstanceOf<StatementSyntax>());
            Assert.That(nodes[5], Is.InstanceOf<MethodDeclarationSyntax>());
            Assert.That(nodes[6], Is.InstanceOf<TypeSyntax>());
            Assert.That(nodes[7], Is.InstanceOf<ParameterSyntax>());
            Assert.That(nodes[8], Is.InstanceOf<TypeSyntax>());
            Assert.That(nodes[9], Is.InstanceOf<BlockSyntax>());
        }

        [Test]
        public void CanLocateSpecificNodesInSoqlDemo2SyntaxTree()
        {
            var syntax = ApexParser.ApexSharpParser.GetApexAst(SoqlDemo2);
            var nodes = syntax.DescendantNodesAndSelf().ToArray();

            var deleteWorked = nodes.OfType<StatementSyntax>().FirstOrDefault(n => n.Body == "System.debug('Delete Worked')");
            Assert.That(deleteWorked, Is.Not.Null);
            Assert.That(deleteWorked.DescendantNodesAndSelf().Count(), Is.EqualTo(1));

            var forEachOverSoql = nodes.OfType<ForEachStatementSyntax>().FirstOrDefault(n => n.Expression.ExpressionString.Contains("SELECT"));
            Assert.That(forEachOverSoql, Is.Not.Null);
            Assert.That(forEachOverSoql.DescendantNodesAndSelf().Count(), Is.EqualTo(6));

            var runAsStatement = nodes.OfType<RunAsStatementSyntax>().SingleOrDefault();
            Assert.That(runAsStatement, Is.Not.Null);
            Assert.That(runAsStatement.DescendantNodesAndSelf().Count(), Is.EqualTo(21));
        }
    }
}
