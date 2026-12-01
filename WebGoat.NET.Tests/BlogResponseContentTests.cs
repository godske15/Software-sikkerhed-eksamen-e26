using System;
using WebGoatCore.Models;
using Xunit;

namespace WebGoat.NET.Tests;

// Tests for domæneprimitiven BlogResponseContents.
public class BlogResponseContentTests
{
    [Theory]
    [InlineData("Tak for et godt indlæg!")]
    [InlineData("Hej med dig, Søren. Hvad synes du om det?")]
    [InlineData("Jeg har 2 spørgsmål - kan du hjælpe?")]
    [InlineData("Første linje\nAnden linje")]
    [InlineData("a")]
    public void BlogResponseContents_ValidText_DoesNotThrowException(string input)
    {
        var exception = Record.Exception(() => new BlogResponseContents(input));

        Assert.Null(exception);
    }

    [Fact]
    public void BlogResponseContents_ExactlyMaxLength_DoesNotThrowException()
    {
        string input = new string('a', 500);

        var exception = Record.Exception(() => new BlogResponseContents(input));

        Assert.Null(exception);
    }

    [Fact]
    public void BlogResponseContents_ValidText_GetValueReturnsSameText()
    {
        string input = "Tak for et godt indlæg!";

        var contents = new BlogResponseContents(input);

        Assert.Equal(input, contents.GetValue());
    }

    [Fact]
    public void BlogResponseContents_Null_ThrowsArgumentException()
    {
        string input = null!;

        Assert.Throws<ArgumentException>(() => new BlogResponseContents(input));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\n\n")]
    public void BlogResponseContents_EmptyOrWhitespace_ThrowsArgumentException(string input)
    {
        Assert.Throws<ArgumentException>(() => new BlogResponseContents(input));
    }

    [Fact]
    public void BlogResponseContents_OneOverMaxLength_ThrowsArgumentException()
    {
        string input = new string('a', 501);

        Assert.Throws<ArgumentException>(() => new BlogResponseContents(input));
    }

    [Theory]
    [InlineData("<script>alert('xss')</script>")]
    [InlineData("<img src=x onerror=alert(1)>")]
    [InlineData("<svg/onload=alert(1)>")]
    [InlineData("Pænt svar <b>med fed</b>")]
    public void BlogResponseContents_HtmlOrScript_ThrowsArgumentException(string input)
    {
        Assert.Throws<ArgumentException>(() => new BlogResponseContents(input));
    }
}
