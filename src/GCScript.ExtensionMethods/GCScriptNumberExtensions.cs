using System.Globalization;
using System.Text.RegularExpressions;

namespace GCScript.ExtensionMethods;

/// <summary>
/// [PT-BR] Números escritos como texto no padrão brasileiro.
/// [EN] Numbers written as text in the Brazilian format.
/// </summary>
public static class GCScriptNumberExtensions {
	/// <summary>
	/// [PT-BR] Vírgula decimal e ponto de milhar só em grupos de três dígitos. [0-9] e não \d: o \d do .NET aceita dígitos de outros alfabetos.
	/// [EN] Decimal comma and thousands dot only in groups of three digits. [0-9] and not \d: .NET's \d accepts digits from other scripts.
	/// </summary>
	private static readonly Regex BrazilianNumberPattern = new(@"^[+-]?(?:[0-9]{1,3}(?:\.[0-9]{3})+|[0-9]+)?(?:,[0-9]+)?$", RegexOptions.CultureInvariant);

	/// <summary>
	/// [PT-BR] Tudo o que não é dígito, ponto, vírgula ou sinal de menos.
	/// [EN] Everything that is not a digit, dot, comma or minus sign.
	/// </summary>
	private static readonly Regex NonNumberCharacters = new(@"[^0-9.,\-]", RegexOptions.CultureInvariant);

	/// <summary>
	/// [PT-BR] Lê um número escrito no padrão brasileiro: vírgula decimal e ponto de milhar ("1.234,56", "1234,56", "1.234", "-0,5", ",5").
	/// [EN] Reads a number written in the Brazilian format: decimal comma and thousands dot ("1.234,56", "1234,56", "1.234", "-0,5", ",5").
	/// </summary>
	/// <remarks>
	/// [PT-BR] Estrito de propósito: o ponto só é aceito como separador de milhar em grupos de três dígitos. "10.5" e "1.50" são ambíguos - podem ter vindo de um sistema em inglês - e o decimal.Parse em pt-BR os leria como 105 e 150, sem aviso. Aqui eles não são reconhecidos, para quem chama decidir o que fazer.
	/// Espaços nas pontas (inclusive o espaço rígido, comum em textos copiados da web) são ignorados. Símbolo de moeda, porcentagem e espaço entre os dígitos não são aceitos.
	/// [EN] Strict on purpose: the dot is only accepted as a thousands separator in groups of three digits. "10.5" and "1.50" are ambiguous - they may come from a system in English - and decimal.Parse in pt-BR would read them as 105 and 150, silently. Here they are not recognized, so the caller decides what to do.
	/// Leading and trailing spaces (including the non-breaking space, common in text copied from the web) are ignored. Currency symbols, percent signs and spaces between digits are not accepted.
	/// </remarks>
	/// <param name="text">
	/// [PT-BR] O texto com o número.
	/// [EN] The text with the number.
	/// </param>
	/// <param name="number">
	/// [PT-BR] O número lido, ou 0 quando o texto não é um número no padrão brasileiro.
	/// [EN] The number read, or 0 when the text is not a number in the Brazilian format.
	/// </param>
	/// <returns>
	/// [PT-BR] true se o texto é um número no padrão brasileiro que cabe em decimal; caso contrário, false.
	/// [EN] true if the text is a number in the Brazilian format that fits in a decimal; otherwise, false.
	/// </returns>
	public static bool TryParseBrazilianNumber(this string? text, out decimal number) {
		number = 0;
		if (text.IsNullOrWhiteSpace()) { return false; }

		string trimmed = text.Trim();
		if (!trimmed.Any(c => c >= '0' && c <= '9') || !BrazilianNumberPattern.IsMatch(trimmed)) { return false; }

		// Já validado: sem os pontos de milhar e com ponto decimal, o texto é lido na cultura invariante
		string invariant = trimmed.Replace(".", string.Empty).Replace(',', '.');
		return decimal.TryParse(invariant, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out number);
	}

