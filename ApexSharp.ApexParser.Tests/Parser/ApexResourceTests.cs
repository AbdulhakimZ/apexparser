using System.Linq;
using System.Text.RegularExpressions;
using ApexSharp.ApexParser.Parser;
using ApexSharp.ApexParser.Syntax;
using ApexSharp.ApexParser.Visitors;
using NUnit.Framework;
using static ApexSharp.ApexParser.Tests.Properties.Resources;

namespace ApexSharp.ApexParser.Tests.Parser
{
    [TestFixture]
    public class ApexResourceTests
    {
        // utility method used to compare method bodies ignoring the formatting
        private void CompareIgnoreFormatting(string expected, string actual)
        {
            if (string.IsNullOrEmpty(expected) || string.IsNullOrEmpty(actual))
            {
                Assert.That(actual, Is.EqualTo(expected));
            }

            var ignoreWhiteSpace = new Regex(@"\s+");
            expected = ignoreWhiteSpace.Replace(expected, " ").Trim();
            actual = ignoreWhiteSpace.Replace(actual, " ").Trim();
            Assert.That(actual, Is.EqualTo(expected));
        }

        [Test]
        public void CompareIgnoresFormattingDifferences()
        {
            CompareIgnoreFormatting(" hello ", "hello");
            CompareIgnoreFormatting(" hello    world!", "hello world!");

            Assert.That(() => CompareIgnoreFormatting("hello", "world"), Throws.Exception);
        }

        // The original file location in the description is kept for future reference.
        // In case the original file is modified, it should be added as a new resource.
        // Old resource files should not be modified so that we don't need to fix the old tests.
        [Test(Description = @"\ApexParser\SalesForceApexSharp\src\classes\ClassOne.cls")]
        public void ClassOneIsParsed()
        {
            // formatted version should have the same AST as the original
            ParseAndValidate(ClassOne);
            ParseAndValidate(ClassOne_Formatted);

            // use local functions to share the validation code
            void ParseAndValidate(string text)
            {
                var cd = Apex.ParseClass(text);
                Assert.That(cd.Identifier, Is.EqualTo("ClassOne"));
                Assert.That(cd.Methods.Count, Is.EqualTo(1));

                var md = cd.Methods[0];
                Assert.That(md.Identifier, Is.EqualTo("CallClassTwo"));
                Assert.That(md.LeadingComments.Any(), Is.False);
                Assert.That(md.Annotations.Any(), Is.False);
                Assert.That(md.Modifiers.Count, Is.EqualTo(1));
                Assert.That(md.Modifiers[0], Is.EqualTo("public"));
                Assert.That(md.ReturnType.Identifier, Is.EqualTo("void"));

                var block = md.Body as BlockSyntax;
                Assert.That(block, Is.Not.Null);
                Assert.That(block.Statements.Count, Is.EqualTo(2));

                var varDecl = block.Statements[0] as VariableDeclarationSyntax;
                Assert.That(varDecl, Is.Not.Null);
                Assert.That(varDecl.Type.Identifier, Is.EqualTo("ClassTwo"));
                Assert.That(varDecl.Variables.Count, Is.EqualTo(1));
                Assert.That(varDecl.Variables[0].Identifier, Is.EqualTo("classTwo"));
                Assert.That(varDecl.Variables[0].Expression.ExpressionString, Is.EqualTo("new ClassTwo()"));
                Assert.That(block.Statements[1].Body, Is.EqualTo("System.debug('Test')"));
            }
        }

        [Test(Description = @"SalesForceApexSharp\src\classes\ClassTwo.cls")]
        public void ClassTwoIsParsed()
        {
            ParseAndValidate(ClassTwo);
            ParseAndValidate(ClassTwo_Formatted);

            void ParseAndValidate(string text)
            {
                var cd = Apex.ParseClass(text);
                Assert.That(cd.Identifier, Is.EqualTo("ClassTwo"));
                Assert.That(cd.Methods.Any(), Is.False);
                Assert.That(cd.Constructors.Count, Is.EqualTo(2));

                var md = cd.Constructors[0];
                Assert.That(md.Identifier, Is.EqualTo("ClassTwo"));
                Assert.That(md.LeadingComments.Any(), Is.False);
                Assert.That(md.Annotations.Any(), Is.False);
                Assert.That(md.Modifiers.Count, Is.EqualTo(1));
                Assert.That(md.Modifiers[0], Is.EqualTo("public"));
                Assert.That(md.ReturnType.Identifier, Is.EqualTo("ClassTwo"));

                var block = md.Body;
                Assert.That(block, Is.Not.Null);
                Assert.That(block.Statements.Count, Is.EqualTo(1));
                Assert.That(block.Statements[0].Body, Is.EqualTo("System.debug('Test')"));

                md = cd.Constructors[1];
                Assert.That(md.Identifier, Is.EqualTo("ClassTwo"));
                Assert.That(md.LeadingComments.Any(), Is.False);
                Assert.That(md.Annotations.Any(), Is.False);
                Assert.That(md.Modifiers.Count, Is.EqualTo(1));
                Assert.That(md.Modifiers[0], Is.EqualTo("public"));
                Assert.That(md.ReturnType.Identifier, Is.EqualTo("ClassTwo"));

                block = md.Body;
                Assert.That(block, Is.Not.Null);
                Assert.That(block.Statements.Any(), Is.False);
            }
        }

