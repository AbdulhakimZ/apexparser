using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApexSharp.ApexParser.Parser;
using ApexSharp.ApexParser.Toolbox;
using ApexSharp.ApexParser.Visitors;
using NUnit.Framework;
using static ApexSharp.ApexParser.Tests.Properties.Resources;

namespace ApexSharp.ApexParser.Tests.Toolbox
{
    [TestFixture]
    public class GenericExpressionHelperTests
    {
        private void Check(string expr, int count)
        {
            var parts = GenericExpressionHelper.Split(expr);
            Assert.That(string.Concat(parts), Is.EqualTo(expr ?? string.Empty));
            Assert.That(parts.Length, Is.EqualTo(count));
        }

        private void Check(string expr, params string[] expectedParts)
        {
            var parts = GenericExpressionHelper.Split(expr);
            Assert.That(string.Concat(parts), Is.EqualTo(expr));

            if (!expectedParts.IsNullOrEmpty())
            {
                Assert.That(parts.Length, Is.EqualTo(expectedParts.Length));
                foreach (var part in parts.Zip(expectedParts, (p, e) => new { p, e }))
                {
                    Assert.That(part.p, Is.EqualTo(part.e));
                }
            }
        }

        private void CheckMany(params string[] expressions) =>
            Assert.Multiple(() =>
            {
                foreach (var expr in expressions)
                {
                    Check(expr);
                }
            });

        [Test]
        public void NullExpressionHasNoParts() =>
            Check(null, 0);

        [Test]
        public void EmptyExpressionHasNoParts() =>
            Check(string.Empty, 0);

        [Test]
        public void SimpleExpressionIsNotSplit() =>
            Check("x = 1;", 1);

        [Test]
        public void StringsAreExtracted() =>
            Check("'x = 1;'", 1);

        [Test]
        public void StringsAreDetachedFromOtherParts() =>
            Check("x = '1234'", "x = ", "'1234'");

        [Test]
        public void SoqlQueriesAreExtracted() =>
            Check("[select id from contact]", 1);

        [Test]
        public void SoqlQueriesAreDetachedFromOtherParts() =>
            Check("x = [select id from contact]", "x = ", "[select id from contact]");

        [Test]
        public void StringaAndSoqlQueriesAreDetachedFromOtherParts() =>
            Check("x = [select id from contact] + 'nothing'",
                "x = ", "[select id from contact]", " + ", "'nothing'");

        [Test]
        public void MixedStringsAndSoqlQueriesAreExtracted() =>
            Check("x = ''; y = [SELECT c, '' from z]; z = 'this is a test: [select x]'; t = a[0];",
                "x = ", "''", "; y = ", "[SELECT c, '' from z]",
                "; z = ", "'this is a test: [select x]'", "; t = a[0];");

        [Test]
        public void StringEscapesAreSupported() =>
            Check(@"'a\b\'c'", 1);

        [Test]
        public void MixedStringsAndSoqlQueriesWithStringEscapesAreExtracted() =>
            Check(@"x = ''; y = [SELECT c, '' from z]; z = 'this is \a \'test\': [select x]'; t = a[0];",
                "x = ", "''", "; y = ", "[SELECT c, '' from z]",
                "; z = ", @"'this is \a \'test\': [select x]'", "; t = a[0];");

        [Test]
        public void ApexCodeIsSplitAndAssembledBackWithoutErrors() => // CommentFails has unmatched quote
            CheckMany(fflib_Answer, fflib_AnswerTest, ApplicationTest, ClassAbstract, ClassEnum,
                ClassException, ClassGlobal, ClassInterface, ClassInternal, ClassOne, ClassOne_Formatted,
                ClassRest, ClassTwo, ClassTwo_Formatted, ClassUnitTest, ClassUnitTestRunAs,
                ClassUnitTestSeeAllData, ClassVirtual, ClassWithComments, ClassWithComments_Formatted,
                ClassWithOutSharing, ClassWithSharing, Comments, CustomerDto, CustomerDto_Formatted,
                DataAccessDemo, Demo, Demo2, ExceptionDemo, ForIfWhile, ForIfWhile2, ForIfWhile3,
                FormatDemo, FormatDemo_Formatted, GetSetDemo, IClassInterface, IClassInterfaceExt,
                JsonExample, ListAndArrayDemo, MethodAndConstructor, PrimitiveTypes, PropertyAndField,
                PropertyAndField2, PropertyAndField3, RunAll, SoqlDemo, SoqlDemo2);