	/// <summary>
	/// [PT-BR] Extrai um número no padrão brasileiro de um texto com outros caracteres ("R$ 1.234,56", "-R$ 13,40", "13,40 reais"): remove tudo o que não é dígito, ponto, vírgula ou sinal de menos e lê o resto com TryParseBrazilianNumber.
	/// [EN] Extracts a number in the Brazilian format from a text with other characters ("R$ 1.234,56", "-R$ 13,40", "13,40 reais"): removes everything that is not a digit, dot, comma or minus sign and reads the rest with TryParseBrazilianNumber.
	/// </summary>
	/// <remarks>
	/// [PT-BR] Amplo de propósito: qualquer texto com dígitos pode virar número ("Pedido 123" vira 123). Parênteses e porcentagem são removidos como os demais caracteres: "(13,40)" vira 13,40, sem o sinal, e "13,40%" vira 13,40, sem a escala. O que sobra continua estrito: "10.5", "13,40-" e "10-20" não são reconhecidos. Para aceitar só o número, use TryParseBrazilianNumber.
	/// [EN] Broad on purpose: any text with digits may become a number ("Pedido 123" becomes 123). Parentheses and percent signs are removed like any other character: "(13,40)" becomes 13.40, without the sign, and "13,40%" becomes 13.40, without the scale. What is left is still strict: "10.5", "13,40-" and "10-20" are not recognized. To accept only the number, use TryParseBrazilianNumber.
	/// </remarks>
	/// <param name="text">
	/// [PT-BR] O texto com o número.
	/// [EN] The text with the number.
	/// </param>
	/// <param name="number">
	/// [PT-BR] O número extraído, ou 0 quando não há um número no padrão brasileiro.
	/// [EN] The extracted number, or 0 when there is no number in the Brazilian format.
	/// </param>
	/// <returns>
	/// [PT-BR] true se, sem os outros caracteres, o texto é um número no padrão brasileiro que cabe em decimal; caso contrário, false.
	/// [EN] true if, without the other characters, the text is a number in the Brazilian format that fits in a decimal; otherwise, false.
	/// </returns>
	public static bool TryExtractBrazilianNumber(this string? text, out decimal number) {
		number = 0;
		if (text.IsNullOrWhiteSpace()) { return false; }

		return NonNumberCharacters.Replace(text, string.Empty).TryParseBrazilianNumber(out number);
	}

	/// <summary>
	/// [PT-BR] Converte um double em decimal com 15 dígitos significativos, como o Excel mostra o número: o 4,3 lido de uma planilha vira 4,3, e não 4,2999999999999998223643160600.
	/// [EN] Converts a double to a decimal with 15 significant digits, the way Excel shows the number: 4.3 read from a spreadsheet becomes 4.3, and not 4.2999999999999998223643160600.
	/// </summary>
	/// <remarks>
	/// [PT-BR] O cast (decimal) mudou no .NET 11: antes arredondava para 15 dígitos significativos, agora converte o valor binário exato do double, e a Microsoft não oferece chave para voltar. Este método dá o mesmo resultado em qualquer runtime, porque arredonda pelo texto com 15 dígitos ("G15") em vez de depender do cast.
	/// [EN] The (decimal) cast changed in .NET 11: it used to round to 15 significant digits, now it converts the exact binary value of the double, and Microsoft offers no switch to go back. This method gives the same result on any runtime, because it rounds through the text with 15 digits ("G15") instead of relying on the cast.
	/// </remarks>
	/// <param name="value">
	/// [PT-BR] O número em double, como o de uma célula de planilha.
	/// [EN] The number as a double, such as a spreadsheet cell's.
	/// </param>
	/// <param name="number">
	/// [PT-BR] O número convertido, ou 0 quando o double não cabe em decimal.
	/// [EN] The converted number, or 0 when the double does not fit in a decimal.
	/// </param>
	/// <returns>
	/// [PT-BR] true se o double é finito e cabe em decimal; false para NaN, infinito ou fora da faixa do decimal.
	/// [EN] true if the double is finite and fits in a decimal; false for NaN, infinity or outside the decimal range.
	/// </returns>
	public static bool TryToDecimal(this double value, out decimal number) {
		number = 0;
		if (double.IsNaN(value) || double.IsInfinity(value)) { return false; }

		string text = value.ToString("G15", CultureInfo.InvariantCulture);
		return decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out number);
	}
}
