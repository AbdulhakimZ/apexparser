using System;
using System.Linq;
using ApexSharp.ApexParser.Parser;
using ApexSharp.ApexParser.Syntax;
using ApexSharp.ApexParser.Toolbox;
using NUnit.Framework;
using Sprache;
using static ApexSharp.ApexParser.Tests.Properties.Resources;

namespace ApexSharp.ApexParser.Tests.Toolbox
{
    [TestFixture]
    public class ParseExtensionTests : ICommentParserProvider
    {
        [Test]
        public void ParseExProducesMoreDetailedExceptionMessage()
        {
            // append the error line to the valid demo file
            var errorLine = "--===-- oops! --===--";
            var demo = Demo + Environment.NewLine + errorLine;

            try
            {
                new ApexGrammar().ClassDeclaration.End().ParseEx(demo);
                Assert.Fail("The code should have thrown ParseException.");
            }
            catch (ParseException ex)
            {
                // check that the error message contains the complete invalid code line
                var exc = ex as ParseExceptionCustom;
                Assert.That(exc, Is.Not.Null);
                Assert.That(exc.Apexcode.Contains(errorLine), Is.True);
            }
        }

        private readonly Parser<string> Identifier1 =
            from id in Parse.Identifier(Parse.Letter, Parse.LetterOrDigit).Token(null).End()
            select id;

        [Test]
        public void ForStaticParserTokenNullModifierWorksLikeOrdinaryToken()
        {
            var result = Identifier1.Parse("    \t hello123   \t\r\n  ");
            Assert.That(result, Is.EqualTo("hello123"));
        }

        public IComment CommentParser { get; } = new CommentParser();

        private Parser<string> Identifier2 =>
            from id in Parse.Identifier(Parse.Letter, Parse.LetterOrDigit).Token(this).End()
            select id;