        private string GetTableName(string soqlQuery) => GenericExpressionHelper.GetSoqlTableName(soqlQuery);

        [Test]
        public void GetSoqlTableNameForInvalidInputDoesntThrowExpressions()
        {
            Assert.That(() =>
            {
                Assert.That(string.IsNullOrEmpty(GetTableName(null)), Is.True);
                Assert.That(string.IsNullOrEmpty(GetTableName(string.Empty)), Is.True);
                Assert.That(string.IsNullOrEmpty(GetTableName("Hello World")), Is.True);
            }, Throws.Nothing);
        }

        [Test]
        public void GetSoqlTableNameForValidSoqlQueriesReturnsTableNameSpecifiedAfterFromKeyword() =>
            Assert.That(GetTableName(@"SELECT Id, Email, Phone
                FROM
                Contact WHERE Email = :email"), Is.EqualTo("Contact"));

        private string[] GetParameters(string soqlQuery) => GenericExpressionHelper.GetSoqlParameters(soqlQuery);

        [Test]
        public void GetSoqlParametersForInvalidInputDoesntThrowExpressions()
        {
            Assert.That(() =>
            {
                Assert.That(GetParameters(null).IsNullOrEmpty(), Is.True);
                Assert.That(GetParameters(string.Empty).IsNullOrEmpty(), Is.True);
                Assert.That(GetParameters("Hello World").IsNullOrEmpty(), Is.True);
            }, Throws.Nothing);
        }

        [Test]
        public void GetSoqlParametersForValidSoqlQueriesReturnsTableNameSpecifiedAfterFromKeyword()
        {
            var args = GetParameters(@"SELECT Id, Email, Phone
                FROM
                Contact WHERE Email = :email");
            Assert.That(args, Is.Not.Null);
            Assert.That(args.Length, Is.EqualTo(1));
            Assert.That(args[0], Is.EqualTo("email"));

            args = GetParameters("SELECT Id, Email FROM Contact WHERE Id = :contactNew.Id or Email = :email");
            Assert.That(args, Is.Not.Null);
            Assert.That(args.Length, Is.EqualTo(2));
            Assert.That(args[0], Is.EqualTo("contactNew.Id"));
            Assert.That(args[1], Is.EqualTo("email"));
        }

        private string[] GetFields(string soqlQuery) => GenericExpressionHelper.GetSoqlFields(soqlQuery);

        [Test]
        public void GetSoqlFieldsForInvalidInputDoesntThrowExpressions()
        {
            Assert.That(() =>
            {
                Assert.That(GetFields(null).IsNullOrEmpty(), Is.True);
                Assert.That(GetFields(string.Empty).IsNullOrEmpty(), Is.True);
                Assert.That(GetFields("Hello World").IsNullOrEmpty(), Is.True);
            }, Throws.Nothing);
        }

        [Test]
        public void GetSoqlFieldsForValidSoqlQueriesReturnsArrayOfFieldNamesBetweenSelectAndFrom()
        {
            var fields = GetFields(@"SELECT Id, Email,
                Phone
                FROM
                Contact WHERE Email = :email");
            Assert.That(fields, Is.Not.Null);
            Assert.That(fields.Length, Is.EqualTo(3));
            Assert.That(fields[0], Is.EqualTo("Id"));
            Assert.That(fields[1], Is.EqualTo("Email"));
            Assert.That(fields[2], Is.EqualTo("Phone"));

            fields = GetFields("SELECT Id, Email FROM Contact WHERE Id = :contactNew.Id or Email = :email");
            Assert.That(fields, Is.Not.Null);
            Assert.That(fields.Length, Is.EqualTo(2));
            Assert.That(fields[0], Is.EqualTo("Id"));
            Assert.That(fields[1], Is.EqualTo("Email"));

            fields = GetFields("SELECT A,b,something, 123, c from COntacts");
            Assert.That(fields, Is.Not.Null);
            Assert.That(fields.Length, Is.EqualTo(5));
            Assert.That(fields[0], Is.EqualTo("A"));
            Assert.That(fields[1], Is.EqualTo("b"));
            Assert.That(fields[2], Is.EqualTo("something"));
            Assert.That(fields[3], Is.EqualTo("123"));
            Assert.That(fields[4], Is.EqualTo("c"));
        }

        [Test]
        public void GetSoqlExpressionReturnsApexSoqlExpressionBody()
        {
            var text = "List<Contact> contacts = Soql.Query<Contact>(\"SELECT Id, Email, Phone FROM Contact\");";
            var expr = GenericExpressionHelper.ExtractSoqlQueries(text);
            Assert.That(expr.Length, Is.EqualTo(1));
            Assert.That(expr[0], Is.EqualTo("SELECT Id, Email, Phone FROM Contact"));

            text = "Soql.Query<Contact>(\"SELECT Id, Email, Phone FROM Contact WHERE Email = :email\", email);";
            expr = GenericExpressionHelper.ExtractSoqlQueries(text);
            Assert.That(expr.Length, Is.EqualTo(1));
            Assert.That(expr[0], Is.EqualTo("SELECT Id, Email, Phone FROM Contact WHERE Email = :email"));
        }

        [Test]
        public void ConvertSoqlExpressionReturnsConvertedApexSoqlExpression()
        {
            var text = "List<Contact> contacts = Soql.Query<Contact>(\"SELECT Id, Email, Phone FROM Contact\");";
            var expr = GenericExpressionHelper.ConvertSoqlQueriesToApex(text);
            Assert.That(expr, Is.EqualTo("List<Contact> contacts = [SELECT Id, Email, Phone FROM Contact];"));

            text = @"List<Contact> contacts = Soql.Query<Contact>(""SELECT Id, Email, Phone FROM Contact WHERE Email = :email"", email);";
            expr = GenericExpressionHelper.ConvertSoqlQueriesToApex(text);
            Assert.That(expr, Is.EqualTo("List<Contact> contacts = [SELECT Id, Email, Phone FROM Contact WHERE Email = :email];"));
        }

        [Test]
        public void ConvertSoqlInserUpdateDeleteOperationsReturnsApexStatements()
        {
            var text = "Soql.Insert(contact);";
            var apex = GenericExpressionHelper.ConvertSoqlStatementsToApex(text);
            Assert.That(apex, Is.EqualTo("insert contact;"));

            text = "Soql.Update(contact);";
            apex = GenericExpressionHelper.ConvertSoqlStatementsToApex(text);
            Assert.That(apex, Is.EqualTo("update contact;"));

            text = "Soql.Upsert(contact);";
            apex = GenericExpressionHelper.ConvertSoqlStatementsToApex(text);
            Assert.That(apex, Is.EqualTo("upsert contact;"));

            text = "Soql.Delete(contact);";
            apex = GenericExpressionHelper.ConvertSoqlStatementsToApex(text);
            Assert.That(apex, Is.EqualTo("delete contact;"));
        }

        [Test]
        public void SomeDotClassIsConvertedToTypeofClass()
        {
            var text = "string.class";
            var csharp = GenericExpressionHelper.ConvertTypeofExpressionsToCSharp(text);
            Assert.That(csharp, Is.EqualTo("typeof(string)"));

            text = "mock(MyLittleClass.class)";
            csharp = GenericExpressionHelper.ConvertTypeofExpressionsToCSharp(text);
            Assert.That(csharp, Is.EqualTo("mock(typeof(MyLittleClass))"));
        }

        [Test]
        public void ComplexClassExpressionsAreConvertedToTypeof()
        {
            var text = "Map<string, string>.class";
            var csharp = GenericExpressionHelper.ConvertTypeofExpressionsToCSharp(text);
            Assert.That(csharp, Is.EqualTo("typeof(Map<string, string>)"));

            text = "string12.class";
            csharp = GenericExpressionHelper.ConvertTypeofExpressionsToCSharp(text);
            Assert.That(csharp, Is.EqualTo("typeof(string12)"));

            text = "Some.New.Stuff.class";
            csharp = GenericExpressionHelper.ConvertTypeofExpressionsToCSharp(text);
            Assert.That(csharp, Is.EqualTo("typeof(Some.New.Stuff)"));

            text = "List<string>.class";
            csharp = GenericExpressionHelper.ConvertTypeofExpressionsToCSharp(text);
            Assert.That(csharp, Is.EqualTo("typeof(List<string>)"));

            text = "List<System.string1>.class";
            csharp = GenericExpressionHelper.ConvertTypeofExpressionsToCSharp(text);
            Assert.That(csharp, Is.EqualTo("typeof(List<System.string1>)"));

            text = "System.List<string>.class";
            csharp = GenericExpressionHelper.ConvertTypeofExpressionsToCSharp(text);
            Assert.That(csharp, Is.EqualTo("typeof(System.List<string>)"));

            text = "System.Map<string, string, string>.class";
            csharp = GenericExpressionHelper.ConvertTypeofExpressionsToCSharp(text);
            Assert.That(csharp, Is.EqualTo("typeof(System.Map<string, string, string>)"));

            text = "Map<List<string>, string>.class";
            csharp = GenericExpressionHelper.ConvertTypeofExpressionsToCSharp(text);
            Assert.That(csharp, Is.EqualTo("typeof(Map<List<string>, string>)"));

            text = "Map<string, System.List<string>>.class";
            csharp = GenericExpressionHelper.ConvertTypeofExpressionsToCSharp(text);
            Assert.That(csharp, Is.EqualTo("typeof(Map<string, System.List<string>>)"));

            text = "Map<List<string>, System.List<string>>.class";
            csharp = GenericExpressionHelper.ConvertTypeofExpressionsToCSharp(text);
            Assert.That(csharp, Is.EqualTo("typeof(Map<List<string>, System.List<string>>)"));

            text = "Map<System.Map<int , string> , System.List<string, int>>.class";
            csharp = GenericExpressionHelper.ConvertTypeofExpressionsToCSharp(text);
            Assert.That(csharp, Is.EqualTo("typeof(Map<System.Map<int , string> , System.List<string, int>>)"));

            // more than two levels deep — cannot be supported by regular expressions
            text = "Map<List<Set<string>>, System.List<string>>.class";
            csharp = GenericExpressionHelper.ConvertTypeofExpressionsToCSharp(text);
            Assert.That(csharp, Is.EqualTo("Map<List<Set<string>>, System.List<string>>.class"));
        }

        [Test]
        public void TypeofSomeIsConvertedToSomeDotClass()
        {
            var text = "typeof(string)";
            var apex = GenericExpressionHelper.ConvertTypeofExpressionsToApex(text);
            Assert.That(apex, Is.EqualTo("string.class"));

            text = "mock(typeof(MyLittleClass))";
            apex = GenericExpressionHelper.ConvertTypeofExpressionsToApex(text);
            Assert.That(apex, Is.EqualTo("mock(MyLittleClass.class)"));

            // backward conversion is supported
            text = "typeof(Map<string, string>)";
            apex = GenericExpressionHelper.ConvertTypeofExpressionsToApex(text);
            Assert.That(apex, Is.EqualTo("Map<string, string>.class"));
        }

        [Test]
        public void StringValueofSomethingIsConvertedToSomethingToString()
        {
            var text = "string.valueOf(1)";
            var csharp = GenericExpressionHelper.ConvertStringValueofToString(text);
            Assert.That(csharp, Is.EqualTo("1.ToString()"));

            text = "string.valueOf(something)";
            csharp = GenericExpressionHelper.ConvertStringValueofToString(text);
            Assert.That(csharp, Is.EqualTo("something.ToString()"));

            text = "string.valueOf(something+1)";
            csharp = GenericExpressionHelper.ConvertStringValueofToString(text);
            Assert.That(csharp, Is.EqualTo("(something+1).ToString()"));

            // not supported by regex-based expression helper
            text = "string.valueOf(method())";
            csharp = GenericExpressionHelper.ConvertStringValueofToString(text);
            Assert.That(csharp, Is.EqualTo("string.valueOf(method())"));
        }

        [Test]
        public void DateTimeNowAndDateTodayAreConverted()
        {
            var text = "Datetime.now()";
            var csharp = GenericExpressionHelper.ConvertApexDateTimeNowToCSharp(text);
            Assert.That(csharp, Is.EqualTo("DateTime.Now"));

            text = "Date.today()";
            csharp = GenericExpressionHelper.ConvertApexDateTodayToCSharp(text);
            Assert.That(csharp, Is.EqualTo("DateTime.Today"));

            text = "DateTime.Now";
            var apex = GenericExpressionHelper.ConvertCSharpDateTimeNowToApex(text);
            Assert.That(apex, Is.EqualTo("Datetime.now()"));

            text = "DateTime.Today";
            apex = GenericExpressionHelper.ConvertCSharpDateTimeTodayToApex(text);
            Assert.That(apex, Is.EqualTo("Date.today()"));
        }

        [Test]
        public void ApexConstructorInitializerIsConvertedToCSharp()
        {
            string Convert(string x) =>
                GenericExpressionHelper.ConvertApexConstructorInitializerToCSharp(x);

            var text = "new Something(Property = 1)";
            var csharp = Convert(text);
            Assert.That(csharp, Is.EqualTo("new Something { Property = 1 }"));

            text = @"new MyClass (Email = 'some\'@example.com', Name = 'Hello')";
            csharp = Convert(text);
            Assert.That(csharp, Is.EqualTo(@"new MyClass { Email = 'some\'@example.com', Name = 'Hello' }"));

            text = @"int c = new Contact(ID = 'Hello', Date = Date.NewInstance(1,2,3), Name='y@e\mail.com') + 2";
            csharp = Convert(text);
            Assert.That(csharp, Is.EqualTo(@"int c = new Contact { ID = 'Hello', Date = Date.NewInstance(1,2,3), Name='y@e\mail.com' } + 2"));

            text = @"int c = new Contact(ID = 'Hello', Stuff = [SELECT ID FROM DUAL]), int y = 10";
            csharp = Convert(text);
            Assert.That(csharp, Is.EqualTo(@"int c = new Contact { ID = 'Hello', Stuff = [SELECT ID FROM DUAL] }, int y = 10"));
        }

        [Test]
        public void ApexAnnotationParametersAreConvertedToCSharp()
        {
            string Convert(string x) =>
                GenericExpressionHelper.ConvertApexAnnotationParametersToCSharp(x);

            var text = "Property = 1";
            var csharp = Convert(text);
            Assert.That(csharp, Is.EqualTo("Property = 1"));

            text = @"Email = 'some\'@example.com' Name = 'Hello'";
            csharp = Convert(text);
            Assert.That(csharp, Is.EqualTo(@"Email = 'some\'@example.com', Name = 'Hello'"));

            text = @"ID = 'Hello' Date = Date.NewInstance(1,2,3) Name='y@e\mail.com'";
            csharp = Convert(text);
            Assert.That(csharp, Is.EqualTo(@"ID = 'Hello', Date = Date.NewInstance(1,2,3), Name='y@e\mail.com'"));

            text = @"ID='Hello'Date=Date.NewInstance(1,2,3)TestAll=true Value=10.12e+11Name='y@e\mail.com'";
            csharp = Convert(text);
            Assert.That(csharp, Is.EqualTo(@"ID='Hello', Date=Date.NewInstance(1,2,3), TestAll=true, Value=10.12e+11, Name='y@e\mail.com'"));
        }

        [Test]
        public void ApexInstanceOfConvertedToCSharpAndBackAgain()
        {
            string ToCSharp(string x) => GenericExpressionHelper.ConvertApexInstanceOfTypeExpressionToCSharp(x);
            string ToApex(string x) => GenericExpressionHelper.ConvertCSharpIsTypeExpressionToApex(x);

            var text = "Property instanceof int";
            var csharp = ToCSharp(text);
            Assert.That(csharp, Is.EqualTo("Property is int"));

            var apex = ToApex(csharp);
            Assert.That(apex, Is.EqualTo(text));

            text = @"int a = Value instanceof Map<string, string> ? 10 : 20";
            csharp = ToCSharp(text);
            Assert.That(csharp, Is.EqualTo(@"int a = Value is Map<string, string> ? 10 : 20"));

            apex = ToApex(csharp);
            Assert.That(apex, Is.EqualTo(text));
        }

        [Test]
        public void ConvertTypeNames()
        {
            string ToCSharp(string type) => GenericExpressionHelper.ConvertApexTypeToCSharp(type);
            string ToApex(string type) => GenericExpressionHelper.ConvertCSharpTypeToApex(type);

            Assert.That(ToCSharp(ApexKeywords.Boolean), Is.EqualTo("bool"));
            Assert.That(ToCSharp("boolean"), Is.EqualTo("bool"));
            Assert.That(ToCSharp("BOOLEAN"), Is.EqualTo("bool"));
            Assert.That(ToCSharp(ApexKeywords.String), Is.EqualTo("string"));
            Assert.That(ToCSharp("string"), Is.EqualTo("string"));
            Assert.That(ToCSharp(ApexKeywords.Integer), Is.EqualTo("int"));

            Assert.That(ToApex("int"), Is.EqualTo(ApexKeywords.Integer));
            Assert.That(ToApex("string"), Is.EqualTo(ApexKeywords.String));
            Assert.That(ToApex("Datetime"), Is.EqualTo(ApexKeywords.Datetime));
            Assert.That(ToApex("Time"), Is.EqualTo(ApexKeywords.Time));
        }

        [Test]
        public void ConvertTypesInExpressions()
        {
            string ToCSharp(string expr) => GenericExpressionHelper.ConvertApexTypesToCSharp(expr);
            string ToApex(string expr) => GenericExpressionHelper.ConvertCSharpTypesToApex(expr);

            Assert.That(ToCSharp("Map<String, String>"), Is.EqualTo("Map<string, string>"));
            Assert.That(ToApex("Map<string, string>"), Is.EqualTo("Map<String, String>"));
        }

        [Test]
        public void ApexPritimiveTypesStaticMethodsAreNotConvertedToCSharp()
        {
            string ToCSharp(string expr) => GenericExpressionHelper.ConvertApexTypesToCSharp(expr);
            string ToApex(string expr) => GenericExpressionHelper.ConvertCSharpTypesToApex(expr);

            Assert.That(ToCSharp("a = (Integer)b"), Is.EqualTo("a = (int)b"));
            Assert.That(ToCSharp("a = Integer.valueOf(b)"), Is.EqualTo("a = Integer.valueOf(b)"));

            Assert.That(ToApex("a = (int)b"), Is.EqualTo("a = (Integer)b"));
            Assert.That(ToApex("a = Integer.valueOf(b)"), Is.EqualTo("a = Integer.valueOf(b)"));
        }

        [Test]
        public void ApexMembersSpelledTheSameWayAsPrimitiveTypesAreNotConvertedToCSharp()
        {
            string ToCSharp(string expr) => GenericExpressionHelper.ConvertApexTypesToCSharp(expr);
            string ToApex(string expr) => GenericExpressionHelper.ConvertCSharpTypesToApex(expr);

            Assert.That(ToCSharp("a = (date)x"), Is.EqualTo("a = (Date)x"));
            Assert.That(ToCSharp("a = new date(x)"), Is.EqualTo("a = new Date(x)"));
            Assert.That(ToCSharp("a = new Date(x).date()"), Is.EqualTo("a = new Date(x).date()"));

            Assert.That(ToApex("a = new Date(x)"), Is.EqualTo("a = new Date(x)"));
            Assert.That(ToApex("a = new Date(x).date()"), Is.EqualTo("a = new Date(x).date()"));
        }

        [Test]
        public void DoubleLiteralsAreConvertedToDecimalLiterals()
        {
            string ToCSharp(string expr) => GenericExpressionHelper.ConvertApexDoubleLiteralsToDecimals(expr);
            string ToApex(string expr) => GenericExpressionHelper.ConvertCSharpDecimalLiteralsToDoubles(expr);

            Assert.That(ToCSharp("a = 123.45"), Is.EqualTo("a = 123.45m"));
            Assert.That(ToCSharp("a = .45"), Is.EqualTo("a = .45m"));
            Assert.That(ToCSharp("a = 1.0"), Is.EqualTo("a = 1.0m"));
            Assert.That(ToCSharp("a123.45"), Is.EqualTo("a123.45"));
            Assert.That(ToCSharp("a."), Is.EqualTo("a."));

            Assert.That(ToApex("a = 123.45m"), Is.EqualTo("a = 123.45"));
            Assert.That(ToApex("a = .45M"), Is.EqualTo("a = .45"));
            Assert.That(ToApex("a = 1.0m"), Is.EqualTo("a = 1.0"));
            Assert.That(ToApex("a123.45m"), Is.EqualTo("a123.45m"));
            Assert.That(ToCSharp("a.m"), Is.EqualTo("a.m"));
        }

        [Test]
        public void ToCSharpStringLiteralTests()
        {
            Assert.That(@"hello".ToCSharpStringLiteral(), Is.EqualTo(@"""hello"""));
            Assert.That(@"he\llo".ToCSharpStringLiteral(), Is.EqualTo(@"""he\\llo"""));
            Assert.That(@"hel""lo".ToCSharpStringLiteral(), Is.EqualTo(@"""hel\""lo"""));
            Assert.That("hel\n\r\t\vlo".ToCSharpStringLiteral(), Is.EqualTo(@"""hel\n\r\t\vlo"""));
        }
    }
}
