using System;
using System.Globalization;

namespace GCScript.ExtensionMethods;

/// <summary>
/// [PT-BR] Formatação e conferência de datas. O texto sai igual em qualquer máquina: a cultura é a invariante (ano
/// gregoriano) e o separador escolhido entra literal, sem virar o separador da cultura.
/// [EN] Date formatting and checks. The text is the same on any machine: the culture is invariant (Gregorian year) and the
/// chosen separator is literal, never replaced by the culture's separator.
/// </summary>
public static class GCScriptDateTimeExtensions
{
    private const string Iso8601 = @"yyyy-MM-dd'T'HH\:mm\:ss'Z'";

    /// <summary>Três partes com o separador literal entre elas (a barra invertida faz o caractere valer como ele mesmo).</summary>
    private static string Padrao(string primeira, string segunda, string terceira, char separador)
        => $@"{primeira}\{separador}{segunda}\{separador}{terceira}";

    private static string DiaMesAno(char separador) => Padrao("dd", "MM", "yyyy", separador);

    private static string AnoMesDia(char separador) => Padrao("yyyy", "MM", "dd", separador);

    private static string MesDiaAno(char separador) => Padrao("MM", "dd", "yyyy", separador);

    private static string HoraMinuto(char separador) => $@"HH\{separador}mm";

    private static string Formatar(DateTime data, string formato) => data.ToString(formato, CultureInfo.InvariantCulture);

    private static string Formatar(DateTimeOffset data, string formato) => data.ToString(formato, CultureInfo.InvariantCulture);

    /// <summary>
    /// Converts a given date-time to yyyy-MM-ddTHH:mm:ssZ. You can also specify the separator. 
    /// </summary>
    /// <param name="dateTime">The date time.</param>
    /// <returns>Returns string in the format of yyyy-MM-ddTHH:mm:ssZ</returns>
    public static string ToISO8601(this DateTime dateTime) => Formatar(dateTime, Iso8601);

    /// <summary>
    /// Converts a given date-time to yyyy-MM-ddTHH:mm:ssZ. You can also specify the separator. 
    /// </summary>
    /// <param name="dateTimeOffset">The date time.</param>
    /// <returns>Returns string in the format of yyyy-MM-ddTHH:mm:ssZ</returns>
    public static string ToISO8601(this DateTimeOffset dateTimeOffset) => Formatar(dateTimeOffset, Iso8601);

    /// <summary>
    /// Converts a given date-time to yyyy-MM-ddTHH:mm:ssZ. You can also specify the separator. 
    /// </summary>
    /// <param name="dateTime">The date time.</param>
    /// <returns>Returns string in the format of yyyy-MM-ddTHH:mm:ssZ</returns>
    public static string ToISO8601(this DateTime? dateTime)
    {
        if (dateTime == null) { return ""; }
        return Formatar(dateTime.Value, Iso8601);
    }

    /// <summary>
    /// Converts a given date-time to yyyy-MM-ddTHH:mm:ssZ. You can also specify the separator. 
    /// </summary>
    /// <param name="dateTimeOffset">The date time.</param>
    /// <returns>Returns string in the format of yyyy-MM-ddTHH:mm:ssZ</returns>
    public static string ToISO8601(this DateTimeOffset? dateTimeOffset)
    {
        if (dateTimeOffset == null) { return ""; }
        return Formatar(dateTimeOffset.Value, Iso8601);
    }

    /// <summary>
    /// Converts a given date-time to dd-MM-yyyy. You can also specify the separator. 
    /// </summary>
    /// <param name="dateTime">The date time.</param>
    /// <param name="separator">The separator.</param>
    /// <returns>Returns string in the format of dd-MM-yyyy</returns>
    public static string ToDDMMYYYY(this DateTime dateTime, char separator = '-') => Formatar(dateTime, DiaMesAno(separator));

    /// <summary>
    /// Converts a given date-time to dd-MM-yyyy. You can also specify the separator. 
    /// </summary>
    /// <param name="dateTimeOffset">The date time.</param>
    /// <param name="separator">The separator.</param>
    /// <returns>Returns string in the format of dd-MM-yyyy</returns>
    public static string ToDDMMYYYY(this DateTimeOffset dateTimeOffset, char separator = '-') => Formatar(dateTimeOffset, DiaMesAno(separator));