        [Test]
        public void ForParserOwnedByICommentParserProviderTokenThisStripsOutComments()
        {
            // whitespace only
            var result = Identifier2.Parse("    \t hello123   \t\r\n  ");
            Assert.That(result, Is.EqualTo("hello123"));

            // trailing comments
            result = Identifier2.End().Parse("    \t hello123   // what's that? ");
            Assert.That(result, Is.EqualTo("hello123"));

            // leading and trailing comments
            result = Identifier2.Parse(@" // leading comments!
            helloWorld
            // trailing comments! ");
            Assert.That(result, Is.EqualTo("helloWorld"));

            // multiple leading and trailing comments
            result = Identifier2.Parse(@" // leading comments!

            /* multiline leading comments
            this is the second line */

            test321

            // trailing comments!
            /* --==-- */");
            Assert.That(result, Is.EqualTo("test321"));
        }

        private Parser<BreakStatementSyntax> BreakStatement1 =>
            from @break in Parse.IgnoreCase(ApexKeywords.Break).Token(this)
            from semicolon in Parse.Char(';').Token(this)
            select new BreakStatementSyntax();

        [Test]
        public void TokenThisModifierDoesntSaveCommentsContentAutomatically()
        {
            // whitespace only
            var @break = BreakStatement1.Parse("    \t break;   \t\r\n  ");
            Assert.That(@break.LeadingComments.Count, Is.EqualTo(0));
            Assert.That(@break.TrailingComments.Count, Is.EqualTo(0));

            // leading comments
            @break = BreakStatement1.Parse(@"
            // this is a break statement
            break;");
            Assert.That(@break.LeadingComments.Count, Is.EqualTo(0));
            Assert.That(@break.TrailingComments.Count, Is.EqualTo(0));

            // trailing comments
            @break = BreakStatement1.Parse(@"
            break /* a comment before the semicolon */; // this is ignored");
            Assert.That(@break.LeadingComments.Count, Is.EqualTo(0));
            Assert.That(@break.TrailingComments.Count, Is.EqualTo(0));
        }

        private Parser<BreakStatementSyntax> BreakStatement2 =>
            from @break in Parse.IgnoreCase(ApexKeywords.Break).Commented(this)
            from semicolon in Parse.Char(';').Commented(this)
            select new BreakStatementSyntax
            {
                LeadingComments = @break.LeadingComments.ToList(),
                TrailingComments = semicolon.TrailingComments.ToList(),
            };

        [Test]
        public void CommentedThisModifierAllowsSavingCommentsAsNeeded()
        {
            // whitespace only
            var @break = BreakStatement2.Parse("    \t break;   \t\r\n  ");
            Assert.That(@break.LeadingComments.Count, Is.EqualTo(0));
            Assert.That(@break.TrailingComments.Count, Is.EqualTo(0));

            // leading comments
            @break = BreakStatement2.Parse(@"

            // this is a break statement
            break;
            ");
            Assert.That(@break.LeadingComments.Count, Is.EqualTo(1));
            Assert.That(@break.LeadingComments[0].Trim(), Is.EqualTo("this is a break statement"));
            Assert.That(@break.TrailingComments.Count, Is.EqualTo(0));

            // trailing comments
            @break = BreakStatement2.Parse(@"
            break /* this is ignored */; // a comment after the semicolon");
            Assert.That(@break.LeadingComments.Count, Is.EqualTo(0));
            Assert.That(@break.TrailingComments.Count, Is.EqualTo(1));
            Assert.That(@break.TrailingComments[0].Trim(), Is.EqualTo("a comment after the semicolon"));

            // both leading trailing comments
            @break = BreakStatement2.Parse(@"
            // leading1
            /* leading2 */
            break /* this is ignored */; // a comment after the semicolon");
            Assert.That(@break.LeadingComments.Count, Is.EqualTo(2));
            Assert.That(@break.LeadingComments[0].Trim(), Is.EqualTo("leading1"));
            Assert.That(@break.LeadingComments[1].Trim(), Is.EqualTo("leading2"));
            Assert.That(@break.TrailingComments.Count, Is.EqualTo(1));
            Assert.That(@break.TrailingComments[0].Trim(), Is.EqualTo("a comment after the semicolon"));
        }

        private Parser<ITextSpan<string>> IdentifierSpan =>
            from id in Parse.Identifier(Parse.Letter, Parse.LetterOrDigit).Span().Token(this)
            select id;

        [Test]
        public void SourceSpanOfIdentifierReturnsProperValues()
        {
            var id = IdentifierSpan.Parse("  HelloThere  ");
            Assert.That(id.Start.Line, Is.EqualTo(1));
            Assert.That(id.Start.Column, Is.EqualTo(3));
            Assert.That(id.Start.Pos, Is.EqualTo(2));
            Assert.That(id.End.Line, Is.EqualTo(1));
            Assert.That(id.End.Column, Is.EqualTo(13));
            Assert.That(id.End.Pos, Is.EqualTo(12));
            Assert.That(id.Length, Is.EqualTo(10));
            Assert.That(id.Value, Is.EqualTo("HelloThere"));

            id = IdentifierSpan.Parse(@" // comment
            /* another comment */
            MyIdentifier // test");
            Assert.That(id.Start.Line, Is.EqualTo(3));
            Assert.That(id.Start.Column, Is.EqualTo(13));
            Assert.That(id.End.Line, Is.EqualTo(3));
            Assert.That(id.End.Column, Is.EqualTo(25));
            Assert.That(id.Length, Is.EqualTo(12));
            Assert.That(id.Value, Is.EqualTo("MyIdentifier"));
        }

        private Parser<string> PreviewParserDemo =>
            from test in Parse.String("test").Token().Preview()
            from testMethod in Parse.String("testMethod").Token().Text()
            select testMethod;

        [Test]
        public void PreviewVersionOfAParserDoesntConsumeAnyInput()
        {
            var testMethod = PreviewParserDemo.Parse("   testMethod  ");
            Assert.That(testMethod, Is.EqualTo("testMethod"));
        }

        private Parser<ICommented<string>> Identifier4 =>
            from id in Parse.Identifier(Parse.Letter, Parse.LetterOrDigit).Commented(this)
            select id;

        [Test]
        public void CommentedParserStripsOutLeadingCommentsAndSingleTrailingCommentThatStartsOnTheSameLine()
        {
            // whitespace only
            var result = Identifier4.Parse("    \t hello123   \t\r\n  ");
            Assert.That(result.Value, Is.EqualTo("hello123"));
            Assert.That(result.LeadingComments.Any(), Is.False);
            Assert.That(result.TrailingComments.Any(), Is.False);

            // trailing comments
            result = Identifier4.End().Parse("    \t hello123   // what's that? ");
            Assert.That(result.Value, Is.EqualTo("hello123"));
            Assert.That(result.LeadingComments.Any(), Is.False);
            Assert.That(result.TrailingComments.Any(), Is.True);
            Assert.That(result.TrailingComments.First().Trim(), Is.EqualTo("what's that?"));

            // leading and trailing comments
            result = Identifier4.Parse(@" // leading comments!
            /* more leading comments! */
            helloWorld // trailing comments!
            // more trailing comments! (that don't belong to the parsed value)");
            Assert.That(result.Value, Is.EqualTo("helloWorld"));
            Assert.That(result.LeadingComments.Count(), Is.EqualTo(2));
            Assert.That(result.LeadingComments.First().Trim(), Is.EqualTo("leading comments!"));
            Assert.That(result.LeadingComments.Last().Trim(), Is.EqualTo("more leading comments!"));
            Assert.That(result.TrailingComments.Count(), Is.EqualTo(1));
            Assert.That(result.TrailingComments.First().Trim(), Is.EqualTo("trailing comments!"));

            // multiple leading and trailing comments
            result = Identifier4.Parse(@" // leading comments!

            /* multiline leading comments
            this is the second line */

            test321

            // trailing comments!
            /* --==-- */");
            Assert.That(result.Value, Is.EqualTo("test321"));
            Assert.That(result.LeadingComments.Count(), Is.EqualTo(2));
            Assert.That(result.LeadingComments.First().Trim(), Is.EqualTo("leading comments!"));
            Assert.That(result.LeadingComments.Last().Trim().StartsWith("multiline leading comments"), Is.True);
            Assert.That(result.LeadingComments.Last().Trim().EndsWith("this is the second line"), Is.True);
            Assert.That(result.TrailingComments.Any(), Is.False);
        }

        [Test]
        public void CommentedParserAcceptsMultipleTrailingCommentsAsLongAsTheyStartOnTheSameLine()
        {
            // trailing comments
            var result = Identifier4.Parse("    \t hello123   /* one */ /* two */ /* " + @"
                three */ // this is not a trailing comment
                // neither this");
            Assert.That(result.Value, Is.EqualTo("hello123"));
            Assert.That(result.LeadingComments.Any(), Is.False);
            Assert.That(result.TrailingComments.Any(), Is.True);

            var trailing = result.TrailingComments.ToArray();
            Assert.That(trailing.Length, Is.EqualTo(3));
            Assert.That(trailing[0].Trim(), Is.EqualTo("one"));
            Assert.That(trailing[1].Trim(), Is.EqualTo("two"));
            Assert.That(trailing[2].Trim(), Is.EqualTo("three"));

            // leading and trailing comments
            result = Identifier4.Parse(@" // leading comments!
            /* more leading comments! */
            helloWorld /* one*/ // two!
            // more trailing comments! (that don't belong to the parsed value)");
            Assert.That(result.Value, Is.EqualTo("helloWorld"));
            Assert.That(result.LeadingComments.Count(), Is.EqualTo(2));
            Assert.That(result.LeadingComments.First().Trim(), Is.EqualTo("leading comments!"));
            Assert.That(result.LeadingComments.Last().Trim(), Is.EqualTo("more leading comments!"));

            trailing = result.TrailingComments.ToArray();
            Assert.That(trailing.Length, Is.EqualTo(2));
            Assert.That(trailing[0].Trim(), Is.EqualTo("one"));
            Assert.That(trailing[1].Trim(), Is.EqualTo("two!"));
        }

        private Parser<string> OptionalTestParser =>
            from test in Parse.String("test").Text().Optional()
            from t in Parse.String("t").Text().Optional()
            from method in Parse.String("method").Text()
            select test.GetOrElse(string.Empty) + t.GetOrElse(string.Empty) + method;

        private Parser<string> XOptionalTestParser =>
            from test in Parse.String("test").Text().XOptional()
            from t in Parse.String("t").Text().Optional() // this part never succeeds
            from method in Parse.String("method").Text()
            select test.GetOrElse(string.Empty) + t.GetOrElse(string.Empty) + method;

        [Test]
        public void XOptionalParserFailsIfSomeInputIsConsumed()
        {
            var result = OptionalTestParser.Parse("testmethod");
            Assert.That(result, Is.EqualTo("testmethod"));

            XOptionalTestParser.Parse("testmethod");
            Assert.That(result, Is.EqualTo("testmethod"));

            result = OptionalTestParser.Parse("method");
            Assert.That(result, Is.EqualTo("method"));

            result = XOptionalTestParser.Parse("method");
            Assert.That(result, Is.EqualTo("method"));

            result = OptionalTestParser.Parse("tmethod");
            Assert.That(result, Is.EqualTo("tmethod"));

            Assert.That(() => XOptionalTestParser.Parse("tmethod"), Throws.TypeOf<ParseException>());
        }

        private Parser<string> DummyNewExpressionTestParser(bool failByDefault) =>
            from z in ApexParser.Toolbox.ParserExtensions.PrevChar(c => !char.IsLetterOrDigit(c), "non-alphanumeric", failByDefault)
            from n in Parse.String("new").Token().Text()
            from c in Parse.LetterOrDigit.Many().Token().Text()
            select $"{n} {c}";

        private Parser<string> DummyNewExpressionTestParserWithLeadingChar =>
            from x in Parse.AnyChar
            from n in DummyNewExpressionTestParser(true)
            select n;

        [Test]
        public void PrevCharParserTests()
        {
            var result = DummyNewExpressionTestParserWithLeadingChar.Parse(".new Ex");
            Assert.That(result, Is.EqualTo("new Ex"));

            result = DummyNewExpressionTestParserWithLeadingChar.Parse("?new    Ex    ");
            Assert.That(result, Is.EqualTo("new Ex"));

            Assert.That(() => DummyNewExpressionTestParserWithLeadingChar.Parse("xnew Ex"), Throws.TypeOf<ParseException>());
            Assert.That(() => DummyNewExpressionTestParserWithLeadingChar.Parse("1new Ex"), Throws.TypeOf<ParseException>());
            Assert.That(() => DummyNewExpressionTestParser(true).Parse("new Ex"), Throws.TypeOf<ParseException>());
            Assert.That(() => DummyNewExpressionTestParser(false).Parse("new Ex"), Throws.Nothing);
        }
    }
}
