using System.Globalization;
using GCScript.ExtensionMethods;

namespace GCScript.ExtensionMethodsTest;

public class GCScriptDateTimeExtensionsTest
{
    [Fact(DisplayName = "ToISO8601 with DateTime should return ISO8601 string")]
    public void ToISO8601_WithDateTime_ShouldReturnISO8601String()
    {
        // Arrange
        var input1 = new DateTime(1998, 5, 19, 9, 50, 29);
        var input2 = new DateTime?(input1);
        var input3 = new DateTimeOffset(input1);
        var input4 = new DateTimeOffset?(input3);

        var expected = "1998-05-19T09:50:29Z";

        // Act
        var result1 = input1.ToISO8601();
        var result2 = input2.ToISO8601();
        var result3 = input3.ToISO8601();
        var result4 = input4.ToISO8601();

        // Assert
        Assert.Equal(expected, result1);
        Assert.Equal(expected, result2);
        Assert.Equal(expected, result3);
        Assert.Equal(expected, result4);
    }

    [Fact(DisplayName = "ToDDMMYYYY with DateTime should return dd-MM-yyyy string")]
    public void ToDDMMYYYY_WithDateTime_ShouldReturnDDMMYYYYString()
    {
        // Arrange
        var input1 = new DateTime(1998, 5, 19, 9, 50, 29);
        var input2 = new DateTime?(input1);
        var input3 = new DateTimeOffset(input1);
        var input4 = new DateTimeOffset?(input3);

        var expected1 = "19-05-1998";
        var expected2 = "19/05/1998";

        // Act
        var result1 = input1.ToDDMMYYYY();
        var result2 = input2.ToDDMMYYYY();
        var result3 = input3.ToDDMMYYYY();
        var result4 = input4.ToDDMMYYYY();
        var result5 = input1.ToDDMMYYYY('/');
        var result6 = input2.ToDDMMYYYY('/');
        var result7 = input3.ToDDMMYYYY('/');
        var result8 = input4.ToDDMMYYYY('/');

        // Assert
        Assert.Equal(expected1, result1);
        Assert.Equal(expected1, result2);
        Assert.Equal(expected1, result3);
        Assert.Equal(expected1, result4);
        Assert.Equal(expected2, result5);
        Assert.Equal(expected2, result6);
        Assert.Equal(expected2, result7);
        Assert.Equal(expected2, result8);
    }

    [Fact(DisplayName = "ToYYYYMMDD with DateTime should return yyyy-MM-dd string")]
    public void ToYYYYMMDD_WithDateTime_ShouldReturnYYYYMMDDString()
    {
        // Arrange
        var input1 = new DateTime(1998, 5, 19, 9, 50, 29);
        var input2 = new DateTime?(input1);
        var input3 = new DateTimeOffset(input1);
        var input4 = new DateTimeOffset?(input3);

        var expected1 = "1998-05-19";
        var expected2 = "1998/05/19";

        // Act
        var result1 = input1.ToYYYYMMDD();
        var result2 = input2.ToYYYYMMDD();
        var result3 = input3.ToYYYYMMDD();
        var result4 = input4.ToYYYYMMDD();
        var result5 = input1.ToYYYYMMDD('/');
        var result6 = input2.ToYYYYMMDD('/');
        var result7 = input3.ToYYYYMMDD('/');
        var result8 = input4.ToYYYYMMDD('/');

        // Assert
        Assert.Equal(expected1, result1);
        Assert.Equal(expected1, result2);
        Assert.Equal(expected1, result3);
        Assert.Equal(expected1, result4);
        Assert.Equal(expected2, result5);
        Assert.Equal(expected2, result6);
        Assert.Equal(expected2, result7);
        Assert.Equal(expected2, result8);
    }

    [Fact(DisplayName = "ToMMDDYYYY with DateTime should return MM-dd-yyyy string")]
    public void ToMMDDYYYY_WithDateTime_ShouldReturnMMDDYYYYString()
    {
        // Arrange
        var input1 = new DateTime(1998, 5, 19, 9, 50, 29);
        var input2 = new DateTime?(input1);
        var input3 = new DateTimeOffset(input1);
        var input4 = new DateTimeOffset?(input3);

        var expected1 = "05-19-1998";
        var expected2 = "05/19/1998";

        // Act
        var result1 = input1.ToMMDDYYYY();
        var result2 = input2.ToMMDDYYYY();
        var result3 = input3.ToMMDDYYYY();
        var result4 = input4.ToMMDDYYYY();
        var result5 = input1.ToMMDDYYYY('/');
        var result6 = input2.ToMMDDYYYY('/');
        var result7 = input3.ToMMDDYYYY('/');
        var result8 = input4.ToMMDDYYYY('/');

        // Assert
        Assert.Equal(expected1, result1);
        Assert.Equal(expected1, result2);
        Assert.Equal(expected1, result3);
        Assert.Equal(expected1, result4);
        Assert.Equal(expected2, result5);
        Assert.Equal(expected2, result6);
        Assert.Equal(expected2, result7);
        Assert.Equal(expected2, result8);
    }

    [Fact(DisplayName = "ToHHMM with DateTime should return HH:mm string")]
    public void ToHHMM_WithDateTime_ShouldReturnHHMMString()
    {
        // Arrange
        var input1 = new DateTime(1998, 5, 19, 9, 50, 29);
        var input2 = new DateTime?(input1);
        var input3 = new DateTimeOffset(input1);
        var input4 = new DateTimeOffset?(input3);

        var expected1 = "09:50";
        var expected2 = "09-50";

        // Act
        var result1 = input1.ToHHMM();
        var result2 = input2.ToHHMM();
        var result3 = input3.ToHHMM();
        var result4 = input4.ToHHMM();
        var result5 = input1.ToHHMM('-');
        var result6 = input2.ToHHMM('-');
        var result7 = input3.ToHHMM('-');
        var result8 = input4.ToHHMM('-');

        // Assert
        Assert.Equal(expected1, result1);
        Assert.Equal(expected1, result2);
        Assert.Equal(expected1, result3);
        Assert.Equal(expected1, result4);
        Assert.Equal(expected2, result5);
        Assert.Equal(expected2, result6);
        Assert.Equal(expected2, result7);
        Assert.Equal(expected2, result8);
    }

