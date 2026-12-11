using GCScript.ExtensionMethods;
using System.Globalization;

namespace GCScript.ExtensionMethodsTest;

public class GCScriptNumberExtensionsTest {
	[Theory]
	[InlineData("1234,56", "1234.56")]
	[InlineData("1.234,56", "1234.56")]
	[InlineData("1.234", "1234")]
	[InlineData("1.234.567,891", "1234567.891")]
	[InlineData("0012", "12")]
	[InlineData("-1.234,5", "-1234.5")]
	[InlineData("+7", "7")]
	[InlineData(",5", "0.5")]
	[InlineData("  42  ", "42")]
	[InlineData(" 1.500,00 ", "1500.00")]
	public void TryParseBrazilianNumber_ValidValues(string text, string expected) {
		Assert.True(text.TryParseBrazilianNumber(out decimal number));
		Assert.Equal(decimal.Parse(expected, CultureInfo.InvariantCulture), number);
	}

	[Theory]
	[InlineData("10.5")]      // ponto decimal: ambíguo no padrão brasileiro
	[InlineData("1.50")]      // grupo de milhar com 2 dígitos
	[InlineData("1.2345")]    // grupo de milhar com 4 dígitos
	[InlineData("12.34,5")]
	[InlineData("1,234,56")]
	[InlineData("R$ 10,00")]
	[InlineData("10%")]
	[InlineData("1 234")]
	[InlineData("-")]
	[InlineData(",")]
	[InlineData("")]
	[InlineData("   ")]
	[InlineData(null)]
	[InlineData("SEM VALOR")]
	[InlineData("١٢")]        // dígitos árabes
	[InlineData("99999999999999999999999999999999")] // não cabe em decimal
	public void TryParseBrazilianNumber_InvalidValues(string? text) {
		Assert.False(text.TryParseBrazilianNumber(out decimal number));
		Assert.Equal(0m, number);
	}

	[Theory]
	[InlineData("R$13,40", "13.40")]
	[InlineData("R$ 1.234,56", "1234.56")]
	[InlineData("R$ 13,40", "13.40")]  // espaço rígido, comum no formato de moeda copiado
	[InlineData("-R$ 13,40", "-13.40")]
	[InlineData("R$ -13,40", "-13.40")]
	[InlineData("13,40 reais", "13.40")]
	[InlineData("1.234,56", "1234.56")]
	[InlineData("+7", "7")]
	[InlineData("1 234", "1234")]
	[InlineData("Pedido 123", "123")]       // amplo de propósito
	[InlineData("(13,40)", "13.40")]        // sem o sinal
	[InlineData("13,40%", "13.40")]         // sem a escala
	public void TryExtractBrazilianNumber_ValidValues(string text, string expected) {
		Assert.True(text.TryExtractBrazilianNumber(out decimal number));
		Assert.Equal(decimal.Parse(expected, CultureInfo.InvariantCulture), number);
	}

	[Theory]
	[InlineData("R$")]
	[InlineData("SEM VALOR")]
	[InlineData("R$ 10.5")]     // o que sobra continua estrito
	[InlineData("R$ 1,234,56")]
	[InlineData("13,40-")]
	[InlineData("10-20")]
	[InlineData("R$ -")]
	[InlineData("")]
	[InlineData("   ")]
	[InlineData(null)]
	[InlineData("١٢")]          // dígitos árabes
	public void TryExtractBrazilianNumber_InvalidValues(string? text) {
		Assert.False(text.TryExtractBrazilianNumber(out decimal number));
		Assert.Equal(0m, number);
	}

	[Theory]
	[InlineData(4.3, "4.3")]
	[InlineData(1.23, "1.23")]
	[InlineData(18.8, "18.8")]
	[InlineData(1234.56, "1234.56")]
	[InlineData(-5.47, "-5.47")]
	[InlineData(0.1 + 0.2, "0.3")]          // soma de fórmula: o resto binário some, como no Excel
	[InlineData(0d, "0")]
	[InlineData(123456789012345d, "123456789012345")]
	[InlineData(1e20, "100000000000000000000")]
	public void TryToDecimal_ValidValues(double value, string expected) {
		Assert.True(value.TryToDecimal(out decimal number));
		Assert.Equal(decimal.Parse(expected, CultureInfo.InvariantCulture), number);
	}

	[Fact]
	public void TryToDecimal_KeepsFifteenSignificantDigits() {
		Assert.True(1.23456789012345678.TryToDecimal(out decimal number));
		Assert.Equal(1.23456789012346m, number);
	}

	[Theory]
	[InlineData(double.NaN)]
	[InlineData(double.PositiveInfinity)]
	[InlineData(double.NegativeInfinity)]
	[InlineData(1e30)]                       // não cabe em decimal
	[InlineData(-1e30)]
	public void TryToDecimal_InvalidValues(double value) {
		Assert.False(value.TryToDecimal(out decimal number));
		Assert.Equal(0m, number);
	}
}