        [Test]
        public void ClassWithCommentsIsParsed()
        {
            ParseAndValidate(ClassWithComments);
            ParseAndValidate(ClassWithComments_Formatted);

            void ParseAndValidate(string text)
            {
                var cd = Apex.ParseClass(text);
                Assert.That(cd.Identifier, Is.EqualTo("ClassTwo"));
                Assert.That(cd.Constructors.Count, Is.EqualTo(2));
                Assert.That(cd.Methods.Count, Is.EqualTo(1));

                var cc = cd.Constructors[0];
                Assert.That(cc.Identifier, Is.EqualTo("ClassTwo"));
                Assert.That(cc.LeadingComments.Any(), Is.False);
                Assert.That(cc.Annotations.Any(), Is.False);
                Assert.That(cc.Parameters.Any(), Is.False);
                Assert.That(cc.Modifiers.Count, Is.EqualTo(1));
                Assert.That(cc.Modifiers[0], Is.EqualTo("public"));
                Assert.That(cc.ReturnType.Identifier, Is.EqualTo("ClassTwo"));

                var block = cc.Body;
                Assert.That(block, Is.Not.Null);
                Assert.That(block.Statements.Count, Is.EqualTo(1));
                Assert.That(block.Statements[0].Body, Is.EqualTo("System.debug('Test')"));
                Assert.That(block.Statements[0].LeadingComments.Count, Is.EqualTo(1));
                Assert.That(block.Statements[0].LeadingComments[0].Trim(), Is.EqualTo("constructor"));

                cc = cd.Constructors[1];
                Assert.That(cc.Identifier, Is.EqualTo("ClassTwo"));
                Assert.That(cc.LeadingComments.Any(), Is.False);
                Assert.That(cc.Annotations.Any(), Is.False);
                Assert.That(cc.Modifiers.Count, Is.EqualTo(1));
                Assert.That(cc.Modifiers[0], Is.EqualTo("public"));
                Assert.That(cc.ReturnType.Identifier, Is.EqualTo("ClassTwo"));
                Assert.That(cc.Parameters.Count, Is.EqualTo(1));
                Assert.That(cc.Parameters[0].Type.Identifier, Is.EqualTo("String"));
                Assert.That(cc.Parameters[0].Identifier, Is.EqualTo("vin"));

                block = cc.Body;
                Assert.That(block, Is.Not.Null);
                Assert.That(block.Statements.Any(), Is.False);
                Assert.That(block.InnerComments.Count, Is.EqualTo(2));
                Assert.That(block.InnerComments[0].Trim(), Is.EqualTo("another constructor"));
                Assert.That(block.InnerComments[1].Trim(), Is.EqualTo("with a lot of misplaced comments"));

                var mp = cc.Parameters[0];
                Assert.That(mp.Type.Identifier, Is.EqualTo("String"));
                Assert.That(mp.Type.TypeParameters.Any(), Is.False);
                Assert.That(mp.Identifier, Is.EqualTo("vin"));

                var md = cd.Methods[0];
                Assert.That(md.Identifier, Is.EqualTo("Hello"));
                Assert.That(md.LeadingComments.Count, Is.EqualTo(1));
                CompareIgnoreFormatting(@"
                * This  is a comment line one
                * This is a comment // line two", md.LeadingComments[0]);

                Assert.That(md.Annotations.Any(), Is.False);
                Assert.That(md.Parameters.Any(), Is.False);
                Assert.That(md.Modifiers.Count, Is.EqualTo(1));
                Assert.That(md.Modifiers[0], Is.EqualTo("public"));
                Assert.That(md.ReturnType.Identifier, Is.EqualTo("void"));

                block = md.Body;
                Assert.That(block, Is.Not.Null);
                Assert.That(block.Statements.Count, Is.EqualTo(1));
                Assert.That(block.Statements[0].Body, Is.EqualTo("System.debug('Hello')"));
            }
        }

        [Test]
        public void Demo2IsParsed()
        {
            var cd = Apex.ParseClass(Demo2);
            Assert.That(cd.Identifier, Is.EqualTo("Demo2"));
            Assert.That(cd.Methods.Count, Is.EqualTo(1));

            var md = cd.Methods[0];
            Assert.That(md.Identifier, Is.EqualTo("MethodOne"));
            Assert.That(md.LeadingComments.Any(), Is.False);
            Assert.That(md.Annotations.Any(), Is.False);
            Assert.That(md.Modifiers.Count, Is.EqualTo(1));
            Assert.That(md.Modifiers[0], Is.EqualTo("public"));
            Assert.That(md.ReturnType.Identifier, Is.EqualTo("void"));

            var block = md.Body as BlockSyntax;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(1));

            var ifstmt = block.Statements[0] as IfStatementSyntax;
            Assert.That(ifstmt, Is.Not.Null);
            Assert.That(ifstmt.Expression.ExpressionString, Is.EqualTo("x == 5"));
            Assert.That(ifstmt.ThenStatement, Is.Not.Null);
            Assert.That(ifstmt.ElseStatement, Is.Not.Null);

            block = ifstmt.ThenStatement as BlockSyntax;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(4));
            Assert.That(block.Statements[0].Body, Is.EqualTo("Console.WriteLine(1)"));
            Assert.That(block.Statements[2].Body, Is.EqualTo("Console.WriteLine(2)"));
            Assert.That(block.Statements[3].Body, Is.EqualTo("Console.WriteLine(3)"));

            var innerIf = block.Statements[1] as IfStatementSyntax;
            Assert.That(innerIf, Is.Not.Null);
            Assert.That(innerIf.Expression.ExpressionString, Is.EqualTo("x == 8"));
            Assert.That(innerIf.ThenStatement, Is.Not.Null);
            Assert.That(innerIf.ElseStatement, Is.Null);

            block = innerIf.ThenStatement as BlockSyntax;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(1));
            Assert.That(block.Statements[0].Body, Is.EqualTo("Console.WriteLine(8)"));

            ifstmt = ifstmt.ElseStatement as IfStatementSyntax;
            Assert.That(ifstmt, Is.Not.Null);
            Assert.That(ifstmt.ThenStatement, Is.Not.Null);
            Assert.That(ifstmt.ElseStatement, Is.Not.Null);