    /// <summary>
    /// Converts a given date-time to dd-MM-yyyy. You can also specify the separator. 
    /// </summary>
    /// <param name="dateTime">The date time.</param>
    /// <param name="separator">The separator.</param>
    /// <returns>Returns string in the format of dd-MM-yyyy</returns>
    public static string ToDDMMYYYY(this DateTime? dateTime, char separator = '-')
    {
        if (dateTime == null) { return ""; }
        return Formatar(dateTime.Value, DiaMesAno(separator));
    }

    /// <summary>
    /// Converts a given date-time to dd-MM-yyyy. You can also specify the separator. 
    /// </summary>
    /// <param name="dateTimeOffset">The date time.</param>
    /// <param name="separator">The separator.</param>
    /// <returns>Returns string in the format of dd-MM-yyyy</returns>
    public static string ToDDMMYYYY(this DateTimeOffset? dateTimeOffset, char separator = '-')
    {
        if (dateTimeOffset == null) { return ""; }
        return Formatar(dateTimeOffset.Value, DiaMesAno(separator));
    }

    /// <summary>
    /// Converts a given date-time to yyyy-MM-dd. You can also specify the separator. 
    /// </summary>
    /// <param name="dateTime">The date time.</param>
    /// <param name="separator">The separator.</param>
    /// <returns>Returns string in the format of yyyy-MM-dd</returns>
    public static string ToYYYYMMDD(this DateTime dateTime, char separator = '-') => Formatar(dateTime, AnoMesDia(separator));

    /// <summary>
    /// Converts a given date-time to yyyy-MM-dd. You can also specify the separator. 
    /// </summary>
    /// <param name="dateTimeOffset">The date time.</param>
    /// <param name="separator">The separator.</param>
    /// <returns>Returns string in the format of yyyy-MM-dd</returns>
    public static string ToYYYYMMDD(this DateTimeOffset dateTimeOffset, char separator = '-') => Formatar(dateTimeOffset, AnoMesDia(separator));

    /// <summary>
    /// Converts a given date-time to yyyy-MM-dd. You can also specify the separator. 
    /// </summary>
    /// <param name="dateTime">The date time.</param>
    /// <param name="separator">The separator.</param>
    /// <returns>Returns string in the format of yyyy-MM-dd</returns>
    public static string ToYYYYMMDD(this DateTime? dateTime, char separator = '-')
    {
        if (dateTime == null) { return ""; }
        return Formatar(dateTime.Value, AnoMesDia(separator));
    }

    /// <summary>
    /// Converts a given date-time to yyyy-MM-dd. You can also specify the separator. 
    /// </summary>
    /// <param name="dateTimeOffset">The date time.</param>
    /// <param name="separator">The separator.</param>
    /// <returns>Returns string in the format of yyyy-MM-dd</returns>
    public static string ToYYYYMMDD(this DateTimeOffset? dateTimeOffset, char separator = '-')
    {
        if (dateTimeOffset == null) { return ""; }
        return Formatar(dateTimeOffset.Value, AnoMesDia(separator));
    }

    /// <summary>
    /// Converts a given date-time to MM/dd/yyyy. You can also specify the separator. 
    /// </summary>
    /// <param name="dateTime">The date time.</param>
    /// <param name="separator">The separator.</param>
    /// <returns>Returns string in the format of MM/dd/yyyy</returns>
    public static string ToMMDDYYYY(this DateTime dateTime, char separator = '-') => Formatar(dateTime, MesDiaAno(separator));

    /// <summary>
    /// Converts a given date-time to MM/dd/yyyy. You can also specify the separator. 
    /// </summary>
    /// <param name="dateTimeOffset">The date time.</param>
    /// <param name="separator">The separator.</param>
    /// <returns>Returns string in the format of MM/dd/yyyy</returns>
    public static string ToMMDDYYYY(this DateTimeOffset dateTimeOffset, char separator = '-') => Formatar(dateTimeOffset, MesDiaAno(separator));

    /// <summary>
    /// Converts a given date-time to MM/dd/yyyy. You can also specify the separator. 
    /// </summary>
    /// <param name="dateTime">The date time.</param>
    /// <param name="separator">The separator.</param>
    /// <returns>Returns string in the format of MM/dd/yyyy</returns>
    public static string ToMMDDYYYY(this DateTime? dateTime, char separator = '-')
    {
        if (dateTime == null) { return ""; }
        return Formatar(dateTime.Value, MesDiaAno(separator));
    }

