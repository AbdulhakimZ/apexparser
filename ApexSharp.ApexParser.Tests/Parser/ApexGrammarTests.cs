using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApexSharp.ApexParser.Parser;
using ApexSharp.ApexParser.Syntax;
using ApexSharp.ApexParser.Toolbox;
using NUnit.Framework;
using Sprache;

namespace ApexSharp.ApexParser.Tests.Parser
{
    [TestFixture]
    public class ApexGrammarTests
    {
        private ApexGrammar Apex { get; } = new ApexGrammar();

        [Test]
        public void KindPropertyCorrespondsToTheNodeType()
        {
            Assert.That(new AccessorDeclarationSyntax().Kind, Is.EqualTo(SyntaxType.Accessor));
            Assert.That(new AnnotationSyntax().Kind, Is.EqualTo(SyntaxType.Annotation));
            Assert.That(new BlockSyntax().Kind, Is.EqualTo(SyntaxType.Block));
            Assert.That(new BreakStatementSyntax().Kind, Is.EqualTo(SyntaxType.BreakStatement));
            Assert.That(new CatchClauseSyntax().Kind, Is.EqualTo(SyntaxType.Catch));
            Assert.That(new ClassDeclarationSyntax().Kind, Is.EqualTo(SyntaxType.Class));
            Assert.That(new ClassInitializerSyntax().Kind, Is.EqualTo(SyntaxType.ClassInitializer));
            Assert.That(new MemberDeclarationSyntax().Kind, Is.EqualTo(SyntaxType.ClassMember));
            Assert.That(new ConstructorDeclarationSyntax().Kind, Is.EqualTo(SyntaxType.Constructor));
            Assert.That(new DeleteStatementSyntax().Kind, Is.EqualTo(SyntaxType.DeleteStatement));
            Assert.That(new DoStatementSyntax().Kind, Is.EqualTo(SyntaxType.DoStatement));
            Assert.That(new EnumDeclarationSyntax().Kind, Is.EqualTo(SyntaxType.Enum));
            Assert.That(new EnumMemberDeclarationSyntax().Kind, Is.EqualTo(SyntaxType.EnumMember));
            Assert.That(new ExpressionSyntax().Kind, Is.EqualTo(SyntaxType.Expression));
            Assert.That(new FieldDeclarationSyntax().Kind, Is.EqualTo(SyntaxType.Field));
            Assert.That(new FieldDeclaratorSyntax().Kind, Is.EqualTo(SyntaxType.FieldDeclarator));
            Assert.That(new FinallyClauseSyntax().Kind, Is.EqualTo(SyntaxType.Finally));
            Assert.That(new ForEachStatementSyntax().Kind, Is.EqualTo(SyntaxType.ForEachStatement));
            Assert.That(new ForStatementSyntax().Kind, Is.EqualTo(SyntaxType.ForStatement));
            Assert.That(new IfStatementSyntax().Kind, Is.EqualTo(SyntaxType.IfStatement));
            Assert.That(new InsertStatementSyntax().Kind, Is.EqualTo(SyntaxType.InsertStatement));
            Assert.That(new InterfaceDeclarationSyntax().Kind, Is.EqualTo(SyntaxType.Interface));
            Assert.That(new MethodDeclarationSyntax().Kind, Is.EqualTo(SyntaxType.Method));
            Assert.That(new ParameterSyntax("i", "i").Kind, Is.EqualTo(SyntaxType.Parameter));
            Assert.That(new PropertyDeclarationSyntax().Kind, Is.EqualTo(SyntaxType.Property));
            Assert.That(new RunAsStatementSyntax().Kind, Is.EqualTo(SyntaxType.RunAsStatement));
            Assert.That(new StatementSyntax().Kind, Is.EqualTo(SyntaxType.Statement));
            Assert.That(new SwitchStatementSyntax().Kind, Is.EqualTo(SyntaxType.SwitchStatement));
            Assert.That(new TryStatementSyntax().Kind, Is.EqualTo(SyntaxType.TryStatement));
            Assert.That(new TypeSyntax().Kind, Is.EqualTo(SyntaxType.Type));
            Assert.That(new UpdateStatementSyntax().Kind, Is.EqualTo(SyntaxType.UpdateStatement));
            Assert.That(new VariableDeclarationSyntax().Kind, Is.EqualTo(SyntaxType.VariableDeclaration));
            Assert.That(new VariableDeclaratorSyntax().Kind, Is.EqualTo(SyntaxType.VariableDeclarator));
            Assert.That(new WhenElseClauseSyntax().Kind, Is.EqualTo(SyntaxType.WhenElseClause));
            Assert.That(new WhenExpressionsClauseSyntax().Kind, Is.EqualTo(SyntaxType.WhenExpressionsClause));
            Assert.That(new WhenTypeClauseSyntax().Kind, Is.EqualTo(SyntaxType.WhenTypeClause));
            Assert.That(new WhileStatementSyntax().Kind, Is.EqualTo(SyntaxType.WhileStatement));
        }

        [Test]
        public void DebuggerProxyClassReturnsToString()
        {
            var node = new ParameterSyntax("i", "i");
            var proxy = new BaseSyntaxDebuggerProxy(node);
            Assert.That(proxy.NodeType, Is.Not.Null);
            Assert.That(proxy.ApexCode, Is.Not.Null);
            Assert.That(proxy.ToString(), Is.Not.Null);
            Assert.That(node.ToString(), Is.Not.Null);
        }

