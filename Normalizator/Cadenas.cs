using System.Globalization;
using System.Text;

namespace _02_razor.Normalizators
{
    public static class Cadenas
    {
        public static string QuitarEspacios(string cadena)
        {
            if (string.IsNullOrWhiteSpace(cadena))
            {
                return string.Empty;
            }

            var normalizada = cadena.Trim();
            var sb = new StringBuilder(normalizada.Length);
            var ultimoFueEspacio = false;

            foreach (var caracter in normalizada)
            {
                if (char.IsWhiteSpace(caracter))
                {
                    if (!ultimoFueEspacio)
                    {
                        sb.Append(' ');
                        ultimoFueEspacio = true;
                    }

                    continue;
                }

                sb.Append(caracter);
                ultimoFueEspacio = false;
            }

            return sb.ToString();
        }

        public static string QuitarAcentos(this string cadena) =>
            new string(
                cadena.Normalize(NormalizationForm.FormD)
                    .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    .ToArray())
            .Normalize(NormalizationForm.FormC);
    }
}