    /// <summary>
    /// Converts a given date-time to MM/dd/yyyy. You can also specify the separator. 
    /// </summary>
    /// <param name="dateTimeOffset">The date time.</param>
    /// <param name="separator">The separator.</param>
    /// <returns>Returns string in the format of MM/dd/yyyy</returns>
    public static string ToMMDDYYYY(this DateTimeOffset? dateTimeOffset, char separator = '-')
    {
        if (dateTimeOffset == null) { return ""; }
        return Formatar(dateTimeOffset.Value, MesDiaAno(separator));
    }

    /// <summary>
    /// Converts a given date-time to HH:mm. You can also specify the separator.
    /// </summary>
    /// <param name="dateTime">The date time.</param>
    /// <param name="separator">The separator.</param>
    /// <returns>Returns string in the format of HH:mm</returns>
    public static string ToHHMM(this DateTime dateTime, char separator = ':') => Formatar(dateTime, HoraMinuto(separator));

    /// <summary>
    /// Converts a given date-time to HH:mm. You can also specify the separator.
    /// </summary>
    /// <param name="dateTimeOffset">The date time.</param>
    /// <param name="separator">The separator.</param>
    /// <returns>Returns string in the format of HH:mm</returns>
    public static string ToHHMM(this DateTimeOffset dateTimeOffset, char separator = ':') => Formatar(dateTimeOffset, HoraMinuto(separator));

    /// <summary>
    /// Converts a given date-time to HH:mm. You can also specify the separator.
    /// </summary>
    /// <param name="dateTime">The date time.</param>
    /// <param name="separator">The separator.</param>
    /// <returns>Returns string in the format of HH:mm</returns>
    public static string ToHHMM(this DateTime? dateTime, char separator = ':')
    {
        if (dateTime == null) { return ""; }
        return Formatar(dateTime.Value, HoraMinuto(separator));
    }

    /// <summary>
    /// Converts a given date-time to HH:mm. You can also specify the separator.
    /// </summary>
    /// <param name="dateTimeOffset">The date time.</param>
    /// <param name="separator">The separator.</param>
    /// <returns>Returns string in the format of HH:mm</returns>
    public static string ToHHMM(this DateTimeOffset? dateTimeOffset, char separator = ':')
    {
        if (dateTimeOffset == null) { return ""; }
        return Formatar(dateTimeOffset.Value, HoraMinuto(separator));
    }

    /// <summary>
    /// Determines whether the date is Today's date or Not.
    /// </summary>
    /// <param name="date">The date.</param>
    /// <returns>
    ///   <c>true</c> if the specified date is today; otherwise, <c>false</c>.
    /// </returns>
    public static bool IsToday(this DateTime date)
    {
        return date.Date == DateTime.Today.Date;
    }

    /// <summary>
    /// Determines whether the date is Today's date or Not.
    /// </summary>
    /// <param name="date">The date.</param>
    /// <returns>
    ///   <c>true</c> if the specified date is today; otherwise, <c>false</c>.
    /// </returns>
    public static bool IsToday(this DateTime? date)
    {
        if (date == null) { return false; }
        return date.Value.Date == DateTime.Today.Date;
    }

    /// <summary>
    /// Determines whether the date is Today's date or Not.
    /// </summary>
    /// <param name="date">The date.</param>
    /// <returns>
    ///   <c>true</c> if the specified date is today; otherwise, <c>false</c>.
    /// </returns>
    public static bool IsToday(this DateTimeOffset date)
    {
        return date.Date == DateTime.Today.Date;
    }

    /// <summary>
    /// Determines whether the date is Today's date or Not.
    /// </summary>
    /// <param name="date">The date.</param>
    /// <returns>
    ///   <c>true</c> if the specified date is today; otherwise, <c>false</c>.
    /// </returns>
    public static bool IsToday(this DateTimeOffset? date)
    {
        if (date == null) { return false; }
        return date.Value.Date == DateTime.Today.Date;
    }

#if NET6_0_OR_GREATER
    private static string Formatar(DateOnly data, string formato) => data.ToString(formato, CultureInfo.InvariantCulture);