        [Test]
        public void IdentifierIsALetterFollowedByALetterOrDigitOrUnderscore()
        {
            // every test case should include positive examples
            Assert.That(Apex.Identifier.Parse("c"), Is.EqualTo("c"));
            Assert.That(Apex.Identifier.Parse(" abc "), Is.EqualTo("abc"));
            Assert.That(Apex.Identifier.Parse("Test123"), Is.EqualTo("Test123"));
            Assert.That(Apex.Identifier.Parse("Hello_cruel_world"), Is.EqualTo("Hello_cruel_world"));

            // and negative ones
            Assert.That(() => Apex.Identifier.Parse("1"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void QualifiedIdentifierIsAnStreamOfIdentifiersDelimitedByDots()
        {
            var qi = Apex.QualifiedIdentifier.Parse(" System.debug ").ToList();
            Assert.That(qi.Count, Is.EqualTo(2));
            Assert.That(qi[0], Is.EqualTo("System"));
            Assert.That(qi[1], Is.EqualTo("debug"));

            qi = Apex.QualifiedIdentifier.Parse(" System.Exception ").ToList();
            Assert.That(qi.Count, Is.EqualTo(2));
            Assert.That(qi[0], Is.EqualTo("System"));
            Assert.That(qi[1], Is.EqualTo("Exception"));

            qi = Apex.QualifiedIdentifier.Parse(@" System . Collections  . Generic ").ToList();
            Assert.That(qi.Count, Is.EqualTo(3));
            Assert.That(qi[0], Is.EqualTo("System"));
            Assert.That(qi[1], Is.EqualTo("Collections"));
            Assert.That(qi[2], Is.EqualTo("Generic"));
        }

        [Test]
        public void KeywordIsNotAnIdentifier()
        {
            Assert.That(() => Apex.Identifier.Parse("class"), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.Identifier.Parse("public"), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.Identifier.Parse("private"), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.Identifier.Parse("static"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void KeywordIsReturnedInItsNormalizedRepresentation()
        {
            Assert.That(Apex.Keyword(ApexKeywords.Void).Parse("voiD"), Is.EqualTo(ApexKeywords.Void));
            Assert.That(Apex.Keyword(ApexKeywords.TestMethod).Parse("TeStMeThOD"), Is.EqualTo(ApexKeywords.TestMethod));
            Assert.That(Apex.Keyword(ApexKeywords.Last90Days).Parse("LAST_90_days"), Is.EqualTo(ApexKeywords.Last90Days));
        }

        [Test]
        public void AnnotationBeginsWithAtSign()
        {
            var ann = Apex.Annotation.Parse(" @isTest ");
            Assert.That(ann.Identifier, Is.EqualTo("IsTest"));
            Assert.That(ann.Parameters, Is.Null);

            Assert.That(() => Apex.Annotation.Parse(" isTest "), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void AnnotationsCanHaveParameters()
        {
            var ann = Apex.Annotation.Parse(" @isTest(SeeAllData = true) ");
            Assert.That(ann.Identifier, Is.EqualTo("IsTest"));
            Assert.That(ann.Parameters, Is.EqualTo("SeeAllData = true"));

            Assert.That(() => Apex.Annotation.Parse(" @class "), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void KnownAnnotationsHaveTheirCanonicalForm()
        {
            var ann = Apex.Annotation.Parse(" @future ");
            Assert.That(ann.Identifier, Is.EqualTo("Future"));
            Assert.That(ann.Parameters, Is.Null);

            ann = Apex.Annotation.Parse(" @unknownAnnotation ");
            Assert.That(ann.Identifier, Is.EqualTo("unknownAnnotation"));
            Assert.That(ann.Parameters, Is.Null);

            Assert.That(() => Apex.Annotation.Parse(" @public "), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void SystemTypeIsOneOfSpecificKeywords()
        {
            Assert.That(Apex.SystemType.Parse(" void ").Identifier, Is.EqualTo(ApexKeywords.Void));
            Assert.That(Apex.SystemType.Parse(" int ").Identifier, Is.EqualTo(ApexKeywords.Int));
            Assert.That(Apex.SystemType.Parse(" boolean ").Identifier, Is.EqualTo(ApexKeywords.Boolean));

            // these keywords aren't types
            Assert.That(() => Apex.SystemType.Parse("class"), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.SystemType.Parse("sharing"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void SystemTypesAreCaseInsensitive()
        {
            Assert.That(Apex.SystemType.Parse(" Void ").Identifier, Is.EqualTo(ApexKeywords.Void));
            Assert.That(Apex.SystemType.Parse(" INT ").Identifier, Is.EqualTo(ApexKeywords.Int));
            Assert.That(Apex.SystemType.Parse(" BooLeAn ").Identifier, Is.EqualTo(ApexKeywords.Boolean));

            // these keywords aren't types
            Assert.That(() => Apex.SystemType.Parse("class"), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.SystemType.Parse("sharing"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void NonGenericTypeIsAPrimitiveTypeOrAnIdentifier()
        {
            Assert.That(Apex.NonGenericType.Parse(" void ").Identifier, Is.EqualTo(ApexKeywords.Void));
            Assert.That(Apex.NonGenericType.Parse(" String ").Identifier, Is.EqualTo(ApexKeywords.String));
            Assert.That(Apex.NonGenericType.Parse(" Boolean ").Identifier, Is.EqualTo(ApexKeywords.Boolean));
            Assert.That(Apex.NonGenericType.Parse(" Integer ").Identifier, Is.EqualTo(ApexKeywords.Integer));
            Assert.That(Apex.NonGenericType.Parse(" Id ").Identifier, Is.EqualTo(ApexKeywords.ID));
            Assert.That(Apex.NonGenericType.Parse(" int ").Identifier, Is.EqualTo(ApexKeywords.Int));

            // not types or non-generic types
            Assert.That(() => Apex.SystemType.Parse("class"), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.SystemType.End().Parse("Map<string, string>"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void TypeParametersIsACommaSeparatedListOfTypeReferencesEnclosedInAngularBraces()
        {
            var tp = Apex.TypeParameters.Parse("<string>").ToList();
            Assert.That(tp.Count, Is.EqualTo(1));
            Assert.That(tp[0].Identifier, Is.EqualTo("String"));

            tp = Apex.TypeParameters.Parse(" < Sys.Collections.Hashtable, string, int, void, Sys.Character > ").ToList();
            Assert.That(tp.Count, Is.EqualTo(5));

            var type = tp[0];
            Assert.That(type.Namespaces.Count, Is.EqualTo(2));
            Assert.That(type.Namespaces[0], Is.EqualTo("Sys"));
            Assert.That(type.Namespaces[1], Is.EqualTo("Collections"));
            Assert.That(type.Identifier, Is.EqualTo("Hashtable"));

            Assert.That(tp[1].Identifier, Is.EqualTo("String"));
            Assert.That(tp[2].Identifier, Is.EqualTo("int"));
            Assert.That(tp[3].Identifier, Is.EqualTo("void"));

            type = tp[4];
            Assert.That(type.Namespaces.Count, Is.EqualTo(1));
            Assert.That(type.Namespaces.Single(), Is.EqualTo("Sys"));
            Assert.That(type.Identifier, Is.EqualTo("Character"));

            // not types or non-generic types
            Assert.That(() => Apex.TypeParameters.Parse("string"), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.TypeParameters.Parse("Map<string, string>"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void TypeReferenceIsAGenericOrNonGenericType()
        {
            var tr = Apex.TypeReference.Parse(" String ");
            Assert.That(tr.Identifier, Is.EqualTo("String"));
            Assert.That(tr.Namespaces.Any(), Is.False);
            Assert.That(tr.TypeParameters.Any(), Is.False);
            Assert.That(tr.IsArray, Is.False);

            tr = Apex.TypeReference.Parse("List<string>");
            Assert.That(tr.Identifier, Is.EqualTo("List"));
            Assert.That(tr.Namespaces.Any(), Is.False);
            Assert.That(tr.IsArray, Is.False);

            Assert.That(tr.TypeParameters.Count, Is.EqualTo(1));
            Assert.That(tr.TypeParameters[0].Identifier, Is.EqualTo("String"));
            Assert.That(tr.TypeParameters[0].Namespaces.Any(), Is.False);
            Assert.That(tr.IsArray, Is.False);

            tr = Apex.TypeReference.Parse(" Sys.Collections.MyMap < Sys.String, List<Guid> >");
            Assert.That(tr.Identifier, Is.EqualTo("MyMap"));
            Assert.That(tr.Namespaces.Count, Is.EqualTo(2));
            Assert.That(tr.Namespaces[0], Is.EqualTo("Sys"));
            Assert.That(tr.Namespaces[1], Is.EqualTo("Collections"));
            Assert.That(tr.IsArray, Is.False);

            Assert.That(tr.TypeParameters.Count, Is.EqualTo(2));
            var tp = tr.TypeParameters[0];

            Assert.That(tp.Identifier, Is.EqualTo("String"));
            Assert.That(tp.Namespaces.Count, Is.EqualTo(1));
            Assert.That(tp.IsArray, Is.False);

            tr = Apex.TypeReference.Parse(" string [ ] ");
            Assert.That(tr.Identifier, Is.EqualTo("String"));
            Assert.That(tr.Namespaces.Any(), Is.False);
            Assert.That(tr.IsArray, Is.True);

            tr = Apex.TypeReference.Parse(" List <string>[]");
            Assert.That(tr.Identifier, Is.EqualTo("List"));
            Assert.That(tr.Namespaces.Any(), Is.False);
            Assert.That(tr.IsArray, Is.True);

            tr = Apex.TypeReference.Parse(" System.TypeException ");
            Assert.That(tr.Identifier, Is.EqualTo("TypeException"));
        }

        [Test]
        public void ParameterDeclarationIsTypeAndNamePair()
        {
            var pd = Apex.ParameterDeclaration.Parse(" int a");
            Assert.That(pd.Type.Identifier, Is.EqualTo("int"));
            Assert.That(pd.Identifier, Is.EqualTo("a"));
            Assert.That(pd.Modifiers.Count, Is.EqualTo(0));

            pd = Apex.ParameterDeclaration.Parse(" SomeClass b");
            Assert.That(pd.Type.Identifier, Is.EqualTo("SomeClass"));
            Assert.That(pd.Identifier, Is.EqualTo("b"));
            Assert.That(pd.Modifiers.Count, Is.EqualTo(0));

            pd = Apex.ParameterDeclaration.Parse(" List<string> stringList");
            Assert.That(pd.Type.Identifier, Is.EqualTo("List"));
            Assert.That(pd.Type.TypeParameters.Count, Is.EqualTo(1));
            Assert.That(pd.Type.TypeParameters[0].Identifier, Is.EqualTo("String"));
            Assert.That(pd.Identifier, Is.EqualTo("stringList"));
            Assert.That(pd.Modifiers.Count, Is.EqualTo(0));

            pd = Apex.ParameterDeclaration.Parse(" final int a");
            Assert.That(pd.Type.Identifier, Is.EqualTo("int"));
            Assert.That(pd.Identifier, Is.EqualTo("a"));
            Assert.That(pd.Modifiers.Count, Is.EqualTo(1));
            Assert.That(pd.Modifiers[0], Is.EqualTo("final"));

            Assert.That(() => Apex.ParameterDeclaration.Parse("Hello!"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void ParameterDeclarationsIsACommaSeparaterListOfParameterDeclarations()
        {
            var pds = Apex.ParameterDeclarations.Parse(" int a, String b").ToList();
            Assert.That(pds.Count, Is.EqualTo(2));

            var pd = pds[0];
            Assert.That(pd.Type.Identifier, Is.EqualTo("int"));
            Assert.That(pd.Identifier, Is.EqualTo("a"));

            pd = pds[1];
            Assert.That(pd.Type.Identifier, Is.EqualTo("String"));
            Assert.That(pd.Identifier, Is.EqualTo("b"));

            Assert.That(() => Apex.ParameterDeclaration.Parse("Hello!"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void MethodParametersCanBeJustEmptyBraces()
        {
            var mp = Apex.MethodParameters.Parse(" () ");
            Assert.That(mp, Is.Not.Null);
            Assert.That(mp.Any(), Is.False);

            // unmatched braces, bad input, etc
            Assert.That(() => Apex.MethodParameters.Parse("("), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.MethodParameters.Parse("(())"), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.MethodParameters.Parse("Hello"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void MethodParametersIsCommaSeparatedParameterDeclarationsWithinBraces()
        {
            var mp = Apex.MethodParameters.Parse(" (Integer a, char b,  Sys.MyList<Boolean> c123 ) ");
            Assert.That(mp, Is.Not.Null);
            Assert.That(mp.Count, Is.EqualTo(3));

            var pd = mp[0];
            Assert.That(pd.Type.Identifier, Is.EqualTo("Integer"));
            Assert.That(pd.Identifier, Is.EqualTo("a"));

            pd = mp[1];
            Assert.That(pd.Type.Identifier, Is.EqualTo("char"));
            Assert.That(pd.Identifier, Is.EqualTo("b"));

            pd = mp[2];
            Assert.That(pd.Type.Identifier, Is.EqualTo("MyList"));
            Assert.That(pd.Type.Namespaces.Count, Is.EqualTo(1));
            Assert.That(pd.Type.Namespaces[0], Is.EqualTo("Sys"));
            Assert.That(pd.Type.TypeParameters.Count, Is.EqualTo(1));
            Assert.That(pd.Type.TypeParameters[0].Identifier, Is.EqualTo("Boolean"));
            Assert.That(pd.Identifier, Is.EqualTo("c123"));

            // bad input examples
            Assert.That(() => Apex.MethodParameters.Parse(" (Integer a, char b,  Boolean ) "), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.MethodParameters.Parse("123"), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.MethodParameters.Parse("int a"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void ModifiersCanBePublicPrivateEtc()
        {
            Assert.That(Apex.Modifier.Parse(" \n public "), Is.EqualTo("public"));
            Assert.That(Apex.Modifier.Parse(" private \t"), Is.EqualTo("private"));
            Assert.That(Apex.Modifier.Parse(@" with
                sharing"), Is.EqualTo("with sharing"));

            // bad input
            Assert.That(() => Apex.Modifier.Parse(" whatever "), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void ModifiersAreCaseInsensitive()
        {
            Assert.That(Apex.Modifier.Parse(" \n Public "), Is.EqualTo("public"));
            Assert.That(Apex.Modifier.Parse(" PRIVATE \t"), Is.EqualTo("private"));
            Assert.That(Apex.Modifier.Parse(@" With
                SHARING"), Is.EqualTo("with sharing"));

            // bad input
            Assert.That(() => Apex.Modifier.Parse(" whatever "), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void BlockSupportsNestedBlocks()
        {
            var block = Apex.Block.Parse("{123;}");
            Assert.That(block.Statements.Count, Is.EqualTo(1));
            Assert.That(block.Statements[0].Body, Is.EqualTo("123"));

            block = Apex.Block.Parse("{ break; return true; continue; }");
            Assert.That(block.Statements.Count, Is.EqualTo(3));
            var breakStmt = block.Statements[0] as BreakStatementSyntax;
            Assert.That(breakStmt, Is.Not.Null);
            var ret = block.Statements[1] as ReturnStatementSyntax;
            Assert.That(ret, Is.Not.Null);
            Assert.That(ret.Expression, Is.Not.Null);
            Assert.That(ret.Expression.ExpressionString, Is.EqualTo("true"));
            Assert.That(block.Statements[2] as ContinueStatementSyntax, Is.Not.Null);

            block = Apex.Block.Parse("{ if (false) { } }");
            Assert.That(block.Statements.Count, Is.EqualTo(1));
            var ifstmt = block.Statements[0] as IfStatementSyntax;
            Assert.That(ifstmt, Is.Not.Null);
            Assert.That(ifstmt.Expression.ExpressionString, Is.EqualTo("false"));
            Assert.That(ifstmt.ThenStatement, Is.Not.Null);
            Assert.That(ifstmt.ElseStatement, Is.Null);

            block = ifstmt.ThenStatement as BlockSyntax;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Any(), Is.False);

            // bad input
            Assert.That(() => Apex.Block.End().Parse("{}}"), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.Block.Parse("{"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void MethodDeclarationIsAMethodSignatureWithABlock()
        {
            // parameterless method
            var md = Apex.MethodDeclaration.Parse("void Test() {}");
            Assert.That(md.IsAbstract, Is.False);
            Assert.That(md.Annotations.Any(), Is.False);
            Assert.That(md.Modifiers.Any(), Is.False);
            Assert.That(md.Parameters.Any(), Is.False);
            Assert.That(md.ReturnType.Identifier, Is.EqualTo("void"));
            Assert.That(md.Identifier, Is.EqualTo("Test"));

            // method with parameters
            md = Apex.MethodDeclaration.Parse(@"
            string Hello( String name, Boolean newLine )
            {
            } ");

            Assert.That(md.IsAbstract, Is.False);
            Assert.That(md.Annotations.Any(), Is.False);
            Assert.That(md.Modifiers.Any(), Is.False);
            Assert.That(md.Parameters.Count, Is.EqualTo(2));
            Assert.That(md.ReturnType.Identifier, Is.EqualTo("String"));
            Assert.That(md.Identifier, Is.EqualTo("Hello"));

            var mp = md.Parameters;
            Assert.That(mp.Count, Is.EqualTo(2));

            var pd = mp[0];
            Assert.That(pd.Type.Identifier, Is.EqualTo("String"));
            Assert.That(pd.Identifier, Is.EqualTo("name"));

            pd = mp[1];
            Assert.That(pd.Type.Identifier, Is.EqualTo("Boolean"));
            Assert.That(pd.Identifier, Is.EqualTo("newLine"));

            // method with visibility
            md = Apex.MethodDeclaration.Parse(@"
            public List<int> Add(int x, int y, int z)
            {
            } ");

            Assert.That(md.IsAbstract, Is.False);
            Assert.That(md.Annotations.Any(), Is.False);
            Assert.That(md.Modifiers.Count, Is.EqualTo(1));
            Assert.That(md.Modifiers[0], Is.EqualTo("public"));
            Assert.That(md.ReturnType.Identifier, Is.EqualTo("List"));
            Assert.That(md.ReturnType.TypeParameters.Count, Is.EqualTo(1));
            Assert.That(md.ReturnType.TypeParameters[0].Identifier, Is.EqualTo("int"));
            Assert.That(md.Identifier, Is.EqualTo("Add"));
            Assert.That(md.Parameters.Count, Is.EqualTo(3));

            mp = md.Parameters;
            Assert.That(mp.Count, Is.EqualTo(3));

            pd = mp[0];
            Assert.That(pd.Type.Identifier, Is.EqualTo("int"));
            Assert.That(pd.Identifier, Is.EqualTo("x"));

            // a method with annotation
            md = Apex.MethodDeclaration.Parse("@isTest void Test() {}");
            Assert.That(md.IsAbstract, Is.False);
            Assert.That(md.Annotations.Count, Is.EqualTo(1));
            Assert.That(md.Annotations[0].Identifier, Is.EqualTo("IsTest"));
            Assert.That(md.Modifiers.Any(), Is.False);
            Assert.That(md.Parameters.Any(), Is.False);
            Assert.That(md.ReturnType.Identifier, Is.EqualTo("void"));
            Assert.That(md.Identifier, Is.EqualTo("Test"));

            // a method without the body
            md = Apex.MethodDeclaration.Parse("@isTest void Test();");
            Assert.That(md.IsAbstract, Is.True);
            Assert.That(md.Annotations.Count, Is.EqualTo(1));
            Assert.That(md.Annotations[0].Identifier, Is.EqualTo("IsTest"));
            Assert.That(md.Modifiers.Any(), Is.False);
            Assert.That(md.Parameters.Any(), Is.False);
            Assert.That(md.ReturnType.Identifier, Is.EqualTo("void"));
            Assert.That(md.Identifier, Is.EqualTo("Test"));

            // invalid input
            Assert.That(() => Apex.MethodDeclaration.Parse("void Test {}"), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.MethodDeclaration.Parse("void AnotherTest()() {}"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void ConstructorDeclarationIsAMethodNamedTheSameAsItsClass()
        {
            // parameterless constructor
            var md = Apex.MethodDeclaration.Parse("public Disposable() {}");
            Assert.That(md.Annotations.Any(), Is.False);
            Assert.That(md.Modifiers.Count, Is.EqualTo(1));
            Assert.That(md.Modifiers[0], Is.EqualTo("public"));
            Assert.That(md.Parameters.Any(), Is.False);
            Assert.That(md.ReturnType.Identifier, Is.EqualTo("Disposable"));
            Assert.That(md.Identifier, Is.EqualTo("Disposable"));

            // constructor with parameters
            md = Apex.MethodDeclaration.Parse(@"
            MyService( String name, Boolean newLine )
            {
            } ");

            Assert.That(md.Annotations.Any(), Is.False);
            Assert.That(md.Modifiers.Any(), Is.False);
            Assert.That(md.Parameters.Count, Is.EqualTo(2));
            Assert.That(md.ReturnType.Identifier, Is.EqualTo("MyService"));
            Assert.That(md.Identifier, Is.EqualTo("MyService"));

            var mp = md.Parameters;
            Assert.That(mp.Count, Is.EqualTo(2));

            var pd = mp[0];
            Assert.That(pd.Type.Identifier, Is.EqualTo("String"));
            Assert.That(pd.Identifier, Is.EqualTo("name"));

            pd = mp[1];
            Assert.That(pd.Type.Identifier, Is.EqualTo("Boolean"));
            Assert.That(pd.Identifier, Is.EqualTo("newLine"));

            // a constructor with annotation
            md = Apex.MethodDeclaration.Parse("@isTest SampleClass() {}");
            Assert.That(md.Annotations.Count, Is.EqualTo(1));
            Assert.That(md.Annotations[0].Identifier, Is.EqualTo("IsTest"));
            Assert.That(md.Modifiers.Any(), Is.False);
            Assert.That(md.Parameters.Any(), Is.False);
            Assert.That(md.ReturnType.Identifier, Is.EqualTo("SampleClass"));
            Assert.That(md.Identifier, Is.EqualTo("SampleClass"));

            // invalid input
            Assert.That(() => Apex.MethodDeclaration.Parse("public Test {}"), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.MethodDeclaration.Parse("static AnotherTest()() {}"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void TypeAndNameIsJustATypeReferenceAndIdentifierPair()
        {
            var tn = Apex.TypeAndName.Parse("string a");
            Assert.That(tn.Type.Identifier, Is.EqualTo("String"));
            Assert.That(tn.Identifier, Is.EqualTo("a"));

            tn = Apex.TypeAndName.Parse("void Test");
            Assert.That(tn.Type.Identifier, Is.EqualTo("void"));
            Assert.That(tn.Identifier, Is.EqualTo("Test"));

            tn = Apex.TypeAndName.Parse("ClassOne");
            Assert.That(tn.Type.Identifier, Is.EqualTo("ClassOne"));
            Assert.That(tn.Identifier, Is.Null);
        }

        [Test]
        public void PropertyAccessorCanBeEmpty()
        {
            var get = Apex.PropertyAccessor.Parse(" get ; ");
            Assert.That(get.LeadingComments.Any(), Is.False);
            Assert.That(get.Annotations.Any(), Is.False);
            Assert.That(get.Modifiers.Any(), Is.False);
            Assert.That(get.IsGetter, Is.True);
            Assert.That(get.Body, Is.Null);

            var set = Apex.PropertyAccessor.Parse(" set ; ");
            Assert.That(set.LeadingComments.Any(), Is.False);
            Assert.That(set.Annotations.Any(), Is.False);
            Assert.That(set.Modifiers.Any(), Is.False);
            Assert.That(set.IsSetter, Is.True);
            Assert.That(set.Body, Is.Null);
        }

        [Test]
        public void PropertyAccessorCanHaveBlocks()
        {
            var get = Apex.PropertyAccessor.Parse(" get { return myProperty; } ");
            Assert.That(get.LeadingComments.Any(), Is.False);
            Assert.That(get.Annotations.Any(), Is.False);
            Assert.That(get.Modifiers.Any(), Is.False);
            Assert.That(get.IsGetter, Is.True);

            var block = get.Body;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(1));
            Assert.That((block.Statements[0] as ReturnStatementSyntax).Expression.ExpressionString, Is.EqualTo("myProperty"));

            var set = Apex.PropertyAccessor.Parse(" set { myProperty = value; if (true) { value++; } } ");
            Assert.That(set.LeadingComments.Any(), Is.False);
            Assert.That(set.Annotations.Any(), Is.False);
            Assert.That(set.Modifiers.Any(), Is.False);
            Assert.That(set.IsSetter, Is.True);

            block = set.Body;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(2));
            Assert.That(block.Statements[0].Body, Is.EqualTo("myProperty = value"));

            var ifstmt = block.Statements[1] as IfStatementSyntax;
            Assert.That(ifstmt, Is.Not.Null);
            Assert.That(ifstmt.ThenStatement, Is.Not.Null);
            Assert.That(ifstmt.ElseStatement, Is.Null);

            block = ifstmt.ThenStatement as BlockSyntax;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(1));
            Assert.That(block.Statements[0].Body, Is.EqualTo("value++"));
        }

        [Test]
        public void PropertyAccessorCanHaveAccessModifiers()
        {
            var get = Apex.PropertyAccessor.Parse(" public get { return 0; }");
            Assert.That(get.LeadingComments.Any(), Is.False);
            Assert.That(get.Annotations.Any(), Is.False);
            Assert.That(get.Modifiers.Count, Is.EqualTo(1));
            Assert.That(get.Modifiers[0], Is.EqualTo("public"));
            Assert.That(get.IsGetter, Is.True);

            var block = get.Body;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(1));
            Assert.That((block.Statements[0] as ReturnStatementSyntax).Expression.ExpressionString, Is.EqualTo("0"));
        }

        [Test]
        public void PropertyAccessorCanHaveComments()
        {
            var get = Apex.PropertyAccessor.End().Parse(" get; // getter");
            Assert.That(get.LeadingComments.Any(), Is.False);
            Assert.That(get.Annotations.Any(), Is.False);
            Assert.That(get.Modifiers.Count, Is.EqualTo(0));
            Assert.That(get.IsGetter, Is.True);
            Assert.That(get.Body, Is.Null);
        }

        [Test]
        public void PropertyHasTypeNameGettersAndOrSetters()
        {
            var prop = Apex.PropertyDeclaration.Parse(" int x { get; }");
            Assert.That(prop.Type.Identifier, Is.EqualTo("int"));
            Assert.That(prop.Identifier, Is.EqualTo("x"));
            Assert.That(prop.Setter, Is.Null);
            Assert.That(prop.Getter, Is.Not.Null);
            Assert.That(prop.Getter.IsEmpty, Is.True);

            prop = Apex.PropertyDeclaration.Parse(" String Version { set { version = value; } }");
            Assert.That(prop.Type.Identifier, Is.EqualTo("String"));
            Assert.That(prop.Identifier, Is.EqualTo("Version"));
            Assert.That(prop.Getter, Is.Null);
            Assert.That(prop.Setter, Is.Not.Null);

            var block = prop.Setter.Body;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(1));
            Assert.That(block.Statements[0].Body, Is.EqualTo("version = value"));

            prop = Apex.PropertyDeclaration.Parse(@"// length
                @dataMember
                int length { get; }");
            Assert.That(prop.LeadingComments.Count, Is.EqualTo(1));
            Assert.That(prop.LeadingComments[0].Trim(), Is.EqualTo("length"));
            Assert.That(prop.Annotations.Count, Is.EqualTo(1));
            Assert.That(prop.Annotations[0].Identifier, Is.EqualTo("dataMember"));
            Assert.That(prop.Type.Identifier, Is.EqualTo("int"));
            Assert.That(prop.Identifier, Is.EqualTo("length"));
            Assert.That(prop.Setter, Is.Null);
            Assert.That(prop.Getter, Is.Not.Null);
            Assert.That(prop.Getter.IsEmpty, Is.True);
        }

        [Test]
        public void FieldHasTypeAndNameWithoutPropertyAccessors()
        {
            var field = Apex.FieldDeclaration.Parse(" /* Counter */ @dataMember public static int counter;");
            Assert.That(field.LeadingComments.Count, Is.EqualTo(1));
            Assert.That(field.LeadingComments[0].Trim(), Is.EqualTo("Counter"));
            Assert.That(field.Annotations.Count, Is.EqualTo(1));
            Assert.That(field.Annotations[0].Identifier, Is.EqualTo("dataMember"));
            Assert.That(field.Modifiers.Count, Is.EqualTo(2));
            Assert.That(field.Modifiers[0], Is.EqualTo("public"));
            Assert.That(field.Modifiers[1], Is.EqualTo("static"));
            Assert.That(field.Type.Identifier, Is.EqualTo("int"));
            Assert.That(field.Fields.Count, Is.EqualTo(1));
            Assert.That(field.Fields[0].Identifier, Is.EqualTo("counter"));

            // not a field declaration
            Assert.That(() => Apex.FieldDeclaration.Parse("int x { get; }"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void FieldDeclarationCanHaveInitializerExpression()
        {
            var field = Apex.FieldDeclaration.Parse(" public string name = 'Bozo';");
            Assert.That(field.Modifiers.Count, Is.EqualTo(1));
            Assert.That(field.Modifiers[0], Is.EqualTo("public"));
            Assert.That(field.Type.Identifier, Is.EqualTo("String"));
            Assert.That(field.Fields.Count, Is.EqualTo(1));
            Assert.That(field.Fields[0].Identifier, Is.EqualTo("name"));
            Assert.That(field.Fields[0].Expression.ExpressionString, Is.EqualTo("'Bozo'"));

            field = Apex.FieldDeclaration.Parse("public Set<String> stringSet = new Set<String>{};");
            Assert.That(field.Modifiers.Count, Is.EqualTo(1));
            Assert.That(field.Modifiers[0], Is.EqualTo("public"));
            Assert.That(field.Type.Identifier, Is.EqualTo("Set"));
            Assert.That(field.Fields.Count, Is.EqualTo(1));
            Assert.That(field.Fields[0].Identifier, Is.EqualTo("stringSet"));
            Assert.That(field.Fields[0].Expression.ExpressionString, Is.EqualTo("new Set<String>{}"));

            // incomplete field declaration
            Assert.That(() => Apex.FieldDeclaration.Parse("int x ="), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void FieldDeclarationCanHaveInitializedWithCommasInItsExpression()
        {
            var field = Apex.FieldDeclaration.Parse("public Map<String, String> stringMap = new Map<String, String>() { 1, 2, 3 };");
            Assert.That(field.Modifiers.Count, Is.EqualTo(1));
            Assert.That(field.Modifiers[0], Is.EqualTo("public"));
            Assert.That(field.Type.Identifier, Is.EqualTo("Map"));
            Assert.That(field.Fields.Count, Is.EqualTo(1));
            Assert.That(field.Fields[0].Identifier, Is.EqualTo("stringMap"));
            Assert.That(field.Fields[0].Expression.ExpressionString, Is.EqualTo("new Map<String, String>(){1, 2, 3}"));
        }

        [Test]
        public void FieldDeclarationCanHaveMultipleDeclarators()
        {
            var field = Apex.FieldDeclaration.Parse(" string name, lastName; ");
            Assert.That(field.Type.Identifier, Is.EqualTo("String"));
            Assert.That(field.Fields.Count, Is.EqualTo(2));
            Assert.That(field.Fields[0].Identifier, Is.EqualTo("name"));
            Assert.That(field.Fields[0].Expression, Is.Null);
            Assert.That(field.Fields[1].Identifier, Is.EqualTo("lastName"));
            Assert.That(field.Fields[1].Expression, Is.Null);

            field = Apex.FieldDeclaration.Parse(@" string name = 'a\'b', lastName = 'b'; ");
            Assert.That(field.Type.Identifier, Is.EqualTo("String"));
            Assert.That(field.Fields.Count, Is.EqualTo(2));
            Assert.That(field.Fields[0].Identifier, Is.EqualTo("name"));
            Assert.That(field.Fields[0].Expression.ExpressionString, Is.EqualTo(@"'a\'b'"));
            Assert.That(field.Fields[1].Identifier, Is.EqualTo("lastName"));
            Assert.That(field.Fields[1].Expression.ExpressionString, Is.EqualTo("'b'"));

            field = Apex.FieldDeclaration.Parse(" Map<string, string> map1 = new Map<string, string>(), map2 = null; ");
            Assert.That(field.Type.Identifier, Is.EqualTo("Map"));
            Assert.That(field.Fields.Count, Is.EqualTo(2));
            Assert.That(field.Fields[0].Identifier, Is.EqualTo("map1"));
            Assert.That(field.Fields[0].Expression.ExpressionString, Is.EqualTo(@"new Map<String, String>()"));
            Assert.That(field.Fields[1].Identifier, Is.EqualTo("map2"));
            Assert.That(field.Fields[1].Expression.ExpressionString, Is.EqualTo("null"));
        }

        [Test]
        public void ClassMemberHeadingConstistsOfCommentsAttributesAndModifiers()
        {
            var cm = Apex.MemberDeclarationHeading.Parse(" /* test */ ");
            Assert.That(cm.LeadingComments.Count, Is.EqualTo(1));
            Assert.That(cm.LeadingComments[0], Is.EqualTo(" test "));
            Assert.That(cm.Annotations.Any(), Is.False);
            Assert.That(cm.Modifiers.Any(), Is.False);

            cm = Apex.MemberDeclarationHeading.Parse(" public static ");
            Assert.That(cm.Modifiers.Count, Is.EqualTo(2));
            Assert.That(cm.Modifiers[0], Is.EqualTo("public"));
            Assert.That(cm.Modifiers[1], Is.EqualTo("static"));
            Assert.That(cm.LeadingComments.Any(), Is.False);
            Assert.That(cm.Annotations.Any(), Is.False);

            cm = Apex.MemberDeclarationHeading.Parse(" @isTest ");
            Assert.That(cm.Annotations.Count, Is.EqualTo(1));
            Assert.That(cm.Annotations[0].Identifier, Is.EqualTo("IsTest"));
            Assert.That(cm.LeadingComments.Any(), Is.False);
            Assert.That(cm.Modifiers.Any(), Is.False);

            cm = Apex.MemberDeclarationHeading.Parse(" /* my class */ @isTest override ");
            Assert.That(cm.Annotations.Count, Is.EqualTo(1));
            Assert.That(cm.Annotations[0].Identifier, Is.EqualTo("IsTest"));
            Assert.That(cm.LeadingComments.Count, Is.EqualTo(1));
            Assert.That(cm.LeadingComments[0], Is.EqualTo(" my class "));
            Assert.That(cm.Modifiers.Count, Is.EqualTo(1));
            Assert.That(cm.Modifiers[0], Is.EqualTo("override"));
        }

        [Test]
        public void MethodOrPropertyDeclarationCanReturnEitherMethodOrProperty()
        {
            var pm = Apex.MethodOrPropertyDeclaration.Parse("void Test(int x) {}");
            var md = pm as MethodDeclarationSyntax;
            Assert.That(md, Is.Not.Null);
            Assert.That(md.ReturnType.Identifier, Is.EqualTo("void"));
            Assert.That(md.Identifier, Is.EqualTo("Test"));
            Assert.That(md.Parameters.Count, Is.EqualTo(1));
            Assert.That(md.Parameters[0].Type.Identifier, Is.EqualTo("int"));
            Assert.That(md.Parameters[0].Identifier, Is.EqualTo("x"));

            var block = md.Body;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Any(), Is.False);

            pm = Apex.MethodOrPropertyDeclaration.Parse("string Test { get; }");
            var pd = pm as PropertyDeclarationSyntax;
            Assert.That(pd, Is.Not.Null);
            Assert.That(pd.Type.Identifier, Is.EqualTo("String"));
            Assert.That(pd.Identifier, Is.EqualTo("Test"));
            Assert.That(pd.Getter, Is.Not.Null);
            Assert.That(pd.Getter.IsEmpty, Is.True);
            Assert.That(pd.Setter, Is.Null);

            // not supported anymore
            Assert.That(() =>
            {
                pm = Apex.MethodOrPropertyDeclaration.Parse("DateTime now = DateTime.Now();");
                var fd = pm as FieldDeclarationSyntax;
                Assert.That(fd, Is.Not.Null);
                Assert.That(fd.Type.Identifier, Is.EqualTo("DateTime"));
                Assert.That(fd.Fields.Count, Is.EqualTo(1));
                Assert.That(fd.Fields[0].Identifier, Is.EqualTo("now"));
                Assert.That(fd.Fields[0].Expression, Is.EqualTo("DateTime.Now()"));
            }, Throws.TypeOf<ParseException>());
        }

        [Test]
        public void ClassDeclarationBodyCanBeEmpty()
        {
            var cd = Apex.ClassDeclarationBody.Parse(" class Test {}");
            Assert.That(cd.IsInterface, Is.False);
            Assert.That(cd.Annotations.Any(), Is.False);
            Assert.That(cd.Methods.Any(), Is.False);
            Assert.That(cd.Modifiers.Any(), Is.False);
            Assert.That(cd.Identifier, Is.EqualTo("Test"));

            cd = Apex.ClassDeclarationBody.Parse(" class Test /* another one */ {}");
            Assert.That(cd.IsInterface, Is.False);
            Assert.That(cd.Annotations.Any(), Is.False);
            Assert.That(cd.Methods.Any(), Is.False);
            Assert.That(cd.Modifiers.Any(), Is.False);
            Assert.That(cd.Identifier, Is.EqualTo("Test"));

            // incomplete class declarations
            Assert.That(() => Apex.ClassDeclarationBody.Parse(" class Test {"), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.ClassDeclarationBody.Parse(" class {}"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void InterfaceDeclarationBodyCanBeEmpty()
        {
            var cd = Apex.ClassDeclarationBody.Parse(" interface Test {}");
            Assert.That(cd.IsInterface, Is.True);
            Assert.That(cd.Annotations.Any(), Is.False);
            Assert.That(cd.Methods.Any(), Is.False);
            Assert.That(cd.Modifiers.Any(), Is.False);
            Assert.That(cd.Identifier, Is.EqualTo("Test"));

            // incomplete class declarations
            Assert.That(() => Apex.ClassDeclarationBody.Parse(" class Test {"), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.ClassDeclarationBody.Parse(" class {}"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void ClassDeclarationCanBeEmpty()
        {
            var cd = Apex.ClassDeclaration.Parse(" class Test {}");
            Assert.That(cd.Annotations.Any(), Is.False);
            Assert.That(cd.Methods.Any(), Is.False);
            Assert.That(cd.Modifiers.Any(), Is.False);
            Assert.That(cd.Identifier, Is.EqualTo("Test"));

            // incomplete class declarations
            Assert.That(() => Apex.ClassDeclaration.Parse(" class Test {"), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.ClassDeclaration.Parse("class {}"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void ClassDeclarationCanBeEmptyWithComments()
        {
            var cd = Apex.ClassDeclaration.Parse(" class Test /* Comment1 */ { /* Comment2 */ } // Comment3");
            Assert.That(cd.Annotations.Any(), Is.False);
            Assert.That(cd.Methods.Any(), Is.False);
            Assert.That(cd.Modifiers.Any(), Is.False);
            Assert.That(cd.Identifier, Is.EqualTo("Test"));
            Assert.That(cd.InnerComments.Count, Is.EqualTo(1));
            Assert.That(cd.InnerComments[0].Trim(), Is.EqualTo("Comment2"));
            Assert.That(cd.TrailingComments.Count, Is.EqualTo(1));
            Assert.That(cd.TrailingComments[0].Trim(), Is.EqualTo("Comment3"));
        }

        [Test]
        public void ClassDeclarationCanHaveAnnotations()
        {
            var cd = Apex.ClassDeclaration.Parse("@one @two class Three {}");
            Assert.That(cd.Annotations.Count, Is.EqualTo(2));
            Assert.That(cd.Annotations[0].Identifier, Is.EqualTo("one"));
            Assert.That(cd.Annotations[1].Identifier, Is.EqualTo("two"));
            Assert.That(cd.BaseType, Is.Null);
            Assert.That(cd.Methods.Any(), Is.False);
            Assert.That(cd.Modifiers.Any(), Is.False);
            Assert.That(cd.Identifier, Is.EqualTo("Three"));

            // bad class declarations
            Assert.That(() => Apex.ClassDeclaration.Parse("@class Test {"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void ClassCanExtendOtherClass()
        {
            var cd = Apex.ClassDeclaration.Parse("class Derived extends Base {}");
            Assert.That(cd.Annotations.Any(), Is.False);
            Assert.That(cd.Modifiers.Any(), Is.False);
            Assert.That(cd.Interfaces.Any(), Is.False);
            Assert.That(cd.BaseType, Is.Not.Null);
            Assert.That(cd.Identifier, Is.EqualTo("Derived"));
            Assert.That(cd.BaseType.Identifier, Is.EqualTo("Base"));

            // bad inheritance list
            Assert.That(() => Apex.ClassDeclaration.Parse("class Derived extends Base, OtherBase {}"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void ClassCanImplementInterfaces()
        {
            var cd = Apex.ClassDeclaration.Parse("class Disposable implements IDisposable {}");
            Assert.That(cd.Annotations.Any(), Is.False);
            Assert.That(cd.Modifiers.Any(), Is.False);
            Assert.That(cd.BaseType, Is.Null);
            Assert.That(cd.Identifier, Is.EqualTo("Disposable"));
            Assert.That(cd.Interfaces.Count, Is.EqualTo(1));
            Assert.That(cd.Interfaces[0].Identifier, Is.EqualTo("IDisposable"));

            cd = Apex.ClassDeclaration.Parse("class MyClass implements IEntity, IMyInterface {}");
            Assert.That(cd.Annotations.Any(), Is.False);
            Assert.That(cd.Modifiers.Any(), Is.False);
            Assert.That(cd.BaseType, Is.Null);
            Assert.That(cd.Identifier, Is.EqualTo("MyClass"));
            Assert.That(cd.Interfaces.Count, Is.EqualTo(2));
            Assert.That(cd.Interfaces[0].Identifier, Is.EqualTo("IEntity"));
            Assert.That(cd.Interfaces[1].Identifier, Is.EqualTo("IMyInterface"));

            // incomplete class declaration
            Assert.That(() => Apex.ClassDeclaration.Parse("class Derived implements {}"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void ClassCanExtendBaseClassAndImplementMultipleInterfaces()
        {
            var cd = Apex.ClassDeclaration.Parse("class Derived extends Base implements IOne, ITwo {}");
            Assert.That(cd.Annotations.Any(), Is.False);
            Assert.That(cd.Modifiers.Any(), Is.False);
            Assert.That(cd.BaseType, Is.Not.Null);
            Assert.That(cd.Identifier, Is.EqualTo("Derived"));
            Assert.That(cd.BaseType.Identifier, Is.EqualTo("Base"));
            Assert.That(cd.Interfaces.Count, Is.EqualTo(2));
            Assert.That(cd.Interfaces[0].Identifier, Is.EqualTo("IOne"));
            Assert.That(cd.Interfaces[1].Identifier, Is.EqualTo("ITwo"));

            // bad inheritance list
            Assert.That(() => Apex.ClassDeclaration.Parse("class Derived extends {}"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void ClassDeclarationBodyCanDeclareMethods()
        {
            var cd = Apex.ClassDeclarationBody.Parse(" class Program { void main() {} }");
            Assert.That(cd.Methods.Any(), Is.True);
            Assert.That(cd.Identifier, Is.EqualTo("Program"));

            var md = cd.Methods.Single();
            Assert.That(md.ReturnType.Identifier, Is.EqualTo("void"));
            Assert.That(md.Identifier, Is.EqualTo("main"));
            Assert.That(md.Parameters.Any(), Is.False);

            // class declarations with bad methods
            Assert.That(() => Apex.ClassDeclarationBody.Parse(" class Test { void Main }"), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.ClassDeclarationBody.Parse(" class Apex { int main() }"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void ClassDeclarationBodyCanDeclareEnums()
        {
            var cd = Apex.ClassDeclarationBody.Parse(" class Dummy { enum Boo { Tru, Fal, Unk } }");
            Assert.That(cd.Methods.Any(), Is.False);
            Assert.That(cd.Enums.Count, Is.EqualTo(1));
            Assert.That(cd.Identifier, Is.EqualTo("Dummy"));

            var ed = cd.Enums.Single();
            Assert.That(ed.Identifier, Is.EqualTo("Boo"));
            Assert.That(ed.Members.Count, Is.EqualTo(3));
            Assert.That(ed.Members[0].Identifier, Is.EqualTo("Tru"));
            Assert.That(ed.Members[1].Identifier, Is.EqualTo("Fal"));
            Assert.That(ed.Members[2].Identifier, Is.EqualTo("Unk"));

            // class declarations with bad methods
            Assert.That(() => Apex.ClassDeclarationBody.Parse(" class Test { enum Boo }"), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.ClassDeclarationBody.Parse(" class Apex { enum Boo{} }"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void ClassDeclarationCanDeclareMethods()
        {
            var cd = Apex.ClassDeclaration.Parse(" class Program { void main() {} }");
            Assert.That(cd.Methods.Any(), Is.True);
            Assert.That(cd.Identifier, Is.EqualTo("Program"));

            var md = cd.Methods.Single();
            Assert.That(md.ReturnType.Identifier, Is.EqualTo("void"));
            Assert.That(md.Identifier, Is.EqualTo("main"));
            Assert.That(md.Parameters.Any(), Is.False);

            // class declarations with bad methods
            Assert.That(() => Apex.ClassDeclaration.Parse(" class Test { void Main }"), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.ClassDeclaration.Parse("class Apex { int main() }"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void ClassDeclarationCanHaveMultipleModifiers()
        {
            var cd = Apex.ClassDeclaration.Parse(" public with   sharing webservice class Program { }");
            Assert.That(cd.Methods.Any(), Is.False);
            Assert.That(cd.Identifier, Is.EqualTo("Program"));

            Assert.That(cd.Modifiers.Count, Is.EqualTo(3));
            Assert.That(cd.Modifiers[0], Is.EqualTo("public"));
            Assert.That(cd.Modifiers[1], Is.EqualTo("with sharing"));
            Assert.That(cd.Modifiers[2], Is.EqualTo("webservice"));

            // class declarations with bad methods
            Assert.That(() => Apex.ClassDeclaration.Parse(" class with Test { }"), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.ClassDeclaration.Parse("class sharing Test { }"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void ClassInitializerIsABlockWithOptionalStaticModifier()
        {
            var ci = Apex.ClassInitializer.Parse(" /* initial value */ { i = 0; } ");
            Assert.That(ci.Body, Is.Not.Null);
            Assert.That(ci.Modifiers.Count, Is.EqualTo(0));
            Assert.That(ci.LeadingComments.Count, Is.EqualTo(1));
            Assert.That(ci.LeadingComments[0].Trim(), Is.EqualTo("initial value"));
            Assert.That(ci.Body.Statements.Count, Is.EqualTo(1));
            Assert.That(ci.Body.Statements[0].Body, Is.EqualTo("i = 0"));

            ci = Apex.ClassInitializer.Parse(" static { counter = 0; } ");
            Assert.That(ci.Body, Is.Not.Null);
            Assert.That(ci.LeadingComments.Count, Is.EqualTo(0));
            Assert.That(ci.Modifiers.Count, Is.EqualTo(1));
            Assert.That(ci.Modifiers[0], Is.EqualTo("static"));
            Assert.That(ci.Body.Statements.Count, Is.EqualTo(1));
            Assert.That(ci.Body.Statements[0].Body, Is.EqualTo("counter = 0"));

            // bad class initializers
            Assert.That(() => Apex.ClassInitializer.Parse("}"), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.ClassInitializer.End().Parse("{}}"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void ClassDeclarationCanHaveInstanceInitializationCode()
        {
            var cd = Apex.ClassDeclaration.Parse(@"class InitializedClass
            {
                // instance initializer
                {
                    System.debug('instance initialization code #1');
                }
                static {
                    System.debug('static initialization code #0');
                }
                // another instance initializer
                {
                    System.debug('instance initialization code #2');
                }
            }");

            Assert.That(cd.Methods.Any(), Is.False);
            Assert.That(cd.Initializers.Count, Is.EqualTo(3));

            var init = cd.Initializers[0];
            Assert.That(init.Modifiers.Count, Is.EqualTo(0));
            Assert.That(init.LeadingComments.Count, Is.EqualTo(1));
            Assert.That(init.LeadingComments[0].Trim(), Is.EqualTo("instance initializer"));
            Assert.That(init.Body, Is.Not.Null);
            Assert.That(init.Body.Statements.Count, Is.EqualTo(1));
            Assert.That(init.Body.Statements[0].Body, Is.EqualTo("System.debug('instance initialization code #1')"));

            init = cd.Initializers[1];
            Assert.That(init.LeadingComments.Count, Is.EqualTo(0));
            Assert.That(init.Modifiers.Count, Is.EqualTo(1));
            Assert.That(init.Modifiers[0], Is.EqualTo("static"));
            Assert.That(init.Body, Is.Not.Null);
            Assert.That(init.Body.Statements.Count, Is.EqualTo(1));
            Assert.That(init.Body.Statements[0].Body, Is.EqualTo("System.debug('static initialization code #0')"));

            init = cd.Initializers[2];
            Assert.That(init.LeadingComments.Count, Is.EqualTo(1));
            Assert.That(init.LeadingComments[0].Trim(), Is.EqualTo("another instance initializer"));
            Assert.That(init.Modifiers.Count, Is.EqualTo(0));
            Assert.That(init.Body, Is.Not.Null);
            Assert.That(init.Body.Statements.Count, Is.EqualTo(1));
            Assert.That(init.Body.Statements[0].Body, Is.EqualTo("System.debug('instance initialization code #2')"));
        }

        [Test]
        public void ClassMemberDeclarationCanBeMethodPropertyOrClass()
        {
            var cm = Apex.ClassMemberDeclaration.Parse("@testFixture public with   sharing class Program { }");
            var cd = cm as ClassDeclarationSyntax;
            Assert.That(cd, Is.Not.Null);
            Assert.That(cd.Methods.Any(), Is.False);
            Assert.That(cd.Identifier, Is.EqualTo("Program"));

            Assert.That(cd.Annotations.Count, Is.EqualTo(1));
            Assert.That(cd.Annotations[0].Identifier, Is.EqualTo("testFixture"));
            Assert.That(cd.Modifiers.Count, Is.EqualTo(2));
            Assert.That(cd.Modifiers[0], Is.EqualTo("public"));
            Assert.That(cd.Modifiers[1], Is.EqualTo("with sharing"));

            cm = Apex.ClassMemberDeclaration.Parse("private Disposable() { return null; }");
            var md = cm as MethodDeclarationSyntax;
            Assert.That(md, Is.Not.Null);

            Assert.That(md.Identifier, Is.EqualTo("Disposable"));
            Assert.That(md.ReturnType.Identifier, Is.EqualTo("Disposable"));
            Assert.That(md.Modifiers.Count, Is.EqualTo(1));
            Assert.That(md.Modifiers[0], Is.EqualTo("private"));

            var block = md.Body;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(1));
            Assert.That((block.Statements[0] as ReturnStatementSyntax).Expression.ExpressionString, Is.EqualTo("null"));

            cm = Apex.ClassMemberDeclaration.Parse("@required Boolean flag { set { throw; } get; }");
            var pd = cm as PropertyDeclarationSyntax;
            Assert.That(pd, Is.Not.Null);

            Assert.That(pd.Identifier, Is.EqualTo("flag"));
            Assert.That(pd.Type.Identifier, Is.EqualTo("Boolean"));
            Assert.That(pd.Getter, Is.Not.Null);
            Assert.That(pd.Getter.IsEmpty, Is.True);

            Assert.That(pd.Setter, Is.Not.Null);
            block = pd.Setter.Body;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(1));
            Assert.That(block.Statements[0], Is.InstanceOf<ThrowStatementSyntax>());
            Assert.That(pd.Annotations.Count, Is.EqualTo(1));
            Assert.That(pd.Annotations[0].Identifier, Is.EqualTo("required"));

            cm = Apex.ClassMemberDeclaration.Parse("className Test { get; set; }");
            pd = cm as PropertyDeclarationSyntax;
            Assert.That(pd, Is.Not.Null);
            Assert.That(pd.Getter, Is.Not.Null);
            Assert.That(pd.Setter, Is.Not.Null);
            Assert.That(pd.Getter.IsEmpty, Is.True);
            Assert.That(pd.Setter.IsEmpty, Is.True);

            cm = Apex.ClassMemberDeclaration.Parse("int a;");
            var fd = cm as FieldDeclarationSyntax;
            Assert.That(fd, Is.Not.Null);
            Assert.That(fd.Type, Is.Not.Null);
            Assert.That(fd.Fields, Is.Not.Null);
            Assert.That(fd.Fields.Count, Is.EqualTo(1));

            cm = Apex.ClassMemberDeclaration.Parse("int a = 1;");
            fd = cm as FieldDeclarationSyntax;
            Assert.That(fd, Is.Not.Null);
            Assert.That(fd.Type, Is.Not.Null);
            Assert.That(fd.Fields, Is.Not.Null);
            Assert.That(fd.Fields.Count, Is.EqualTo(1));

            cm = Apex.ClassMemberDeclaration.Parse("int a, b;");
            fd = cm as FieldDeclarationSyntax;
            Assert.That(fd, Is.Not.Null);
            Assert.That(fd.Type, Is.Not.Null);
            Assert.That(fd.Fields, Is.Not.Null);
            Assert.That(fd.Fields.Count, Is.EqualTo(2));

            cm = Apex.ClassMemberDeclaration.Parse("int a = 1, b = 2;");
            fd = cm as FieldDeclarationSyntax;
            Assert.That(fd, Is.Not.Null);
            Assert.That(fd.Type, Is.Not.Null);
            Assert.That(fd.Fields, Is.Not.Null);
            Assert.That(fd.Fields.Count, Is.EqualTo(2));

            cm = Apex.ClassMemberDeclaration.Parse("int a = 1, /* comment */ b = 2;");
            fd = cm as FieldDeclarationSyntax;
            Assert.That(fd, Is.Not.Null);
            Assert.That(fd.Type, Is.Not.Null);
            Assert.That(fd.Fields, Is.Not.Null);
            Assert.That(fd.Fields.Count, Is.EqualTo(2));
        }

        [Test]
        public void EnumMemberDeclarationIsAnIdenfierWithPossibleComments()
        {
            var em = Apex.EnumMember.Parse(" /* default */ @test SomeValue ");
            Assert.That(em.LeadingComments.Count, Is.EqualTo(1));
            Assert.That(em.LeadingComments[0].Trim(), Is.EqualTo("default"));
            Assert.That(em.Annotations.Count, Is.EqualTo(1));
            Assert.That(em.Annotations[0].Identifier, Is.EqualTo("test"));
            Assert.That(em.Identifier, Is.EqualTo("SomeValue"));

            em = Apex.EnumMember.End().Parse(" SomeValue /* some value */");
            Assert.That(em.Annotations.Count, Is.EqualTo(0));
            Assert.That(em.Identifier, Is.EqualTo("SomeValue"));

            Assert.That(() => Apex.EnumMember.Parse(" enum "), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void EnumDeclarationIsANamedListOfCommaDelimitedIdentifiers()
        {
            var en = Apex.EnumDeclaration.Parse(" enum Boo { Tru, Fa } ");
            Assert.That(en.Identifier, Is.EqualTo("Boo"));
            Assert.That(en.Modifiers.Count, Is.EqualTo(0));
            Assert.That(en.LeadingComments.Count, Is.EqualTo(0));
            Assert.That(en.Annotations.Count, Is.EqualTo(0));
            Assert.That(en.Members.Count, Is.EqualTo(2));
            Assert.That(en.Members[0].Identifier, Is.EqualTo("Tru"));
            Assert.That(en.Members[1].Identifier, Is.EqualTo("Fa"));

            en = Apex.EnumDeclaration.Parse(" /* Months */ @test public enum Month { /* January */ Jan, Mar, Dec } ");
            Assert.That(en.Identifier, Is.EqualTo("Month"));
            Assert.That(en.Modifiers.Count, Is.EqualTo(1));
            Assert.That(en.Modifiers[0], Is.EqualTo("public"));
            Assert.That(en.LeadingComments.Count, Is.EqualTo(1));
            Assert.That(en.LeadingComments[0].Trim(), Is.EqualTo("Months"));
            Assert.That(en.Annotations.Count, Is.EqualTo(1));
            Assert.That(en.Annotations[0].Identifier, Is.EqualTo("test"));
            Assert.That(en.Members.Count, Is.EqualTo(3));
            Assert.That(en.Members[0].Identifier, Is.EqualTo("Jan"));
            Assert.That(en.Members[0].LeadingComments.Count, Is.EqualTo(1));
            Assert.That(en.Members[0].LeadingComments[0].Trim(), Is.EqualTo("January"));
            Assert.That(en.Members[1].Identifier, Is.EqualTo("Mar"));
            Assert.That(en.Members[2].Identifier, Is.EqualTo("Dec"));

            en = Apex.EnumDeclaration.Parse(" enum Boo /* Boolean */ { Tru, Fa } ");
            Assert.That(en.Identifier, Is.EqualTo("Boo"));
            Assert.That(en.Modifiers.Count, Is.EqualTo(0));
            Assert.That(en.LeadingComments.Count, Is.EqualTo(0));
            Assert.That(en.Annotations.Count, Is.EqualTo(0));
            Assert.That(en.Members.Count, Is.EqualTo(2));
            Assert.That(en.Members[0].Identifier, Is.EqualTo("Tru"));
            Assert.That(en.Members[1].Identifier, Is.EqualTo("Fa"));
        }

        [Test]
        public void KeywordExpressionStatementHandlesInsertDeleteAndReturn()
        {
            var ret = Apex.ReturnStatement.Parse("  return contact; ");
            Assert.That(ret.Expression.ExpressionString, Is.EqualTo("contact"));
            ret = Apex.ReturnStatement.Parse("  return; ");
            Assert.That(ret.Expression, Is.Null);

            var ins = Apex.InsertStatement.Parse("  insert contact; ");
            Assert.That(ins.Expression.ExpressionString, Is.EqualTo("contact"));

            var del = Apex.DeleteStatement.Parse("  delete\tuser;");
            Assert.That(del.Expression.ExpressionString, Is.EqualTo("user"));

            var upd = Apex.UpdateStatement.Parse("  update \r\n items;");
            Assert.That(upd.Expression.ExpressionString, Is.EqualTo("items"));

            Assert.That(() => Apex.InsertStatement.Parse(" insert ;"), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.DeleteStatement.Parse(" delete ;"), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.UpdateStatement.Parse(" update ;"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void UnknownGenericStatementIsAnythingExceptBlockEndingWithATerminator()
        {
            var stmt = Apex.UnknownGenericStatement.Parse("return 'Hello World';");
            Assert.That(stmt.Body, Is.EqualTo("return 'Hello World'"));

            Assert.That(() => Apex.UnknownGenericStatement.Parse("if {}"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void StringLiteralIsAnExpressionInSingleQuotes()
        {
            var str = Apex.StringLiteral.Parse("  'Hello'  ");
            Assert.That(str, Is.EqualTo("'Hello'"));

            str = Apex.StringLiteral.Parse(@"   'wo\rld\'!'  ");
            Assert.That(str, Is.EqualTo(@"'wo\rld\'!'"));

            str = Apex.StringLiteral.Parse(@"   '  wo\rld\'!  '  ");
            Assert.That(str, Is.EqualTo(@"'  wo\rld\'!  '"));

            Assert.That(() => Apex.StringLiteral.Parse("'"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void GenericExpressionInBracesCanBeAnythingProvidedThatBracesAreMatched()
        {
            var expr = Apex.GenericExpressionInBraces().Parse("(something.IsEmpty)");
            Assert.That(expr, Is.EqualTo("something.IsEmpty"));

            expr = Apex.GenericExpressionInBraces().Parse(" ( something.IsEmpty( ) ) ");
            Assert.That(expr, Is.EqualTo("something.IsEmpty()"));

            Assert.That(() => Apex.GenericExpressionInBraces().Parse("(something.IsEmpty(()"), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.GenericExpressionInBraces().Parse("("), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.GenericExpressionInBraces().Parse(")"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void GenericExpressionCanBeAnythingProvidedThatBracesAreMatched()
        {
            var expr = Apex.GenericExpression.Parse("something.IsEmpty()");
            Assert.That(expr, Is.EqualTo("something.IsEmpty()"));

            expr = Apex.GenericExpression.Parse("(something.IsEmpty)");
            Assert.That(expr, Is.EqualTo("(something.IsEmpty)"));

            expr = Apex.GenericExpression.Parse(" ( something.IsEmpty( ) ) ");
            Assert.That(expr, Is.EqualTo("(something.IsEmpty())"));

            expr = Apex.GenericExpression.Parse("(a, b, c(d, e))");
            Assert.That(expr, Is.EqualTo("(a, b, c(d, e))"));

            expr = Apex.GenericExpression.Parse("[select a, b from users]");
            Assert.That(expr, Is.EqualTo("[select a, b from users]"));

            expr = Apex.GenericExpression.Parse("';'");
            Assert.That(expr, Is.EqualTo("';'"));

            expr = Apex.GenericExpression.Parse(" new Map<string, string> ");
            Assert.That(expr, Is.EqualTo("new Map<String, String>"));

            Assert.That(() => Apex.GenericExpression.Parse("(something.IsEmpty(()"), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.GenericExpression.Parse("("), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.GenericExpression.Parse(")"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void GenericNewExpressionIsANewKeywordFollowedByATypeReference()
        {
            var nx = Apex.GenericNewExpression.Parse(" new string ");
            Assert.That(nx, Is.EqualTo("new String"));

            nx = Apex.GenericNewExpression.Parse(" new Map<string, string> ");
            Assert.That(nx, Is.EqualTo("new Map<String, String>"));

            nx = Apex.GenericNewExpression.Parse(" new Map< List < string, boolean >, string> ");
            Assert.That(nx, Is.EqualTo("new Map<List<String, Boolean>, String>"));

            Assert.That(() => Apex.GenericNewExpression.Parse(" new "), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.GenericNewExpression.End().Parse(" new map <>"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void SimpleIfStatementCanCompileWithoutElseBranch()
        {
            var ifstmt = Apex.IfStatement.Parse("if (true) return null;");
            Assert.That(ifstmt.Expression.ExpressionString, Is.EqualTo("true"));
            Assert.That((ifstmt.ThenStatement as ReturnStatementSyntax).Expression.ExpressionString, Is.EqualTo("null"));
            Assert.That(ifstmt.ElseStatement, Is.Null);

            Assert.That(() => Apex.IfStatement.Parse("if {}"), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.IfStatement.Parse("if )"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void IfStatementCanCompileWithElseBranch()
        {
            var ifstmt = Apex.IfStatement.Parse("if (false) return 'yes'; else return 'no';");
            Assert.That(ifstmt.Expression.ExpressionString, Is.EqualTo("false"));
            Assert.That((ifstmt.ThenStatement as ReturnStatementSyntax).Expression.ExpressionString, Is.EqualTo("'yes'"));
            Assert.That((ifstmt.ElseStatement as ReturnStatementSyntax).Expression.ExpressionString, Is.EqualTo("'no'"));

            Assert.That(() => Apex.IfStatement.End().Parse("if (true) return null; else}"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void IfStatementCanCompileWithACommentBeforeTheElseBranch()
        {
            var ifstmt = Apex.IfStatement.Parse("if (false) return 'yes'; /* oops */ else return 'no';");
            Assert.That(ifstmt.Expression.ExpressionString, Is.EqualTo("false"));
            Assert.That((ifstmt.ThenStatement as ReturnStatementSyntax).Expression.ExpressionString, Is.EqualTo("'yes'"));
            Assert.That((ifstmt.ElseStatement as ReturnStatementSyntax).Expression.ExpressionString, Is.EqualTo("'no'"));

            Assert.That(() => Apex.IfStatement.End().Parse("if (true) return null; else"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void IfStatementCanHaveBlocksForThenAndElseBranches()
        {
            var ifstmt = Apex.IfStatement.Parse("if (false) { return 'yes'; } else { return 'no'; }");
            Assert.That(ifstmt.Expression.ExpressionString, Is.EqualTo("false"));

            var block = ifstmt.ThenStatement as BlockSyntax;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(1));
            Assert.That((block.Statements[0] as ReturnStatementSyntax).Expression.ExpressionString, Is.EqualTo("'yes'"));

            block = ifstmt.ElseStatement as BlockSyntax;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(1));
            Assert.That((block.Statements[0] as ReturnStatementSyntax).Expression.ExpressionString, Is.EqualTo("'no'"));

            Assert.That(() => Apex.IfStatement.End().Parse("if (true) {return null; else {}"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void ForEachStatementHasAnExpressionAndABody()
        {
            var forStmt = Apex.ForEachStatement.Parse(@"
            for (Contact c : contacts)
            {
                System.debug(c.Email);
            }");

            Assert.That(forStmt.Type.Identifier, Is.EqualTo("Contact"));
            Assert.That(forStmt.Identifier, Is.EqualTo("c"));
            Assert.That(forStmt.Expression.ExpressionString, Is.EqualTo("contacts"));

            var blockStmt = forStmt.Statement as BlockSyntax;
            Assert.That(blockStmt, Is.Not.Null);
            Assert.That(blockStmt.Statements.Count, Is.EqualTo(1));
            Assert.That(blockStmt.Statements[0].Body, Is.EqualTo("System.debug(c.Email)"));

            Assert.That(() => Apex.ForEachStatement.Parse("for (;;) {}"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void ForStatementHasAnExpressionAndABody()
        {
            var forStmt = Apex.ForStatement.Parse(@"
            for (;;)
            {
                System.debug(c.Email);
            }");
            Assert.That(forStmt, Is.Not.Null);
            Assert.That(forStmt.Declaration, Is.Null);
            Assert.That(forStmt.Condition, Is.Null);
            Assert.That(forStmt.Incrementors, Is.Not.Null);
            Assert.That(forStmt.Incrementors.Any(), Is.False);

            var blockStmt = forStmt.Statement as BlockSyntax;
            Assert.That(blockStmt, Is.Not.Null);
            Assert.That(blockStmt.Statements.Count, Is.EqualTo(1));
            Assert.That(blockStmt.Statements[0].Body, Is.EqualTo("System.debug(c.Email)"));

            Assert.That(() => Apex.ForStatement.Parse("for {}"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void DoStatementHasABodyAndAnExpression()
        {
            var doWhileStmt = Apex.DoStatement.Parse(@"
            do
            {
                list.add(c.Email);
            }
            while (list.isEmpty());");

            Assert.That(doWhileStmt, Is.Not.Null);
            Assert.That(doWhileStmt.Expression.ExpressionString, Is.EqualTo("list.isEmpty()"));

            var blockStmt = doWhileStmt.Statement as BlockSyntax;
            Assert.That(blockStmt, Is.Not.Null);
            Assert.That(blockStmt.Statements.Count, Is.EqualTo(1));
            Assert.That(blockStmt.Statements[0].Body, Is.EqualTo("list.add(c.Email)"));

            Assert.That(() => Apex.ForStatement.Parse("do {} while;"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void VariableDeclarationCanDeclareOneOrMoreVariablesWithOptionalInitializerExpressions()
        {
            var variable = Apex.VariableDeclaration.Parse(" int x ; ");
            Assert.That(variable.Type.Identifier, Is.EqualTo("int"));
            Assert.That(variable.Type.IsArray, Is.False);
            Assert.That(variable.Variables.Count, Is.EqualTo(1));
            Assert.That(variable.Variables[0].Identifier, Is.EqualTo("x"));
            Assert.That(variable.Variables[0].Expression, Is.Null);

            variable = Apex.VariableDeclaration.Parse(" string name, lastName; ");
            Assert.That(variable.Type.Identifier, Is.EqualTo("String"));
            Assert.That(variable.Type.IsArray, Is.False);
            Assert.That(variable.Variables.Count, Is.EqualTo(2));
            Assert.That(variable.Variables[0].Identifier, Is.EqualTo("name"));
            Assert.That(variable.Variables[0].Expression, Is.Null);
            Assert.That(variable.Variables[1].Identifier, Is.EqualTo("lastName"));
            Assert.That(variable.Variables[1].Expression, Is.Null);

            variable = Apex.VariableDeclaration.Parse(" Map<string, DateTime>[] dates = GetDates(), temp, other; ");
            Assert.That(variable.Type.Identifier, Is.EqualTo("Map"));
            Assert.That(variable.Type.IsArray, Is.True);
            Assert.That(variable.Type.TypeParameters.Count, Is.EqualTo(2));
            Assert.That(variable.Type.TypeParameters[0].Identifier, Is.EqualTo("String"));
            Assert.That(variable.Type.TypeParameters[1].Identifier, Is.EqualTo("Datetime"));
            Assert.That(variable.Variables.Count, Is.EqualTo(3));
            Assert.That(variable.Variables[0].Identifier, Is.EqualTo("dates"));
            Assert.That(variable.Variables[0].Expression.ExpressionString, Is.EqualTo("GetDates()"));
            Assert.That(variable.Variables[1].Identifier, Is.EqualTo("temp"));
            Assert.That(variable.Variables[1].Expression, Is.Null);
            Assert.That(variable.Variables[2].Identifier, Is.EqualTo("other"));
            Assert.That(variable.Variables[2].Expression, Is.Null);

            // incomplete variable declarations
            Assert.That(() => Apex.VariableDeclarator.End().Parse("int x = "), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.VariableDeclarator.End().Parse("char c, b = ;"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void VariableDeclarationCanHaveExpressionsWithCommasInIt()
        {
            var variable = Apex.VariableDeclaration.Parse("int a = test(1,2,3);");
            Assert.That(variable.Type.Identifier, Is.EqualTo("int"));
            Assert.That(variable.Variables.Count, Is.EqualTo(1));
            Assert.That(variable.Variables[0].Identifier, Is.EqualTo("a"));
            Assert.That(variable.Variables[0].Expression.ExpressionString, Is.EqualTo("test(1,2,3)"));

            variable = Apex.VariableDeclaration.Parse("int x = new[] {1,2,3};");
            Assert.That(variable.Type.Identifier, Is.EqualTo("int"));
            Assert.That(variable.Variables.Count, Is.EqualTo(1));
            Assert.That(variable.Variables[0].Identifier, Is.EqualTo("x"));
            Assert.That(variable.Variables[0].Expression.ExpressionString, Is.EqualTo("new[]{1,2,3}"));
        }

        [Test]
        public void VariableDeclaratorIsAnIdentifierFollowedByOptionalExpression()
        {
            var variable = Apex.VariableDeclarator.Parse(" name = 'Bozo'");
            Assert.That(variable.Identifier, Is.EqualTo("name"));
            Assert.That(variable.Expression.ExpressionString, Is.EqualTo("'Bozo'"));

            variable = Apex.VariableDeclarator.Parse(" date ");
            Assert.That(variable.Identifier, Is.EqualTo("date"));
            Assert.That(variable.Expression, Is.Null);

            variable = Apex.VariableDeclarator.Parse(" now = DateTime.Now()");
            Assert.That(variable.Identifier, Is.EqualTo("now"));
            Assert.That(variable.Expression.ExpressionString, Is.EqualTo("DateTime.Now()"));

            // incomplete variable declarator
            Assert.That(() => Apex.VariableDeclarator.End().Parse("x = "), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.VariableDeclarator.End().Parse("y = ;"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void WhileStatementHasAnExpressionAndABody()
        {
            var whileStmt = Apex.WhileStatement.Parse(@"
            while (list.isEmpty())
            {
                list.add(c.Email);
            }");

            Assert.That(whileStmt, Is.Not.Null);
            Assert.That(whileStmt.Expression.ExpressionString, Is.EqualTo("list.isEmpty()"));

            var blockStmt = whileStmt.Statement as BlockSyntax;
            Assert.That(blockStmt, Is.Not.Null);
            Assert.That(blockStmt.Statements.Count, Is.EqualTo(1));
            Assert.That(blockStmt.Statements[0].Body, Is.EqualTo("list.add(c.Email)"));

            Assert.That(() => Apex.ForStatement.Parse("while true {}"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void BreakStatementHasNoParameters()
        {
            var breakStmt = Apex.BreakStatement.Parse(" break ; ");
            Assert.That(breakStmt, Is.Not.Null);

            Assert.That(() => Apex.BreakStatement.Parse("break"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void ContinueStatementHasNoParameters()
        {
            var contStmt = Apex.ContinueStatement.Parse(" continue ; ");
            Assert.That(contStmt, Is.Not.Null);

            Assert.That(() => Apex.ContinueStatement.Parse("continue"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void RunAsMethodHasSpecialSyntaxHenceIsHandledAsAStatement()
        {
            var runAs = Apex.RunAsStatement.Parse(@"
            System.RunAs(new Version(1, 0)) {
                System.debug('wow!');
            }");
            Assert.That(runAs.Expression.ExpressionString, Is.EqualTo("new Version(1, 0)"));
            var block = runAs.Statement as BlockSyntax;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(1));
            Assert.That(block.Statements[0].Body, Is.EqualTo("System.debug('wow!')"));

            runAs = Apex.RunAsStatement.Parse(@"
            System.RunAs(new Version(1, 0))
                System.debug('wow!');");
            Assert.That(runAs.Expression.ExpressionString, Is.EqualTo("new Version(1, 0)"));
            Assert.That(runAs.Statement, Is.Not.Null);
            Assert.That(runAs.Statement.Body, Is.EqualTo("System.debug('wow!')"));
        }

        [Test]
        public void ThrowStatementIsParsed()
        {
            var thr = Apex.ThrowStatement.Parse(" throw new NotImplementedException('Oops');");
            Assert.That(thr, Is.Not.Null);
            Assert.That(thr.Expression.ExpressionString, Is.EqualTo("new NotImplementedException('Oops')"));

            thr = Apex.ThrowStatement.Parse(" throw;");
            Assert.That(thr, Is.Not.Null);
            Assert.That(thr.Expression, Is.Null);
        }

        [Test]
        public void StatementRuleParsesStatementsOfAnyKind()
        {
            var stmt = Apex.Statement.Parse("if (false) return 'yes'; else return 'no';");
            var ifstmt = stmt as IfStatementSyntax;
            Assert.That(ifstmt, Is.Not.Null);
            Assert.That(ifstmt.Expression.ExpressionString, Is.EqualTo("false"));
            var ret = ifstmt.ThenStatement as ReturnStatementSyntax;
            Assert.That(ret, Is.Not.Null);
            Assert.That(ret.Expression, Is.Not.Null);
            Assert.That(ret.Expression.ExpressionString, Is.EqualTo("'yes'"));
            ret = ifstmt.ElseStatement as ReturnStatementSyntax;
            Assert.That(ret, Is.Not.Null);
            Assert.That(ret.Expression, Is.Not.Null);
            Assert.That(ret.Expression.ExpressionString, Is.EqualTo("'no'"));

            stmt = Apex.Statement.Parse("{ return x; }");
            var blockStmt = stmt as BlockSyntax;
            Assert.That(blockStmt, Is.Not.Null);
            Assert.That(blockStmt.Statements.Count, Is.EqualTo(1));
            ret = blockStmt.Statements[0] as ReturnStatementSyntax;
            Assert.That(ret, Is.Not.Null);
            Assert.That(ret.Expression, Is.Not.Null);
            Assert.That(ret.Expression.ExpressionString, Is.EqualTo("x"));

            stmt = Apex.Statement.Parse("return 'Hello World';");
            ret = stmt as ReturnStatementSyntax;
            Assert.That(ret, Is.Not.Null);
            Assert.That(ret.Expression, Is.Not.Null);
            Assert.That(ret.Expression.ExpressionString, Is.EqualTo("'Hello World'"));

            stmt = Apex.Statement.Parse("insert something;");
            var ins = stmt as InsertStatementSyntax;
            Assert.That(ins, Is.Not.Null);
            Assert.That(ins.Expression.ExpressionString, Is.EqualTo("something"));

            stmt = Apex.Statement.Parse("return null;");
            ret = stmt as ReturnStatementSyntax;
            Assert.That(ret, Is.Not.Null);
            Assert.That(ret.Expression.ExpressionString, Is.EqualTo("null"));

            stmt = Apex.Statement.Parse(@"
            for (Contact c : contacts)
            {
                System.debug(c.Email);
            }");
            var forEachStmt = stmt as ForEachStatementSyntax;
            Assert.That(forEachStmt, Is.Not.Null);
            Assert.That(forEachStmt.Type.Identifier, Is.EqualTo("Contact"));
            Assert.That(forEachStmt.Identifier, Is.EqualTo("c"));
            Assert.That(forEachStmt.Expression.ExpressionString, Is.EqualTo("contacts"));

            blockStmt = forEachStmt.Statement as BlockSyntax;
            Assert.That(blockStmt, Is.Not.Null);
            Assert.That(blockStmt.Statements.Count, Is.EqualTo(1));
            Assert.That(blockStmt.Statements[0].Body, Is.EqualTo("System.debug(c.Email)"));

            stmt = Apex.ForStatement.Parse(@"
            for (;;)
            {
                System.debug(c.Email);
            }");
            var forStmt = stmt as ForStatementSyntax;
            Assert.That(forStmt, Is.Not.Null);
            Assert.That(forStmt.Declaration, Is.Null);
            Assert.That(forStmt.Condition, Is.Null);
            Assert.That(forStmt.Incrementors, Is.Not.Null);
            Assert.That(forStmt.Incrementors.Any(), Is.False);

            blockStmt = forStmt.Statement as BlockSyntax;
            Assert.That(blockStmt, Is.Not.Null);
            Assert.That(blockStmt.Statements.Count, Is.EqualTo(1));
            Assert.That(blockStmt.Statements[0].Body, Is.EqualTo("System.debug(c.Email)"));

            stmt = Apex.Statement.Parse(@"
            do
            {
                break;
            }
            while (list.isEmpty());");

            var doWhileStmt = stmt as DoStatementSyntax;
            Assert.That(doWhileStmt, Is.Not.Null);
            Assert.That(doWhileStmt.Expression.ExpressionString, Is.EqualTo("list.isEmpty()"));

            blockStmt = doWhileStmt.Statement as BlockSyntax;
            Assert.That(blockStmt, Is.Not.Null);
            Assert.That(blockStmt.Statements.Count, Is.EqualTo(1));
            var breakStmt = blockStmt.Statements[0] as BreakStatementSyntax;
            Assert.That(breakStmt, Is.Not.Null);

            stmt = Apex.Statement.Parse(@"
            while (list.isEmpty())
            {
                list.add(c.Email);
            }");

            var whileStmt = stmt as WhileStatementSyntax;
            Assert.That(whileStmt, Is.Not.Null);
            Assert.That(whileStmt.Expression.ExpressionString, Is.EqualTo("list.isEmpty()"));

            blockStmt = whileStmt.Statement as BlockSyntax;
            Assert.That(blockStmt, Is.Not.Null);
            Assert.That(blockStmt.Statements.Count, Is.EqualTo(1));
            Assert.That(blockStmt.Statements[0].Body, Is.EqualTo("list.add(c.Email)"));

            stmt = Apex.Statement.Parse(@" int x = 10;");
            var varDecl = stmt as VariableDeclarationSyntax;
            Assert.That(varDecl, Is.Not.Null);

            stmt = Apex.Statement.Parse(@"
            System.RunAs(new Version(1, 0)) {
                System.debug('wow!');
            }");
            var runAs = stmt as RunAsStatementSyntax;
            Assert.That(runAs, Is.Not.Null);
            Assert.That(runAs.Expression.ExpressionString, Is.EqualTo("new Version(1, 0)"));
            var block = runAs.Statement as BlockSyntax;
            Assert.That(block, Is.Not.Null);
            Assert.That(block.Statements.Count, Is.EqualTo(1));
            Assert.That(block.Statements[0].Body, Is.EqualTo("System.debug('wow!')"));

            stmt = Apex.Statement.Parse("  insert contact; ");
            ins = stmt as InsertStatementSyntax;
            Assert.That(ins, Is.Not.Null);
            Assert.That(ins.Expression.ExpressionString, Is.EqualTo("contact"));

            stmt = Apex.Statement.Parse("  delete\tuser;");
            var del = stmt as DeleteStatementSyntax;
            Assert.That(del, Is.Not.Null);
            Assert.That(del.Expression.ExpressionString, Is.EqualTo("user"));

            stmt = Apex.Statement.Parse("  update \r\n items;");
            var upd = stmt as UpdateStatementSyntax;
            Assert.That(upd, Is.Not.Null);
            Assert.That(upd.Expression.ExpressionString, Is.EqualTo("items"));

            stmt = Apex.Statement.Parse("  upsert contact; ");
            var ups = stmt as UpsertStatementSyntax;
            Assert.That(ups, Is.Not.Null);
            Assert.That(ups.Expression.ExpressionString, Is.EqualTo("contact"));

            stmt = Apex.Statement.Parse(" throw new NotImplementedException('Oops');");
            var thr = stmt as ThrowStatementSyntax;
            Assert.That(thr, Is.Not.Null);
            Assert.That(thr.Expression.ExpressionString, Is.EqualTo("new NotImplementedException('Oops')"));

            stmt = Apex.Statement.Parse(" switch on x { when y { return; } when else { return; } }");
            var swst = stmt as SwitchStatementSyntax;
            Assert.That(swst, Is.Not.Null);
            Assert.That(swst.Expression.ExpressionString, Is.EqualTo("x"));
            Assert.That(swst.WhenClauses.Count, Is.EqualTo(2));
        }

        [Test]
        public void StatementRuleSupportsComments()
        {
            var stmt = Apex.Statement.Parse(@"
            // this is a dumb comment
            if (false) return 'yes'; else return 'no';");
            var ifstmt = stmt as IfStatementSyntax;
            Assert.That(ifstmt, Is.Not.Null);
            Assert.That(ifstmt.Expression.ExpressionString, Is.EqualTo("false"));
            Assert.That((ifstmt.ThenStatement as ReturnStatementSyntax).Expression.ExpressionString, Is.EqualTo("'yes'"));
            Assert.That((ifstmt.ElseStatement as ReturnStatementSyntax).Expression.ExpressionString, Is.EqualTo("'no'"));

            stmt = Apex.Statement.Parse("/* here goes the block statement */ { return x; }");
            var blockStmt = stmt as BlockSyntax;
            Assert.That(blockStmt, Is.Not.Null);
            Assert.That(blockStmt.Statements.Count, Is.EqualTo(1));
            Assert.That((blockStmt.Statements[0] as ReturnStatementSyntax).Expression.ExpressionString, Is.EqualTo("x"));

            stmt = Apex.Statement.Parse("/* greeting //*/ return 'Hello World';");
            Assert.That((stmt as ReturnStatementSyntax).Expression.ExpressionString, Is.EqualTo("'Hello World'"));
        }

        [Test]
        public void CatchExpressionClauseIsATypeAndNameInBraces()
        {
            var cexpr = Apex.CatchExpressionTypeName.Parse(" ( exception )");
            Assert.That(cexpr.Type.Identifier, Is.EqualTo("Exception"));
            Assert.That(cexpr.Identifier, Is.Null);

            cexpr = Apex.CatchExpressionTypeName.Parse("(NullReferenceException ex   )");
            Assert.That(cexpr.Type.Identifier, Is.EqualTo("NullReferenceException"));
            Assert.That(cexpr.Identifier, Is.EqualTo("ex"));

            Assert.That(() => Apex.CatchExpressionTypeName.Parse("()"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void CatchExpressionClauseCanHaveTypeNameOrNothing()
        {
            var cexpr = Apex.CatchClause.Parse("catch ( exception ) { return; }");
            Assert.That(cexpr.Type.Identifier, Is.EqualTo("Exception"));
            Assert.That(cexpr.Identifier, Is.Null);
            Assert.That(cexpr.Block, Is.Not.Null);
            Assert.That(cexpr.Block.Statements.Count, Is.EqualTo(1));

            cexpr = Apex.CatchClause.Parse("catch (NullReferenceException ex   ) { break; }");
            Assert.That(cexpr.Type.Identifier, Is.EqualTo("NullReferenceException"));
            Assert.That(cexpr.Identifier, Is.EqualTo("ex"));
            Assert.That(cexpr.Block, Is.Not.Null);
            Assert.That(cexpr.Block.Statements.Count, Is.EqualTo(1));

            cexpr = Apex.CatchClause.Parse("catch { throw; }");
            Assert.That(cexpr.Type, Is.Null);
            Assert.That(cexpr.Identifier, Is.Null);
            Assert.That(cexpr.Block, Is.Not.Null);
            Assert.That(cexpr.Block.Statements.Count, Is.EqualTo(1));

            Assert.That(() => Apex.CatchClause.Parse("catch () {}"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void FinallyClauseIsParsed()
        {
            var fc = Apex.FinallyClause.Parse("   finally { /* nothing here */ return; } ");
            Assert.That(fc.Block, Is.Not.Null);
            Assert.That(fc.Block.Statements.Count, Is.EqualTo(1));

            Assert.That(() => Apex.FinallyClause.Parse("finally () {}"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void TryCatchStatementCanHaveTypeNameOrNothing()
        {
            var ts = Apex.TryCatchFinallyStatement.Parse(" try { break; } catch ( exception ) { return; }");
            Assert.That(ts.Block, Is.Not.Null);
            Assert.That(ts.Block.Statements.Count, Is.EqualTo(1));
            Assert.That(ts.Catches.Count, Is.EqualTo(1));
            var cexpr = ts.Catches[0];
            Assert.That(cexpr.Type.Identifier, Is.EqualTo("Exception"));
            Assert.That(cexpr.Identifier, Is.Null);
            Assert.That(cexpr.Block, Is.Not.Null);
            Assert.That(cexpr.Block.Statements.Count, Is.EqualTo(1));

            ts = Apex.TryCatchFinallyStatement.Parse("try { /* nothing */ } catch (NullReferenceException ex) { break; } catch { throw; }");
            Assert.That(ts.Block, Is.Not.Null);
            Assert.That(ts.Block.Statements.Count, Is.EqualTo(0));
            Assert.That(ts.Catches.Count, Is.EqualTo(2));

            cexpr = ts.Catches[0];
            Assert.That(cexpr.Type.Identifier, Is.EqualTo("NullReferenceException"));
            Assert.That(cexpr.Identifier, Is.EqualTo("ex"));
            Assert.That(cexpr.Block, Is.Not.Null);
            Assert.That(cexpr.Block.Statements.Count, Is.EqualTo(1));

            cexpr = ts.Catches[1];
            Assert.That(cexpr.Type, Is.Null);
            Assert.That(cexpr.Identifier, Is.Null);
            Assert.That(cexpr.Block, Is.Not.Null);
            Assert.That(cexpr.Block.Statements.Count, Is.EqualTo(1));

            ts = Apex.TryCatchFinallyStatement.Parse(" try { break; } catch { return; } finally { throw; }");
            Assert.That(ts.Block, Is.Not.Null);
            Assert.That(ts.Block.Statements.Count, Is.EqualTo(1));
            Assert.That(ts.Catches.Count, Is.EqualTo(1));
            cexpr = ts.Catches[0];
            Assert.That(cexpr.Type, Is.Null);
            Assert.That(cexpr.Identifier, Is.Null);
            Assert.That(cexpr.Block, Is.Not.Null);
            Assert.That(cexpr.Block.Statements.Count, Is.EqualTo(1));
            Assert.That(ts.Finally, Is.Not.Null);
            Assert.That(ts.Finally.Block, Is.Not.Null);
            Assert.That(ts.Finally.Block.Statements.Count, Is.EqualTo(1));

            ts = Apex.TryCatchFinallyStatement.Parse(@"
            try // leading for block
            { // inside the block
            } // trailing for try
            // leading for catch
            catch // ignored
            // ignored
            (Exception e) // leading for block
            { // inside the block
            } // trailing for block
            // leading for finally
            finally // leading for block
            { // inside the block
            } // trailing for the block");

            Assert.That(() => Apex.TryCatchFinallyStatement.Parse("try {}"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void TryFinallyStatementCanBeWithoutAnyCatches()
        {
            var ts = Apex.TryCatchFinallyStatement.Parse("try {} finally {}");
            Assert.That(ts.Block, Is.Not.Null);
            Assert.That(ts.Block.Statements.Any(), Is.False);
            Assert.That(ts.Finally, Is.Not.Null);
            Assert.That(ts.Finally.Block, Is.Not.Null);
            Assert.That(ts.Finally.Block.Statements.Any(), Is.False);

            Assert.That(() => Apex.TryCatchFinallyStatement.Parse("try {} finally"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void BlockStatementCanBeCommented()
        {
            var stmt = Apex.Block.Parse(@"
            {
                final string methodSig = 'Something'; // method contents might not be valid
                return new List<string>(); /* comments */
            }");

            Assert.That(stmt.Statements.Count, Is.EqualTo(2));
            Assert.That(stmt.Statements[0].Body, Is.EqualTo("final string methodSig = 'Something'"));
            var ret = stmt.Statements[1] as ReturnStatementSyntax;
            Assert.That(ret, Is.Not.Null);
            Assert.That(ret.Expression, Is.Not.Null);
            Assert.That(ret.Expression.ExpressionString, Is.EqualTo("new List<String>()"));
        }

        [Test]
        public void BlockStatementCanHaveLeadingComments()
        {
            var stmt = Apex.Block.Parse(@"/* This is the first comment.
            It has two lines. */
            // This is the second comment.
            /* And the third one. */
            {
                final string methodSig = 'Something'; // method contents might not be valid
                return new List<string>(); /* comments */
            }");

            Assert.That(stmt.LeadingComments.Count, Is.EqualTo(3));
            Assert.That(stmt.Statements.Count, Is.EqualTo(2));
            Assert.That(stmt.Statements[0].Body, Is.EqualTo("final string methodSig = 'Something'"));
            Assert.That(stmt.Statements[0].TrailingComments.Count, Is.EqualTo(1));
            Assert.That(stmt.Statements[0].TrailingComments[0].Trim(), Is.EqualTo("method contents might not be valid"));
            var ret = stmt.Statements[1] as ReturnStatementSyntax;
            Assert.That(ret.Expression.ExpressionString, Is.EqualTo("new List<String>()"));
            Assert.That(stmt.Statements[1].TrailingComments.Count, Is.EqualTo(1));
            Assert.That(stmt.Statements[1].TrailingComments[0].Trim(), Is.EqualTo("comments"));
            Assert.That(stmt.TrailingComments.Count, Is.EqualTo(0));
        }

        // [Test] // TODO: Try to improve the diagnostics
        public void TestParseExceptionImprovements()
        {
            var text = @"
            public with sharing class NavPackageController1 {

                private List<PackageDetails>  sort(List<PackageDetails> pkgList)
                {
                    class
                }
             }";

            try
            {
                Apex.ClassDeclaration.ParseEx(text);
                Assert.Fail("This snippet should not parse.");
            }
            catch (ParseExceptionCustom ex)
            {
                Assert.That(ex.LineNumber, Is.EqualTo(5));
            }
        }

        [Test]
        public void WhenElseClause()
        {
            var stmt = Apex.WhenElseClause.Parse(@"
                when else {
                    // hello there
                    delete x;
                }");

            Assert.That(stmt, Is.Not.Null);
            Assert.That(stmt.Block, Is.Not.Null);
            Assert.That(stmt.Block.Statements.Count, Is.EqualTo(1));
        }

        [Test]
        public void WhenTypeClause()
        {
            var stmt = Apex.WhenTypeClause.Parse(@"
                when Agent x {
                    insert x;
                }");

            Assert.That(stmt, Is.Not.Null);
            Assert.That(stmt.Block, Is.Not.Null);
            Assert.That(stmt.Block.Statements.Count, Is.EqualTo(1));
        }

        [Test]
        public void SwitchExpression()
        {
            Assert.That(Apex.SwitchExpression.Parse("  1 "), Is.EqualTo("1"));
            Assert.That(Apex.SwitchExpression.Parse("  1 + 2 + 3.0 // hoho "), Is.EqualTo("1 + 2 + 3.0"));
            Assert.That(Apex.SwitchExpression.Parse("  'two' "), Is.EqualTo("'two'"));
            Assert.That(Apex.SwitchExpression.Parse("  SUNDAY "), Is.EqualTo("SUNDAY"));
            Assert.That(Apex.SwitchExpression.Parse("  WeekDays . Friday "), Is.EqualTo("WeekDays . Friday"));
        }

        [Test]
        public void WhenExpressionListWithAFewItems()
        {
            var exprs = Apex.WhenExpressions.Parse("  1, 'two', 1+2+3.0 ");
            Assert.That(exprs, Is.Not.Null);

            var xl = exprs.ToList();
            Assert.That(xl.Count, Is.EqualTo(3));
            Assert.That(xl[0].ExpressionString, Is.EqualTo("1"));
            Assert.That(xl[1].ExpressionString, Is.EqualTo("'two'"));
            Assert.That(xl[2].ExpressionString, Is.EqualTo("1+2+3.0"));
        }

        [Test]
        public void WhenExpressionsClauseWithSingleExpression()
        {
            var stmt = Apex.WhenExpressionsClause.Parse(@"
                when 0,1,2+3 {
                    return null;
                }");

            Assert.That(stmt, Is.Not.Null);
            Assert.That(stmt.Block, Is.Not.Null);
            Assert.That(stmt.Block.Statements.Count, Is.EqualTo(1));
        }

        [Test]
        public void WhenClauses()
        {
            // valid samples
            var samples = new[]
            {
                " when 1 {} ", " when else {} ", " when Account c {} "
            };

            foreach (var s in samples)
            {
                var stmt = Apex.WhenClause.Parse(s);
                Assert.That(stmt, Is.Not.Null);
                Assert.That(stmt.Block, Is.Not.Null);
                Assert.That(stmt.Block.Statements.Count, Is.EqualTo(0));
            }

            // invalid samples — all these are parsed as when expression { }
            // Assert.Throws<ParseException>(() => Apex.WhenClause.Parse(" when else else {} "));
            // Assert.Throws<ParseException>(() => Apex.WhenClause.Parse(" when one two three {} "));
            // Assert.Throws<ParseException>(() => Apex.WhenClause.Parse(" when 1+2+3 {} "));
            // Assert.Throws<ParseException>(() => Apex.WhenClause.Parse(" when {} "));
        }

        [Test]
        public void SwitchStatement()
        {
            var stmt = Apex.SwitchStatement.Parse(@"
                switch on a + x[10] * 5 + 'two' {
                    // first branch
                    when 0,1+2,3 {
                        return 'a few'; // 123
                    }

                    /* second branch */
                    when string s {
                        delete s;
                        return s;
                    } // 2nd

                    // default branch
                    when else {
                        return; // 1
                        return; // 2
                        return; // 3
                    }
                }");

            Assert.That(stmt, Is.Not.Null);
            Assert.That(stmt.Expression.ExpressionString, Is.EqualTo("a + x[10]* 5 + 'two'"));
            Assert.That(stmt.WhenClauses, Is.Not.Null);
            Assert.That(stmt.WhenClauses.Count, Is.EqualTo(3));

            var wx = stmt.WhenClauses[0] as WhenExpressionsClauseSyntax;
            Assert.That(wx, Is.Not.Null);
            Assert.That(wx.LeadingComments.Count, Is.EqualTo(1));
            Assert.That(wx.TrailingComments.Count, Is.EqualTo(0));
            Assert.That(wx.Expressions.Count, Is.EqualTo(3));
            Assert.That(wx.Block, Is.Not.Null);
            Assert.That(wx.Block.Statements.Count, Is.EqualTo(1));
            Assert.That(wx.Block.LeadingComments.Count, Is.EqualTo(0));
            Assert.That(wx.Block.TrailingComments.Count, Is.EqualTo(0));

            var wt = stmt.WhenClauses[1] as WhenTypeClauseSyntax;
            Assert.That(wt, Is.Not.Null);
            Assert.That(wt.LeadingComments.Count, Is.EqualTo(1));
            Assert.That(wt.TrailingComments.Count, Is.EqualTo(0));
            Assert.That(wt.Type.Identifier, Is.EqualTo("String"));
            Assert.That(wt.Block, Is.Not.Null);
            Assert.That(wt.Block.Statements.Count, Is.EqualTo(2));
            Assert.That(wt.Block.LeadingComments.Count, Is.EqualTo(0));
            Assert.That(wt.Block.TrailingComments.Count, Is.EqualTo(1));

            var we = stmt.WhenClauses[2] as WhenElseClauseSyntax;
            Assert.That(we, Is.Not.Null);
            Assert.That(we.LeadingComments.Count, Is.EqualTo(1));
            Assert.That(we.TrailingComments.Count, Is.EqualTo(0));
            Assert.That(we.Block, Is.Not.Null);
            Assert.That(we.Block.Statements.Count, Is.EqualTo(3));
            Assert.That(we.Block.LeadingComments.Count, Is.EqualTo(0));
            Assert.That(we.Block.TrailingComments.Count, Is.EqualTo(0));
        }

        [Test]
        public void DecimalLiteralExpression()
        {
            var expr = Apex.DecimalLiteralExpression.Parse("1.23");
            Assert.That(expr, Is.Not.Null);
            Assert.That(expr.Token, Is.EqualTo("1.23"));

            expr = Apex.DecimalLiteralExpression.Parse(".234567890");
            Assert.That(expr, Is.Not.Null);
            Assert.That(expr.Token, Is.EqualTo(".234567890"));

            Assert.That(() => Apex.DecimalLiteralExpression.Parse(""), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.DecimalLiteralExpression.Parse("'123'"), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.DecimalLiteralExpression.Parse("true"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void StringLiteralExpression()
        {
            var expr = Apex.StringLiteralExpression.Parse("'hi there'");
            Assert.That(expr, Is.Not.Null);
            Assert.That(expr.Token, Is.EqualTo("'hi there'"));

            expr = Apex.StringLiteralExpression.Parse("'oh great!\\r\\n'");
            Assert.That(expr, Is.Not.Null);
            Assert.That(expr.Token, Is.EqualTo("'oh great!\\r\\n'"));

            Assert.That(() => Apex.StringLiteralExpression.Parse(""), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.StringLiteralExpression.Parse("123"), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.StringLiteralExpression.Parse("true"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void BooleanLiteralExpression()
        {
            var expr = Apex.BooleanLiteralExpression.Parse("true");
            Assert.That(expr, Is.Not.Null);
            Assert.That(expr.Token, Is.EqualTo("true"));

            expr = Apex.BooleanLiteralExpression.Parse("false");
            Assert.That(expr, Is.Not.Null);
            Assert.That(expr.Token, Is.EqualTo("false"));

            // keywords are normalized
            expr = Apex.BooleanLiteralExpression.Parse("True");
            Assert.That(expr, Is.Not.Null);
            Assert.That(expr.Token, Is.EqualTo("true"));

            expr = Apex.BooleanLiteralExpression.Parse("FALSE");
            Assert.That(expr, Is.Not.Null);
            Assert.That(expr.Token, Is.EqualTo("false"));

            Assert.That(() => Apex.BooleanLiteralExpression.Parse(""), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.BooleanLiteralExpression.Parse("123"), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.BooleanLiteralExpression.Parse("'true'"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void LiteralExpression()
        {
            var expr = Apex.LiteralExpression.Parse("true");
            Assert.That(expr, Is.Not.Null);
            Assert.That(expr.Token, Is.EqualTo("true"));

            expr = Apex.LiteralExpression.Parse("1.23");
            Assert.That(expr, Is.Not.Null);
            Assert.That(expr.Token, Is.EqualTo("1.23"));
            Assert.That(expr.LiteralType, Is.EqualTo(LiteralType.Numeric));

            expr = Apex.LiteralExpression.Parse("FALSE");
            Assert.That(expr, Is.Not.Null);
            Assert.That(expr.Token, Is.EqualTo("false"));
            Assert.That(expr.LiteralType, Is.EqualTo(LiteralType.Boolean));

            expr = Apex.LiteralExpression.Parse("NULL");
            Assert.That(expr, Is.Not.Null);
            Assert.That(expr.Token, Is.EqualTo("null"));
            Assert.That(expr.LiteralType, Is.EqualTo(LiteralType.Null));

            expr = Apex.LiteralExpression.Parse("'foo\\rbar\\n'");
            Assert.That(expr, Is.Not.Null);
            Assert.That(expr.Token, Is.EqualTo("'foo\\rbar\\n'"));

            expr = Apex.LiteralExpression.Parse(@"// behold!
                'cool' // a cool string");
            Assert.That(expr, Is.Not.Null);
            Assert.That(expr.Token, Is.EqualTo("'cool'"));
            Assert.That(expr.LeadingComments.Count, Is.EqualTo(1));
            Assert.That(expr.LeadingComments.First().Trim(), Is.EqualTo("behold!"));
            Assert.That(expr.TrailingComments.Count, Is.EqualTo(1));
            Assert.That(expr.TrailingComments.First().Trim(), Is.EqualTo("a cool string"));

            Assert.That(() => Apex.LiteralExpression.End().Parse(""), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.LiteralExpression.End().Parse("123+345"), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.LiteralExpression.End().Parse("true | false"), Throws.TypeOf<ParseException>());
        }

        [Test]
        public void FactorExpression()
        {
            var expr = Apex.FactorExpression.Parse("true") as LiteralExpressionSyntax;
            Assert.That(expr, Is.Not.Null);
            Assert.That(expr.Token, Is.EqualTo("true"));
            Assert.That(expr.LiteralType, Is.EqualTo(LiteralType.Boolean));

            var pexpr = Apex.FactorExpression.Parse("(1+2)");
            Assert.That(pexpr, Is.Not.Null);
            Assert.That(pexpr.ExpressionString, Is.EqualTo("(1+2)"));

            Assert.That(() => Apex.FactorExpression.End().Parse(""), Throws.TypeOf<ParseException>());
            Assert.That(() => Apex.FactorExpression.End().Parse("123+345"), Throws.TypeOf<ParseException>());
        }
    }
}