    [Fact(DisplayName = "IsToday with DateTime should return true if date is today")]
    public void IsToday_WithDateTime_ShouldReturnTrueIfDateIsToday()
    {
        // Arrange
        var input1 = DateTime.Today;
        var input2 = DateTime.Today.AddDays(-1);
        var input3 = DateTime.Today.AddDays(1);
        var input4 = new DateTime? (input1);
        var input5 = new DateTime? (input2);
        var input6 = new DateTime? (input3);
        var input7 = new DateTimeOffset(input1);
        var input8 = new DateTimeOffset(input2);
        var input9 = new DateTimeOffset(input3);
        var input10 = new DateTimeOffset? (input1);
        var input11 = new DateTimeOffset? (input2);
        var input12 = new DateTimeOffset? (input3);

        // Act
        var result1 = input1.IsToday();
        var result2 = input2.IsToday();
        var result3 = input3.IsToday();
        var result4 = input4.IsToday();
        var result5 = input5.IsToday();
        var result6 = input6.IsToday();
        var result7 = input7.IsToday();
        var result8 = input8.IsToday();
        var result9 = input9.IsToday();
        var result10 = input10.IsToday();
        var result11 = input11.IsToday();
        var result12 = input12.IsToday();

        // Assert
        Assert.True(result1);
        Assert.False(result2);
        Assert.False(result3);
        Assert.True(result4);
        Assert.False(result5);
        Assert.False(result6);
        Assert.True(result7);
        Assert.False(result8);
        Assert.False(result9);
        Assert.True(result10);
        Assert.False(result11);
        Assert.False(result12);
    }

    [Fact(DisplayName = "Date formats should give the same text in any current culture")]
    public void Formats_WithOtherCurrentCulture_ShouldReturnSameText()
    {
        // Arrange: Buddhist calendar (th-TH), "." as date separator (de-DE) and "." as time separator (fi-FI).
        var original = CultureInfo.CurrentCulture;
        var input = new DateTime(1998, 5, 19, 9, 50, 29);

        try
        {
            foreach (var culture in new[] { "th-TH", "de-DE", "fi-FI" })
            {
                CultureInfo.CurrentCulture = new CultureInfo(culture);

                // Act / Assert
                Assert.Equal("19/05/1998", input.ToDDMMYYYY('/'));
                Assert.Equal("1998/05/19", input.ToYYYYMMDD('/'));
                Assert.Equal("05/19/1998", input.ToMMDDYYYY('/'));
                Assert.Equal("09:50", input.ToHHMM());
                Assert.Equal("1998-05-19T09:50:29Z", input.ToISO8601());
                Assert.Equal("19/05/1998", new DateTimeOffset(input).ToDDMMYYYY('/'));
            }
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Fact(DisplayName = "Separator that is a format letter should be written as itself")]
    public void ToDDMMYYYY_WithFormatLetterAsSeparator_ShouldWriteTheLetter()
    {
        var input = new DateTime(1998, 5, 19);

        Assert.Equal("19d05d1998", input.ToDDMMYYYY('d'));
        Assert.Equal("1998M05M19", input.ToYYYYMMDD('M'));
    }

#if NET6_0_OR_GREATER
    [Fact(DisplayName = "Date formats with DateOnly should return the formatted date")]
    public void Formats_WithDateOnly_ShouldReturnFormattedDate()
    {
        // Arrange
        var input1 = new DateOnly(1998, 5, 19);
        var input2 = new DateOnly?(input1);

        // Act / Assert
        Assert.Equal("19-05-1998", input1.ToDDMMYYYY());
        Assert.Equal("19/05/1998", input2.ToDDMMYYYY('/'));
        Assert.Equal("1998-05-19", input1.ToYYYYMMDD());
        Assert.Equal("1998/05/19", input2.ToYYYYMMDD('/'));
        Assert.Equal("05-19-1998", input1.ToMMDDYYYY());
        Assert.Equal("05/19/1998", input2.ToMMDDYYYY('/'));
    }

    [Fact(DisplayName = "Date formats with null DateOnly should return an empty string")]
    public void Formats_WithNullDateOnly_ShouldReturnEmptyString()
    {
        DateOnly? input = null;

        Assert.Equal("", input.ToDDMMYYYY());
        Assert.Equal("", input.ToYYYYMMDD());
        Assert.Equal("", input.ToMMDDYYYY());
        Assert.False(input.IsToday());
    }

    [Fact(DisplayName = "Date formats with DateOnly should give the same text in any current culture")]
    public void Formats_WithDateOnlyAndOtherCurrentCulture_ShouldReturnSameText()
    {
        var original = CultureInfo.CurrentCulture;
        var input = new DateOnly(1998, 5, 19);

        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("th-TH");

            Assert.Equal("19/05/1998", input.ToDDMMYYYY('/'));
            Assert.Equal("1998/05/19", input.ToYYYYMMDD('/'));
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Fact(DisplayName = "IsToday with DateOnly should return true only for today")]
    public void IsToday_WithDateOnly_ShouldReturnTrueOnlyForToday()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);

        Assert.True(today.IsToday());
        Assert.True(new DateOnly?(today).IsToday());
        Assert.False(today.AddDays(-1).IsToday());
    }
#endif
}