            block = ifstmt.ThenStatement as BlockSyntax;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(1));
            Assert.That(block.Statements[0].Body, Is.EqualTo("Console.WriteLine(6)"));

            block = ifstmt.ElseStatement as BlockSyntax;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(1));
            Assert.That(block.Statements[0].Body, Is.EqualTo("Console.WriteLine(7)"));
        }

        [Test(Description = @"SalesForceApexSharp\src\classes\Demo.cls")]
        public void DemoIsParsed()
        {
            var cd = Apex.ParseClass(Demo);
            Assert.That(cd.Identifier, Is.EqualTo("Demo"));
            Assert.That(cd.Methods.Count, Is.EqualTo(1));

            var md = cd.Methods[0];
            Assert.That(md.Identifier, Is.EqualTo("RunContactDemo"));
            Assert.That(md.LeadingComments.Any(), Is.False);
            Assert.That(md.Annotations.Any(), Is.False);
            Assert.That(md.Modifiers.Count, Is.EqualTo(2));
            Assert.That(md.Modifiers[0], Is.EqualTo("public"));
            Assert.That(md.Modifiers[1], Is.EqualTo("static"));
            Assert.That(md.ReturnType.Identifier, Is.EqualTo("void"));

            var block = md.Body as BlockSyntax;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(11));

            var forStmt = block.Statements[4] as ForEachStatementSyntax;
            Assert.That(forStmt, Is.Not.Null);
            Assert.That(forStmt.Type.Identifier, Is.EqualTo("Contact"));
            Assert.That(forStmt.Identifier, Is.EqualTo("c"));
            Assert.That(forStmt.Expression.ExpressionString, Is.EqualTo("contacts"));
            var loopBody = forStmt.Statement as BlockSyntax;
            Assert.That(loopBody, Is.Not.Null);
            Assert.That(loopBody.Statements.Count, Is.EqualTo(2));
            Assert.That(loopBody.Statements[0].Body, Is.EqualTo("System.debug(c.Email)"));
            Assert.That(loopBody.Statements[1].Body, Is.EqualTo("c.Email = 'new@new.com'"));

            var ifStmt = block.Statements[10] as IfStatementSyntax;
            Assert.That(ifStmt, Is.Not.Null);
            Assert.That(ifStmt.ThenStatement, Is.Not.Null);
            Assert.That(ifStmt.ElseStatement, Is.Null);

            block = ifStmt.ThenStatement as BlockSyntax;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(1));
            Assert.That(block.Statements[0].Body, Is.EqualTo("System.debug('Del Worked')"));
        }

        [Test(Description = @"SalesForceApexSharp\src\classes\CustomerDto.cls")]
        public void CustomerDtoIsParsed()
        {
            ParseAndValidate(CustomerDto);
            ParseAndValidate(CustomerDto_Formatted);

            void ParseAndValidate(string text)
            {
                var cd = Apex.ParseClass(text);
                Assert.That(cd.Annotations.Any(), Is.False);
                Assert.That(cd.Identifier, Is.EqualTo("CustomerDto"));
                Assert.That(cd.Modifiers.Count, Is.EqualTo(1));
                Assert.That(cd.Modifiers[0], Is.EqualTo("public"));
                Assert.That(cd.Properties.Count, Is.EqualTo(3));

                var pd = cd.Properties[0];
                Assert.That(pd.Annotations.Any(), Is.False);
                Assert.That(pd.Modifiers.Count, Is.EqualTo(1));
                Assert.That(pd.Modifiers[0], Is.EqualTo("public"));
                Assert.That(pd.Type.Identifier, Is.EqualTo("String"));
                Assert.That(pd.Identifier, Is.EqualTo("make"));

                pd = cd.Properties[1];
                Assert.That(pd.Annotations.Any(), Is.False);
                Assert.That(pd.Modifiers.Count, Is.EqualTo(1));
                Assert.That(pd.Modifiers[0], Is.EqualTo("public"));
                Assert.That(pd.Type.Identifier, Is.EqualTo("String"));
                Assert.That(pd.Identifier, Is.EqualTo("year"));

                pd = cd.Properties[2];
                Assert.That(pd.Annotations.Any(), Is.False);
                Assert.That(pd.Modifiers.Count, Is.EqualTo(1));
                Assert.That(pd.Modifiers[0], Is.EqualTo("public"));
                Assert.That(pd.Type.Identifier, Is.EqualTo("User"));
                Assert.That(pd.Type.Namespaces.Count, Is.EqualTo(1));
                Assert.That(pd.Type.Namespaces[0], Is.EqualTo("CustomerDto"));
                Assert.That(pd.Identifier, Is.EqualTo("user"));

                Assert.That(cd.InnerClasses.Count, Is.EqualTo(1));
                cd = cd.InnerClasses[0];
                Assert.That(cd.Identifier, Is.EqualTo("User"));
                Assert.That(cd.Annotations.Any(), Is.False);
                Assert.That(cd.Modifiers.Count, Is.EqualTo(1));
                Assert.That(cd.Modifiers[0], Is.EqualTo("public"));
                Assert.That(cd.Properties.Count, Is.EqualTo(1));

                pd = cd.Properties[0];
                Assert.That(pd.Annotations.Any(), Is.False);
                Assert.That(pd.Modifiers.Count, Is.EqualTo(1));
                Assert.That(pd.Modifiers[0], Is.EqualTo("public"));
                Assert.That(pd.Type.Identifier, Is.EqualTo("String"));
                Assert.That(pd.Identifier, Is.EqualTo("userName"));
            }
        }

        [Test(Description = @"SalesForceApexSharp\src\classes\ForIfWhile.cls")]
        public void ForIfWhileLoopsAreParsed()
        {
            var cd = Apex.ParseClass(ForIfWhile);
            Assert.That(cd.Annotations.Any(), Is.False);
            Assert.That(cd.Identifier, Is.EqualTo("ForIfWhile"));
            Assert.That(cd.Modifiers.Count, Is.EqualTo(2));
            Assert.That(cd.Modifiers[0], Is.EqualTo("public"));
            Assert.That(cd.Modifiers[1], Is.EqualTo("with sharing"));
            Assert.That(cd.Methods.Count, Is.EqualTo(5));
            Assert.That(cd.Properties.Any(), Is.False);

            var md = cd.Methods[0];
            Assert.That(md.Identifier, Is.EqualTo("MethodIfClean"));
            Assert.That(md.ReturnType.Identifier, Is.EqualTo("void"));
            Assert.That(md.Annotations.Any(), Is.False);
            Assert.That(md.Parameters.Any(), Is.False);
            var block = md.Body as BlockSyntax;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(3));

            md = cd.Methods[1];
            Assert.That(md.Identifier, Is.EqualTo("MethodForTraditional"));
            Assert.That(md.ReturnType.Identifier, Is.EqualTo("void"));
            Assert.That(md.Annotations.Any(), Is.False);
            Assert.That(md.Parameters.Any(), Is.False);
            block = md.Body as BlockSyntax;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(1));

            var forStmt = block.Statements[0] as ForStatementSyntax;
            Assert.That(forStmt, Is.Not.Null);
            Assert.That(forStmt.Declaration, Is.Not.Null);
            Assert.That(forStmt.Declaration.Type.Identifier, Is.EqualTo("Integer"));
            Assert.That(forStmt.Declaration.Variables.Count, Is.EqualTo(2));
            Assert.That(forStmt.Declaration.Variables[0].Identifier, Is.EqualTo("i"));
            Assert.That(forStmt.Declaration.Variables[0].Expression.ExpressionString, Is.EqualTo("0"));
            Assert.That(forStmt.Declaration.Variables[1].Identifier, Is.EqualTo("j"));
            Assert.That(forStmt.Declaration.Variables[1].Expression.ExpressionString, Is.EqualTo("0"));
            Assert.That(forStmt.Condition.ExpressionString, Is.EqualTo("i < 10"));
            Assert.That(forStmt.Incrementors, Is.Not.Null);
            Assert.That(forStmt.Incrementors.Count, Is.EqualTo(1));
            Assert.That(forStmt.Incrementors[0].ExpressionString, Is.EqualTo("i++"));

            block = forStmt.Statement as BlockSyntax;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(1));
            Assert.That(block.Statements[0].Body, Is.EqualTo("System.debug (i + 1)"));

            md = cd.Methods[2];
            Assert.That(md.Identifier, Is.EqualTo("MethodForIteration"));
            Assert.That(md.ReturnType.Identifier, Is.EqualTo("void"));
            Assert.That(md.Annotations.Any(), Is.False);
            Assert.That(md.Parameters.Any(), Is.False);
            block = md.Body as BlockSyntax;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(2));

            var forEachStmt = block.Statements[1] as ForEachStatementSyntax;
            Assert.That(forEachStmt, Is.Not.Null);
            Assert.That(forEachStmt.Type.Identifier, Is.EqualTo("Integer"));
            Assert.That(forEachStmt.Identifier, Is.EqualTo("i"));
            Assert.That(forEachStmt.Expression.ExpressionString, Is.EqualTo("myInts"));
            block = forEachStmt.Statement as BlockSyntax;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(1));
            Assert.That(block.Statements[0].Body, Is.EqualTo("System.debug (i)"));

            md = cd.Methods[3];
            Assert.That(md.Identifier, Is.EqualTo("MethodDo"));
            Assert.That(md.ReturnType.Identifier, Is.EqualTo("void"));
            Assert.That(md.Annotations.Any(), Is.False);
            Assert.That(md.Parameters.Any(), Is.False);
            block = md.Body as BlockSyntax;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(2));

            md = cd.Methods[4];
            Assert.That(md.Identifier, Is.EqualTo("MethodWhile"));
            Assert.That(md.ReturnType.Identifier, Is.EqualTo("void"));
            Assert.That(md.Annotations.Any(), Is.False);
            Assert.That(md.Parameters.Any(), Is.False);
            block = md.Body as BlockSyntax;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(2));
        }

        [Test(Description = @"SalesForceApexSharp\src\classes\DataAccessDemo.cls")]
        public void DataAccessDemoIsParsed()
        {
            var cd = Apex.ParseClass(DataAccessDemo);
            Assert.That(cd.Annotations.Any(), Is.False);
            Assert.That(cd.Identifier, Is.EqualTo("DataAccessDemo"));
            Assert.That(cd.Modifiers.Count, Is.EqualTo(2));
            Assert.That(cd.Modifiers[0], Is.EqualTo("public"));
            Assert.That(cd.Modifiers[1], Is.EqualTo("with sharing"));
            Assert.That(cd.Constructors.Count, Is.EqualTo(1));
            Assert.That(cd.Methods.Count, Is.EqualTo(1));
            Assert.That(cd.Properties.Any(), Is.False);
            Assert.That(cd.Fields.Count, Is.EqualTo(1));

            var fd = cd.Fields[0];
            Assert.That(fd.Annotations.Any(), Is.False);
            Assert.That(fd.LeadingComments.Any(), Is.False);
            Assert.That(fd.Modifiers.Count, Is.EqualTo(1));
            Assert.That(fd.Modifiers[0], Is.EqualTo("private"));
            Assert.That(fd.Type.Identifier, Is.EqualTo("DataAccessLayerI"));
            Assert.That(fd.Fields.Count, Is.EqualTo(1));
            Assert.That(fd.Fields[0].Identifier, Is.EqualTo("dl"));

            var cc = cd.Constructors[0];
            Assert.That(cc.Identifier, Is.EqualTo("DataAccessDemo"));
            Assert.That(cc.ReturnType.Identifier, Is.EqualTo("DataAccessDemo"));
            Assert.That(cc.Annotations.Any(), Is.False);
            Assert.That(cc.Parameters.Any(), Is.False);
            Assert.That(cc.Modifiers.Count, Is.EqualTo(1));
            Assert.That(cc.Modifiers[0], Is.EqualTo("public"));

            var block = cc.Body;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(1));

            var ifstmt = block.Statements[0] as IfStatementSyntax;
            Assert.That(ifstmt, Is.Not.Null);
            Assert.That(ifstmt.ThenStatement as BlockSyntax, Is.Not.Null);
            Assert.That(ifstmt.ElseStatement as BlockSyntax, Is.Not.Null);

            var md = cd.Methods[0];
            Assert.That(md.Identifier, Is.EqualTo("UpdateContactEmailAddress"));
            Assert.That(md.ReturnType.Identifier, Is.EqualTo("String"));
            Assert.That(md.Annotations.Any(), Is.False);
            Assert.That(md.Modifiers.Count, Is.EqualTo(1));
            Assert.That(md.Modifiers[0], Is.EqualTo("public"));
            Assert.That(md.Parameters.Count, Is.EqualTo(3));
        }

        [Test(Description = @"SalesForceApexSharp\src\classes\PropertyAndField.cls")]
        public void PropertyAndFieldIsParsed()
        {
            var cd = Apex.ParseClass(PropertyAndField);
            Assert.That(cd.Identifier, Is.EqualTo("PropertyAndField"));
            Assert.That(cd.LeadingComments.Count, Is.EqualTo(1));
            Assert.That(cd.LeadingComments[0].Trim(), Is.EqualTo("ClassDeclaration"));
            Assert.That(cd.Methods.Count, Is.EqualTo(1));
            Assert.That(cd.Properties.Count, Is.EqualTo(3));
            Assert.That(cd.Fields.Count, Is.EqualTo(8));

            var pd = cd.Properties[2];
            Assert.That(pd.Identifier, Is.EqualTo("DateTimeGetSetArray"));
            Assert.That(pd.Type.Identifier, Is.EqualTo("Datetime"));
            Assert.That(pd.Type.TypeParameters.Any(), Is.False);
            Assert.That(pd.Type.IsArray, Is.True);
            Assert.That(pd.Getter, Is.Not.Null);
            Assert.That(pd.Setter, Is.Not.Null);

            var fd = cd.Fields[2];
            Assert.That(fd.Fields[0].Identifier, Is.EqualTo("DateTimeList"));
            Assert.That(fd.Type.Identifier, Is.EqualTo("List"));
            Assert.That(fd.Type.TypeParameters.Count, Is.EqualTo(1));
            Assert.That(fd.Type.TypeParameters[0].Identifier, Is.EqualTo("Datetime"));
            Assert.That(fd.Type.IsArray, Is.False);
            Assert.That(fd.Fields[0].Expression.ExpressionString, Is.EqualTo("new List<Datetime>()"));

            fd = cd.Fields[3];
            Assert.That(fd.Annotations.Any(), Is.False);
            Assert.That(fd.Fields[0].Identifier, Is.EqualTo("DateTimeArrary"));
            Assert.That(fd.Type.Identifier, Is.EqualTo("Datetime"));
            Assert.That(fd.Type.TypeParameters.Any(), Is.False);
            Assert.That(fd.Type.IsArray, Is.True);
            Assert.That(fd.Modifiers.Count, Is.EqualTo(1));
            Assert.That(fd.Modifiers[0], Is.EqualTo("public"));
            Assert.That(fd.Fields[0].Expression.ExpressionString, Is.EqualTo("new Datetime[5]"));

            fd = cd.Fields[7];
            Assert.That(fd.Annotations.Any(), Is.False);
            Assert.That(fd.Fields[0].Identifier, Is.EqualTo("NameStaticFinal"));
            Assert.That(fd.Type.Identifier, Is.EqualTo("String"));
            Assert.That(fd.Type.TypeParameters.Any(), Is.False);
            Assert.That(fd.Type.IsArray, Is.False);
            Assert.That(fd.Modifiers.Count, Is.EqualTo(3));
            Assert.That(fd.Modifiers[0], Is.EqualTo("public"));
            Assert.That(fd.Modifiers[1], Is.EqualTo("static"));
            Assert.That(fd.Modifiers[2], Is.EqualTo("final"));
            Assert.That(fd.Fields[0].Expression.ExpressionString, Is.EqualTo("'jay'"));

            var md = cd.Methods[0];
            Assert.That(md.Identifier, Is.EqualTo("MethodOne"));
            Assert.That(md.ReturnType.Identifier, Is.EqualTo("void"));
            Assert.That(md.Annotations.Any(), Is.False);
            Assert.That(md.Parameters.Any(), Is.False);
            Assert.That(md.Modifiers.Count, Is.EqualTo(1));
            Assert.That(md.Modifiers[0], Is.EqualTo("public"));

            var block = md.Body;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(8));
        }

        [Test(Description = @"SalesForceApexSharp\src\classes\SoqlDemo.cls")]
        public void SoqlDemoIsParsed()
        {
            var soql = Apex.ParseClass(SoqlDemo);
            Assert.That(soql.Methods.Count, Is.EqualTo(1));
            Assert.That(soql.Methods[0].ReturnType.Identifier, Is.EqualTo("void"));
            Assert.That(soql.Methods[0].Identifier, Is.EqualTo("CrudExample"));
        }

        [Test(Description = @"SalesForceApexSharp\src\classes\ClassAbstract.cls")]
        public void ClassAbstractIsParsed()
        {
            var cd = Apex.ParseClass(ClassAbstract);
            Assert.That(cd.Identifier, Is.EqualTo("ClassAbstract"));
            Assert.That(cd.Modifiers.Count, Is.EqualTo(2));
            Assert.That(cd.Modifiers[0], Is.EqualTo("public"));
            Assert.That(cd.Modifiers[1], Is.EqualTo("abstract"));
        }

        [Test(Description = @"SalesForceApexSharp\src\classes\ClassEnum.cls")]
        public void ClassEnumIsParsed()
        {
            var ed = Apex.ParseFile(ClassEnum) as EnumDeclarationSyntax;
            Assert.That(ed.Identifier, Is.EqualTo("ClassEnum"));
            Assert.That(ed.Modifiers.Count, Is.EqualTo(1));
            Assert.That(ed.Modifiers[0], Is.EqualTo("public"));

            Assert.That(ed.Members.Count, Is.EqualTo(3));
            Assert.That(ed.Members[0].Identifier, Is.EqualTo("America"));
            Assert.That(ed.Members[1].Identifier, Is.EqualTo("Canada"));
            Assert.That(ed.Members[2].Identifier, Is.EqualTo("Russia"));
        }

        [Test(Description = @"SalesForceApexSharp\src\classes\ClassException.cls")]
        public void ClassExceptionIsParsed()
        {
            var cd = Apex.ParseClass(ClassException);
            Assert.That(cd.Identifier, Is.EqualTo("ClassException"));
            Assert.That(cd.Modifiers.Count, Is.EqualTo(1));
            Assert.That(cd.Modifiers[0], Is.EqualTo("public"));
            Assert.That(cd.BaseType.Identifier, Is.EqualTo("Exception"));
        }

        [Test(Description = @"SalesForceApexSharp\src\classes\ClassGlobal.cls")]
        public void ClassGlobalIsParsed()
        {
            var cd = Apex.ParseClass(ClassGlobal);
            Assert.That(cd.Identifier, Is.EqualTo("ClassGlobal"));
            Assert.That(cd.Modifiers.Count, Is.EqualTo(1));
            Assert.That(cd.Modifiers[0], Is.EqualTo("global"));
        }

        [Test(Description = @"SalesForceApexSharp\src\classes\ClassInterface.cls")]
        public void ClassInterfaceIsParsed()
        {
            var cd = Apex.ParseClass(ClassInterface);
            Assert.That(cd.Identifier, Is.EqualTo("ClassInterface"));
            Assert.That(cd.Modifiers.Count, Is.EqualTo(1));
            Assert.That(cd.Modifiers[0], Is.EqualTo("public"));
            Assert.That(cd.Interfaces.Count, Is.EqualTo(1));
            Assert.That(cd.Interfaces[0].Identifier, Is.EqualTo("IClassInterface"));

            Assert.That(cd.Methods.Count, Is.EqualTo(2));
            Assert.That(cd.Methods[0].ReturnType.Identifier, Is.EqualTo("ID"));
            Assert.That(cd.Methods[0].Identifier, Is.EqualTo("GetId"));
            Assert.That(cd.Methods[0].Body.Statements.Count, Is.EqualTo(1));
            Assert.That(cd.Methods[1].ReturnType.Identifier, Is.EqualTo("String"));
            Assert.That(cd.Methods[1].Identifier, Is.EqualTo("GetName"));
            Assert.That(cd.Methods[0].Body.Statements.Count, Is.EqualTo(1));
        }

        [Test(Description = @"SalesForceApexSharp\src\classes\ClassInternal.cls")]
        public void ClassInternalIsParsed()
        {
            var cd = Apex.ParseClass(ClassInternal);
            Assert.That(cd.Identifier, Is.EqualTo("ClassInternal"));
            Assert.That(cd.Modifiers.Count, Is.EqualTo(2));
            Assert.That(cd.Modifiers[0], Is.EqualTo("public"));
            Assert.That(cd.Modifiers[1], Is.EqualTo("with sharing"));
            Assert.That(cd.InnerClasses.Count, Is.EqualTo(2));
            Assert.That(cd.InnerClasses[0].Identifier, Is.EqualTo("InternalClassOne"));
            Assert.That(cd.InnerClasses[1].Identifier, Is.EqualTo("InternalClassTwo"));
        }

        [Test(Description = @"SalesForceApexSharp\src\classes\ClassRest.cls")]
        public void ClassRestIsParsed()
        {
            var cd = Apex.ParseClass(ClassRest);
            Assert.That(cd.Identifier, Is.EqualTo("ClassRest"));
            Assert.That(cd.Modifiers.Count, Is.EqualTo(1));
            Assert.That(cd.Modifiers[0], Is.EqualTo("global"));
            Assert.That(cd.Methods.Count, Is.EqualTo(5));
            Assert.That(cd.Annotations.Count, Is.EqualTo(1));
            Assert.That(cd.Annotations[0].Identifier, Is.EqualTo("RestResource"));
            Assert.That(cd.Annotations[0].Parameters, Is.EqualTo("urlMapping='/api/v1/RestDemo'"));

            Assert.That(cd.Methods[0].Annotations.Count, Is.EqualTo(1));
            Assert.That(cd.Methods[0].Annotations[0].Identifier, Is.EqualTo("HttpDelete"));
            Assert.That(cd.Methods[0].Identifier, Is.EqualTo("DoDelete"));
            Assert.That(cd.Methods[0].ReturnType.Identifier, Is.EqualTo("void"));

            Assert.That(cd.Methods[1].Annotations.Count, Is.EqualTo(1));
            Assert.That(cd.Methods[1].Annotations[0].Identifier, Is.EqualTo("HttpPost"));
            Assert.That(cd.Methods[1].Identifier, Is.EqualTo("Post"));
            Assert.That(cd.Methods[1].ReturnType.Identifier, Is.EqualTo("void"));

            Assert.That(cd.Methods[2].Annotations.Count, Is.EqualTo(1));
            Assert.That(cd.Methods[2].Annotations[0].Identifier, Is.EqualTo("HttpGet"));
            Assert.That(cd.Methods[2].Identifier, Is.EqualTo("Get"));
            Assert.That(cd.Methods[2].ReturnType.Identifier, Is.EqualTo("String"));

            Assert.That(cd.Methods[3].Annotations.Count, Is.EqualTo(1));
            Assert.That(cd.Methods[3].Annotations[0].Identifier, Is.EqualTo("HttpPatch"));
            Assert.That(cd.Methods[3].Identifier, Is.EqualTo("Patch"));
            Assert.That(cd.Methods[3].ReturnType.Identifier, Is.EqualTo("void"));

            Assert.That(cd.Methods[4].Annotations.Count, Is.EqualTo(1));
            Assert.That(cd.Methods[4].Annotations[0].Identifier, Is.EqualTo("HttpPut"));
            Assert.That(cd.Methods[4].Identifier, Is.EqualTo("Put"));
            Assert.That(cd.Methods[4].ReturnType.Identifier, Is.EqualTo("void"));
        }

        [Test(Description = @"SalesForceApexSharp\src\classes\ClassUnitTest.cls")]
        public void ClassUnitTestIsParsed()
        {
            var cd = Apex.ParseClass(ClassUnitTest);
            Assert.That(cd.Identifier, Is.EqualTo("ClassUnitTest"));
            Assert.That(cd.Modifiers.Count, Is.EqualTo(1));
            Assert.That(cd.Modifiers[0], Is.EqualTo("public"));
            Assert.That(cd.Methods.Count, Is.EqualTo(7));
            Assert.That(cd.Annotations.Count, Is.EqualTo(1));
            Assert.That(cd.Annotations[0].Identifier, Is.EqualTo("IsTest"));

            Assert.That(cd.Methods[0].Annotations.Count, Is.EqualTo(1));
            Assert.That(cd.Methods[0].Annotations[0].Identifier, Is.EqualTo("TestSetup"));
            Assert.That(cd.Methods[0].Identifier, Is.EqualTo("Setup"));
            Assert.That(cd.Methods[0].ReturnType.Identifier, Is.EqualTo("void"));

            Assert.That(cd.Methods[1].Annotations.Count, Is.EqualTo(1));
            Assert.That(cd.Methods[1].Annotations[0].Identifier, Is.EqualTo("IsTest"));
            Assert.That(cd.Methods[1].Identifier, Is.EqualTo("AssertTrue"));
            Assert.That(cd.Methods[1].ReturnType.Identifier, Is.EqualTo("void"));

            Assert.That(cd.Methods[2].Annotations.Count, Is.EqualTo(1));
            Assert.That(cd.Methods[2].Annotations[0].Identifier, Is.EqualTo("IsTest"));
            Assert.That(cd.Methods[2].Identifier, Is.EqualTo("AssertEquals"));
            Assert.That(cd.Methods[2].ReturnType.Identifier, Is.EqualTo("void"));

            Assert.That(cd.Methods[3].Annotations.Count, Is.EqualTo(1));
            Assert.That(cd.Methods[3].Annotations[0].Identifier, Is.EqualTo("IsTest"));
            Assert.That(cd.Methods[3].Identifier, Is.EqualTo("AssertNotEquals"));
            Assert.That(cd.Methods[3].ReturnType.Identifier, Is.EqualTo("void"));

            Assert.That(cd.Methods[4].Annotations.Any(), Is.False);
            Assert.That(cd.Methods[4].Modifiers.Count, Is.EqualTo(3));
            Assert.That(cd.Methods[4].Modifiers[0], Is.EqualTo("testMethod"));
            Assert.That(cd.Methods[4].Modifiers[1], Is.EqualTo("public"));
            Assert.That(cd.Methods[4].Modifiers[2], Is.EqualTo("static"));
            Assert.That(cd.Methods[4].Identifier, Is.EqualTo("AssertNew"));
            Assert.That(cd.Methods[4].ReturnType.Identifier, Is.EqualTo("void"));

            Assert.That(cd.Methods[5].Annotations.Any(), Is.False);
            Assert.That(cd.Methods[5].Modifiers.Count, Is.EqualTo(3));
            Assert.That(cd.Methods[5].Modifiers[0], Is.EqualTo("static"));
            Assert.That(cd.Methods[5].Modifiers[1], Is.EqualTo("testMethod"));
            Assert.That(cd.Methods[5].Modifiers[2], Is.EqualTo("public"));
            Assert.That(cd.Methods[5].Identifier, Is.EqualTo("AssertEqualsNew"));
            Assert.That(cd.Methods[5].ReturnType.Identifier, Is.EqualTo("void"));

            Assert.That(cd.Methods[6].Annotations.Any(), Is.False);
            Assert.That(cd.Methods[6].Modifiers.Count, Is.EqualTo(3));
            Assert.That(cd.Methods[6].Modifiers[0], Is.EqualTo("static"));
            Assert.That(cd.Methods[6].Modifiers[1], Is.EqualTo("public"));
            Assert.That(cd.Methods[6].Modifiers[2], Is.EqualTo("testMethod"));
            Assert.That(cd.Methods[6].Identifier, Is.EqualTo("AssertNotEqualsNew"));
            Assert.That(cd.Methods[6].ReturnType.Identifier, Is.EqualTo("void"));
        }

        [Test(Description = @"SalesForceApexSharp\src\classes\ClassUnitTestSeeAllData.cls")]
        public void ClassUnitTestSeeAllDataIsParsed()
        {
            var cd = Apex.ParseClass(ClassUnitTestSeeAllData);
            Assert.That(cd.Identifier, Is.EqualTo("ClassUnitTestSeeAllData"));
            Assert.That(cd.Annotations.Count, Is.EqualTo(1));
            Assert.That(cd.Annotations[0].Identifier, Is.EqualTo("IsTest"));
            Assert.That(cd.Annotations[0].Parameters, Is.EqualTo("SeeAllData=true"));
            Assert.That(cd.Modifiers.Count, Is.EqualTo(1));
            Assert.That(cd.Modifiers[0], Is.EqualTo("public"));
        }

        [Test(Description = @"SalesForceApexSharp\src\classes\ClassVirtual.cls")]
        public void ClassVirtualIsParsed()
        {
            var cd = Apex.ParseClass(ClassVirtual);
            Assert.That(cd.Identifier, Is.EqualTo("ClassVirtual"));
            Assert.That(cd.Annotations.Count, Is.EqualTo(0));
            Assert.That(cd.Modifiers.Count, Is.EqualTo(2));
            Assert.That(cd.Modifiers[0], Is.EqualTo("public"));
            Assert.That(cd.Modifiers[1], Is.EqualTo("virtual"));
        }

        [Test(Description = @"SalesForceApexSharp\src\classes\ClassWithOutSharing.cls")]
        public void ClassWithOutSharingIsParsed()
        {
            var cd = Apex.ParseClass(ClassWithOutSharing);
            Assert.That(cd.Identifier, Is.EqualTo("ClassWithOutSharing"));
            Assert.That(cd.Modifiers.Count, Is.EqualTo(2));
            Assert.That(cd.Modifiers[0], Is.EqualTo("public"));
            Assert.That(cd.Modifiers[1], Is.EqualTo("without sharing"));
        }

        [Test(Description = @"SalesForceApexSharp\src\classes\ClassWithSharing.cls")]
        public void ClassWithSharingIsParsed()
        {
            var cd = Apex.ParseClass(ClassWithSharing);
            Assert.That(cd.Identifier, Is.EqualTo("ClassWithSharing"));
            Assert.That(cd.Modifiers.Count, Is.EqualTo(2));
            Assert.That(cd.Modifiers[0], Is.EqualTo("public"));
            Assert.That(cd.Modifiers[1], Is.EqualTo("with sharing"));
        }

        [Test(Description = @"SalesForceApexSharp\src\classes\ExceptionDemo.cls")]
        public void ExceptionDemoIsParsed()
        {
            var cd = Apex.ParseClass(ExceptionDemo);
            Assert.That(cd.Identifier, Is.EqualTo("ExceptionDemo"));
            Assert.That(cd.Modifiers.Count, Is.EqualTo(1));
            Assert.That(cd.Modifiers[0], Is.EqualTo("public"));
            Assert.That(cd.Methods.Count, Is.EqualTo(2));

            var md = cd.Methods[0];
            Assert.That(md.Body, Is.Not.Null);
            Assert.That(md.Body.Statements.Count, Is.EqualTo(1));

            var ts = md.Body.Statements[0] as TryStatementSyntax;
            Assert.That(ts, Is.Not.Null);
            Assert.That(ts.Block, Is.Not.Null);
            Assert.That(ts.Block.Statements.Count, Is.EqualTo(1));
            Assert.That(ts.Catches.Count, Is.EqualTo(1));

            var cc = ts.Catches[0];
            Assert.That(cc.Type.Identifier, Is.EqualTo("MathException"));
            Assert.That(cc.Identifier, Is.EqualTo("e"));
            Assert.That(cc.Block, Is.Not.Null);
            Assert.That(cc.Block.Statements.Count, Is.EqualTo(1));

            var fc = ts.Finally;
            Assert.That(fc, Is.Not.Null);
            Assert.That(fc.Block, Is.Not.Null);
            Assert.That(fc.Block.Statements.Count, Is.EqualTo(1));
        }

        [Test(Description = @"SalesForceApexSharp\src\classes\ForIfWhile.cls")]
        public void ForIfWhile2AreParsed()
        {
            var cd = Apex.ParseClass(ForIfWhile2);
            Assert.That(cd.Annotations.Any(), Is.False);
            Assert.That(cd.Identifier, Is.EqualTo("ForIfWhile"));
            Assert.That(cd.Modifiers.Count, Is.EqualTo(1));
            Assert.That(cd.Modifiers[0], Is.EqualTo("public"));
            Assert.That(cd.Methods.Count, Is.EqualTo(7));
            Assert.That(cd.Properties.Any(), Is.False);

            var md = cd.Methods[0];
            Assert.That(md.Identifier, Is.EqualTo("MethodIfClean"));
            Assert.That(md.ReturnType.Identifier, Is.EqualTo("void"));
            Assert.That(md.Annotations.Any(), Is.False);
            Assert.That(md.Parameters.Count, Is.EqualTo(1));
            Assert.That(md.Parameters[0].Identifier, Is.EqualTo("place"));
            Assert.That(md.Parameters[0].Type.Identifier, Is.EqualTo("Integer"));
            var block = md.Body as BlockSyntax;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(2));

            md = cd.Methods[1];
            Assert.That(md.Identifier, Is.EqualTo("MethodForTraditional"));
            Assert.That(md.ReturnType.Identifier, Is.EqualTo("void"));
            Assert.That(md.Annotations.Any(), Is.False);
            Assert.That(md.Parameters.Any(), Is.False);
            block = md.Body as BlockSyntax;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(1));

            var forStmt = block.Statements[0] as ForStatementSyntax;
            Assert.That(forStmt, Is.Not.Null);
            Assert.That(forStmt.Declaration, Is.Not.Null);
            Assert.That(forStmt.Declaration.Type.Identifier, Is.EqualTo("Integer"));
            Assert.That(forStmt.Declaration.Variables.Count, Is.EqualTo(1));
            Assert.That(forStmt.Declaration.Variables[0].Identifier, Is.EqualTo("i"));
            Assert.That(forStmt.Declaration.Variables[0].Expression.ExpressionString, Is.EqualTo("0"));
            Assert.That(forStmt.Condition.ExpressionString, Is.EqualTo("i < 10"));
            Assert.That(forStmt.Incrementors, Is.Not.Null);
            Assert.That(forStmt.Incrementors.Count, Is.EqualTo(1));
            Assert.That(forStmt.Incrementors[0].ExpressionString, Is.EqualTo("i++"));

            block = forStmt.Statement as BlockSyntax;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(1));
            Assert.That(block.Statements[0].Body, Is.EqualTo("System.debug (i + 1)"));

            md = cd.Methods[2];
            Assert.That(md.Identifier, Is.EqualTo("MethodForIteration"));
            Assert.That(md.ReturnType.Identifier, Is.EqualTo("void"));
            Assert.That(md.Annotations.Any(), Is.False);
            Assert.That(md.Parameters.Any(), Is.False);
            block = md.Body as BlockSyntax;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(2));

            var forEachStmt = block.Statements[1] as ForEachStatementSyntax;
            Assert.That(forEachStmt, Is.Not.Null);
            Assert.That(forEachStmt.Type.Identifier, Is.EqualTo("Integer"));
            Assert.That(forEachStmt.Identifier, Is.EqualTo("myInt"));
            Assert.That(forEachStmt.Expression.ExpressionString, Is.EqualTo("myInts"));
            block = forEachStmt.Statement as BlockSyntax;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(1));
            Assert.That(block.Statements[0].Body, Is.EqualTo("System.debug (myInt)"));

            md = cd.Methods[3];
            Assert.That(md.Identifier, Is.EqualTo("MethodDo"));
            Assert.That(md.ReturnType.Identifier, Is.EqualTo("void"));
            Assert.That(md.Annotations.Any(), Is.False);
            Assert.That(md.Parameters.Any(), Is.False);
            block = md.Body as BlockSyntax;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(2));

            md = cd.Methods[4];
            Assert.That(md.Identifier, Is.EqualTo("MethodWhile"));
            Assert.That(md.ReturnType.Identifier, Is.EqualTo("void"));
            Assert.That(md.Annotations.Any(), Is.False);
            Assert.That(md.Parameters.Any(), Is.False);
            block = md.Body as BlockSyntax;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(2));

            md = cd.Methods[5];
            Assert.That(md.Identifier, Is.EqualTo("ForLoopTest"));
            Assert.That(md.ReturnType.Identifier, Is.EqualTo("void"));
            Assert.That(md.Annotations.Any(), Is.False);
            Assert.That(md.Parameters.Any(), Is.False);
            block = md.Body as BlockSyntax;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(1));

            md = cd.Methods[6];
            Assert.That(md.Identifier, Is.EqualTo("GetContact"));
            Assert.That(md.ReturnType.Identifier, Is.EqualTo("String"));
            Assert.That(md.Annotations.Any(), Is.False);
            Assert.That(md.Parameters.Count, Is.EqualTo(1));
            block = md.Body as BlockSyntax;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(1));
        }

        [Test(Description = @"SalesForceApexSharp\src\classes\GetSetDemo.cls")]
        public void GetSetDemoIsParsed()
        {
            var cd = Apex.ParseClass(GetSetDemo);
            Assert.That(cd.Identifier, Is.EqualTo("GetSetDemo"));
            Assert.That(cd.Modifiers.Count, Is.EqualTo(1));
            Assert.That(cd.Modifiers[0], Is.EqualTo("public"));
            Assert.That(cd.Methods.Count, Is.EqualTo(0));
            Assert.That(cd.Properties.Count, Is.EqualTo(11));
            Assert.That(cd.Fields.Count, Is.EqualTo(3));
        }

        [Test(Description = @"SalesForceApexSharp\src\classes\IClassInterface.cls")]
        public void IClassInterfaceIsParsed()
        {
            var cd = Apex.ParseClass(IClassInterface) as InterfaceDeclarationSyntax;
            Assert.That(cd, Is.Not.Null);
            Assert.That(cd.Identifier, Is.EqualTo("IClassInterface"));
            Assert.That(cd.IsInterface, Is.True);
            Assert.That(cd.Modifiers.Count, Is.EqualTo(1));
            Assert.That(cd.Modifiers[0], Is.EqualTo("public"));
            Assert.That(cd.Methods.Count, Is.EqualTo(1));
            Assert.That(cd.Methods[0].IsAbstract, Is.True);
        }

        [Test(Description = @"SalesForceApexSharp\src\classes\IClassInterfaceExt.cls")]
        public void IClassInterfaceExtIsParsed()
        {
            var cd = Apex.ParseClass(IClassInterfaceExt) as InterfaceDeclarationSyntax;
            Assert.That(cd, Is.Not.Null);
            Assert.That(cd.Identifier, Is.EqualTo("IClassInterfaceExt"));
            Assert.That(cd.IsInterface, Is.True);
            Assert.That(cd.Modifiers.Count, Is.EqualTo(1));
            Assert.That(cd.Modifiers[0], Is.EqualTo("public"));
            Assert.That(cd.Methods.Count, Is.EqualTo(1));
        }

        [Test(Description = @"SalesForceApexSharp\src\classes\JsonExample.cls")]
        public void JsonExampleIsParsed()
        {
            var cd = Apex.ParseClass(JsonExample);
            Assert.That(cd.Identifier, Is.EqualTo("JsonExample"));
            Assert.That(cd.IsInterface, Is.False);
            Assert.That(cd.Modifiers.Count, Is.EqualTo(1));
            Assert.That(cd.Modifiers[0], Is.EqualTo("public"));
            Assert.That(cd.Methods.Count, Is.EqualTo(1));
            Assert.That(cd.Methods[0].Identifier, Is.EqualTo("JsonExampleMethod"));
            Assert.That(cd.Methods[0].Body.Statements.Count, Is.EqualTo(3));
        }

        [Test(Description = @"SalesForceApexSharp\src\classes\ListAndArrayDemo.cls")] //, Ignore("TODO: array and list initializers")]
        public void ListAndArrayDemoIsParsed()
        {
            var cd = Apex.ParseClass(ListAndArrayDemo);
            Assert.That(cd.Identifier, Is.EqualTo("ListAndArrayDemo"));
            Assert.That(cd.Modifiers.Count, Is.EqualTo(1));
            Assert.That(cd.Modifiers[0], Is.EqualTo("public"));
            Assert.That(cd.Fields.Count, Is.EqualTo(2));
            Assert.That(cd.Methods.Count, Is.EqualTo(1));
            Assert.That(cd.Methods[0].Identifier, Is.EqualTo("Method"));
            Assert.That(cd.Methods[0].Body.Statements.Count, Is.EqualTo(2));
        }

        [Test(Description = @"SalesForceApexSharp\src\classes\MethodAndConstructor.cls")]
        public void MethodAndConstructorIsParsed()
        {
            var cd = Apex.ParseClass(MethodAndConstructor);
            Assert.That(cd.Identifier, Is.EqualTo("MethodAndConstructor"));
            Assert.That(cd.Modifiers.Count, Is.EqualTo(2));
            Assert.That(cd.Modifiers[0], Is.EqualTo("global"));
            Assert.That(cd.Modifiers[1], Is.EqualTo("abstract"));
            Assert.That(cd.Constructors.Count, Is.EqualTo(2));
            Assert.That(cd.Methods.Count, Is.EqualTo(17));
        }

        [Test(Description = @"SalesForceApexSharp\src\classes\PrimitiveTypes.cls")]
        public void PrimitiveTypesIsParsed()
        {
            var cd = Apex.ParseClass(PrimitiveTypes);
            Assert.That(cd.Identifier, Is.EqualTo("PrimitiveTypes"));
            Assert.That(cd.Modifiers.Count, Is.EqualTo(1));
            Assert.That(cd.Modifiers[0], Is.EqualTo("public"));
            Assert.That(cd.Fields.Count, Is.EqualTo(11));
            Assert.That(cd.Methods.Count, Is.EqualTo(1));
            Assert.That(cd.Methods[0].Identifier, Is.EqualTo("DemoMethod"));
            Assert.That(cd.Methods[0].Body.Statements.Count, Is.EqualTo(2));
        }

        [Test(Description = @"SalesForceApexSharp\src\classes\PropertyAndField.cls")]
        public void PropertyAndField2IsParsed()
        {
            var cd = Apex.ParseClass(PropertyAndField2);
            Assert.That(cd.Identifier, Is.EqualTo("PropertyAndField"));
            Assert.That(cd.LeadingComments.Count, Is.EqualTo(0));
            Assert.That(cd.Methods.Count, Is.EqualTo(1));
            Assert.That(cd.Properties.Count, Is.EqualTo(3));
            Assert.That(cd.Fields.Count, Is.EqualTo(9));

            var pd = cd.Properties[2];
            Assert.That(pd.Identifier, Is.EqualTo("DateTimeGetSetArray"));
            Assert.That(pd.Type.Identifier, Is.EqualTo("Datetime"));
            Assert.That(pd.Type.TypeParameters.Any(), Is.False);
            Assert.That(pd.Type.IsArray, Is.True);
            Assert.That(pd.Getter, Is.Not.Null);
            Assert.That(pd.Setter, Is.Not.Null);

            var fd = cd.Fields[3];
            Assert.That(fd.Fields[0].Identifier, Is.EqualTo("DateTimeList"));
            Assert.That(fd.Type.Identifier, Is.EqualTo("List"));
            Assert.That(fd.Type.TypeParameters.Count, Is.EqualTo(1));
            Assert.That(fd.Type.TypeParameters[0].Identifier, Is.EqualTo("Datetime"));
            Assert.That(fd.Type.IsArray, Is.False);
            Assert.That(fd.Fields[0].Expression.ExpressionString, Is.EqualTo("new List<Datetime>()"));

            fd = cd.Fields[4];
            Assert.That(fd.Annotations.Any(), Is.False);
            Assert.That(fd.Fields[0].Identifier, Is.EqualTo("DateTimeArray"));
            Assert.That(fd.Type.Identifier, Is.EqualTo("Datetime"));
            Assert.That(fd.Type.TypeParameters.Any(), Is.False);
            Assert.That(fd.Type.IsArray, Is.True);
            Assert.That(fd.Modifiers.Count, Is.EqualTo(1));
            Assert.That(fd.Modifiers[0], Is.EqualTo("public"));
            Assert.That(fd.Fields[0].Expression.ExpressionString, Is.EqualTo("new Datetime[5]"));

            fd = cd.Fields[8];
            Assert.That(fd.Annotations.Any(), Is.False);
            Assert.That(fd.Fields[0].Identifier, Is.EqualTo("NameStaticFinal"));
            Assert.That(fd.Type.Identifier, Is.EqualTo("String"));
            Assert.That(fd.Type.TypeParameters.Any(), Is.False);
            Assert.That(fd.Type.IsArray, Is.False);
            Assert.That(fd.Modifiers.Count, Is.EqualTo(3));
            Assert.That(fd.Modifiers[0], Is.EqualTo("public"));
            Assert.That(fd.Modifiers[1], Is.EqualTo("static"));
            Assert.That(fd.Modifiers[2], Is.EqualTo("final"));
            Assert.That(fd.Fields[0].Expression.ExpressionString, Is.EqualTo("'jay'"));

            var md = cd.Methods[0];
            Assert.That(md.Identifier, Is.EqualTo("MethodOne"));
            Assert.That(md.ReturnType.Identifier, Is.EqualTo("void"));
            Assert.That(md.Annotations.Any(), Is.False);
            Assert.That(md.Parameters.Any(), Is.False);
            Assert.That(md.Modifiers.Count, Is.EqualTo(1));
            Assert.That(md.Modifiers[0], Is.EqualTo("public"));

            var block = md.Body;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(7));
        }

        [Test(Description = @"SalesForceApexSharp\src\classes\RunAll.cls")]
        public void RunAllIsParsed()
        {
            var cd = Apex.ParseClass(RunAll);
            Assert.That(cd.Identifier, Is.EqualTo("RunAll"));
            Assert.That(cd.Modifiers.Count, Is.EqualTo(1));
            Assert.That(cd.Modifiers[0], Is.EqualTo("public"));
            Assert.That(cd.Fields.Count, Is.EqualTo(0));
            Assert.That(cd.Constructors.Count, Is.EqualTo(1));
            Assert.That(cd.Constructors[0].Identifier, Is.EqualTo("RunAll"));
            Assert.That(cd.Constructors[0].Body.Statements.Count, Is.EqualTo(10));
        }

        [Test]
        public void CommentsFileIsParsed()
        {
            var cd = Apex.ParseClass(Comments);
            Assert.That(cd.Identifier, Is.EqualTo("Comments"));
            Assert.That(cd.LeadingComments.Count, Is.EqualTo(1));
        }

        [Test(Description = @"SalesForceApexSharp\src\classes\ClassUnitTestRunAs.cls")]
        public void ClassUnitTestRunAsIsParsed()
        {
            var cd = Apex.ParseClass(ClassUnitTestRunAs);
            Assert.That(cd.Identifier, Is.EqualTo("ClassUnitTestRunAs"));
            Assert.That(cd.Methods.Count, Is.EqualTo(1));

            var md = cd.Methods[0];
            Assert.That(md.ReturnType.Identifier, Is.EqualTo("void"));
            Assert.That(md.Identifier, Is.EqualTo("RunAsExample"));
            Assert.That(md.Modifiers.Count, Is.EqualTo(2));
            Assert.That(md.Modifiers[0], Is.EqualTo("static"));
            Assert.That(md.Modifiers[1], Is.EqualTo("testMethod"));

            var block = md.Body;
            Assert.That(block.Statements.Count, Is.EqualTo(2));

            var runAs = block.Statements[1] as RunAsStatementSyntax;
            Assert.That(runAs, Is.Not.Null);
            Assert.That(runAs.Expression.ExpressionString, Is.EqualTo("newUser"));
            Assert.That(runAs.Statement as BlockSyntax, Is.Not.Null);
        }

        [Test(Description = @"SalesForceApexSharp\src\classes\CommentFail.cls")]
        public void CommentsFailFileIsParsed()
        {
            var cd = Apex.ParseClass(CommentFail);
            Assert.That(cd.Identifier, Is.EqualTo("CommentFail"));
            Assert.That(cd.LeadingComments.Count, Is.EqualTo(0));
            Assert.That(cd.InnerComments.Count, Is.EqualTo(1));
            Assert.That(cd.TrailingComments.Count, Is.EqualTo(0));
        }

        [Test(Description = @"SalesForceApexSharp\src\classes\ForIfWhile.cls")]
        public void ForIfWhile3IsParsed()
        {
            var cd = Apex.ParseClass(ForIfWhile3);
            Assert.That(cd.Identifier, Is.EqualTo("ForIfWhile"));
            Assert.That(cd.Methods.Count, Is.EqualTo(8));

            var md = cd.Methods[7];
            Assert.That(md.Identifier, Is.EqualTo("ForSoql"));
            Assert.That(md.Body.Statements.Count, Is.EqualTo(1));

            var forEach = md.Body.Statements[0] as ForEachStatementSyntax;
            Assert.That(forEach.Type.Identifier, Is.EqualTo("Contact"));
            Assert.That(forEach.Identifier, Is.EqualTo("contactList"));
            Assert.That(forEach.Expression.ExpressionString, Is.EqualTo("[SELECT Id, Name FROM Contact]"));
            Assert.That(forEach.Statement as BlockSyntax, Is.Not.Null);
        }

        [Test(Description = @"SalesForceApexSharp\src\classes\PropertyAndField.cls")]
        public void PropertyAndField3IsParsed()
        {
            var cd = Apex.ParseClass(PropertyAndField3);
            Assert.That(cd.Identifier, Is.EqualTo("PropertyAndField"));

            Assert.That(cd.Initializers.Count, Is.EqualTo(1));
            Assert.That(cd.Initializers[0].Body.Statements.Count, Is.EqualTo(1));
            Assert.That(cd.Initializers[0].Body.Statements[0].Body, Is.EqualTo("shouldRedirect =false"));
        }

        [Test(Description = @"Portions of https://raw.githubusercontent.com/financialforcedev/fflib-apex-common/master/fflib/src/classes/fflib_ApplicationTest.cls")]
        public void ApplicationTestIsParsed()
        {
            var cd = Apex.ParseClass(ApplicationTest);
            Assert.That(cd.Identifier, Is.EqualTo("ApplicationTest"));
        }
    }
}