    /// <summary>
    /// [PT-BR] Converte a data em dd-MM-yyyy, com o separador escolhido.
    /// [EN] Converts the date to dd-MM-yyyy, with the chosen separator.
    /// </summary>
    /// <param name="date">The date.</param>
    /// <param name="separator">The separator.</param>
    /// <returns>Returns string in the format of dd-MM-yyyy</returns>
    public static string ToDDMMYYYY(this DateOnly date, char separator = '-') => Formatar(date, DiaMesAno(separator));

    /// <summary>
    /// [PT-BR] Converte a data em dd-MM-yyyy, com o separador escolhido; sem data, texto vazio.
    /// [EN] Converts the date to dd-MM-yyyy, with the chosen separator; without a date, an empty string.
    /// </summary>
    /// <param name="date">The date.</param>
    /// <param name="separator">The separator.</param>
    /// <returns>Returns string in the format of dd-MM-yyyy</returns>
    public static string ToDDMMYYYY(this DateOnly? date, char separator = '-')
        => date is null ? "" : Formatar(date.Value, DiaMesAno(separator));

    /// <summary>
    /// [PT-BR] Converte a data em yyyy-MM-dd, com o separador escolhido.
    /// [EN] Converts the date to yyyy-MM-dd, with the chosen separator.
    /// </summary>
    /// <param name="date">The date.</param>
    /// <param name="separator">The separator.</param>
    /// <returns>Returns string in the format of yyyy-MM-dd</returns>
    public static string ToYYYYMMDD(this DateOnly date, char separator = '-') => Formatar(date, AnoMesDia(separator));

    /// <summary>
    /// [PT-BR] Converte a data em yyyy-MM-dd, com o separador escolhido; sem data, texto vazio.
    /// [EN] Converts the date to yyyy-MM-dd, with the chosen separator; without a date, an empty string.
    /// </summary>
    /// <param name="date">The date.</param>
    /// <param name="separator">The separator.</param>
    /// <returns>Returns string in the format of yyyy-MM-dd</returns>
    public static string ToYYYYMMDD(this DateOnly? date, char separator = '-')
        => date is null ? "" : Formatar(date.Value, AnoMesDia(separator));

    /// <summary>
    /// [PT-BR] Converte a data em MM-dd-yyyy, com o separador escolhido.
    /// [EN] Converts the date to MM-dd-yyyy, with the chosen separator.
    /// </summary>
    /// <param name="date">The date.</param>
    /// <param name="separator">The separator.</param>
    /// <returns>Returns string in the format of MM-dd-yyyy</returns>
    public static string ToMMDDYYYY(this DateOnly date, char separator = '-') => Formatar(date, MesDiaAno(separator));

    /// <summary>
    /// [PT-BR] Converte a data em MM-dd-yyyy, com o separador escolhido; sem data, texto vazio.
    /// [EN] Converts the date to MM-dd-yyyy, with the chosen separator; without a date, an empty string.
    /// </summary>
    /// <param name="date">The date.</param>
    /// <param name="separator">The separator.</param>
    /// <returns>Returns string in the format of MM-dd-yyyy</returns>
    public static string ToMMDDYYYY(this DateOnly? date, char separator = '-')
        => date is null ? "" : Formatar(date.Value, MesDiaAno(separator));

    /// <summary>
    /// [PT-BR] Indica se a data é hoje, pelo relógio local da máquina.
    /// [EN] Indicates whether the date is today, by the machine's local clock.
    /// </summary>
    /// <param name="date">The date.</param>
    /// <returns><c>true</c> if the date is today; otherwise, <c>false</c>.</returns>
    public static bool IsToday(this DateOnly date) => date == DateOnly.FromDateTime(DateTime.Today);

    /// <summary>
    /// [PT-BR] Indica se a data é hoje, pelo relógio local da máquina; sem data, falso.
    /// [EN] Indicates whether the date is today, by the machine's local clock; without a date, false.
    /// </summary>
    /// <param name="date">The date.</param>
    /// <returns><c>true</c> if the date is today; otherwise, <c>false</c>.</returns>
    public static bool IsToday(this DateOnly? date) => date is not null && date.Value.IsToday();
#endif
}
