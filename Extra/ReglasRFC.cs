using _02_razor.Models;
using _02_razor.Normalizators;
using System.Globalization;
using System.Text;

namespace _02_razor.Extra
{
    public static class ReglasRFC
    {
        private static readonly HashSet<string> PalabrasAltisonantes = new(StringComparer.OrdinalIgnoreCase)
        {
            "BACA",
            "BUEI",
            "BUEY",
            "CACA",
            "CACO",
            "CAGA",
            "CAGO",
            "CAKA",
            "CAKO",
            "COGE",
            "COGI",
            "COJA",
            "COJE",
            "COJI",
            "COJO",
            "COLA",
            "CONE",
            "CONO",
            "COLO",
            "CULO",
            "FEOA",
            "FETO",
            "GUEI",
            "GUEY",
            "JETA",
            "JOTO",
            "KACA",
            "KACO",
            "KAGA",
            "KAGO",
            "KAKA",
            "KAKO",
            "KOGE",
            "KOGI",
            "KOJA",
            "KOJE",
            "KOJI",
            "KOJO",
            "KOLA",
            "KONO",
            "KULO",
            "LILO",
            "LOCA",
            "LOCO",
            "LOKA",
            "LOKO",
            "MAME",
            "MAMO",
            "MEAR",
            "MEAS",
            "MEON",
            "MIAR",
            "MION",
            "MOCO",
            "MOKO",
            "MULA",
            "MULO",
            "NACA",
            "NACO",
            "PEDA",
            "PEDO",
            "PENE",
            "PIPI",
            "PITO",
            "POPO",
            "PUTA",
            "PUTO",
            "QULO",
            "RATA",
            "ROBA",
            "ROBE",
            "ROBO",
            "RUIN",
            "SINO",
            "TOHR",
            "VACA",
            "VAGA",
            "VAGO",
            "VUEI",
            "VUEY",
            "WUEI",
            "WUEY"
        };
        private static readonly Dictionary<char, int> ValoresAnexoI = new()
        {
            [' '] = 0,
            ['&'] = 10,
            ['0'] = 0,
            ['1'] = 1,
            ['2'] = 2,
            ['3'] = 3,
            ['4'] = 4,
            ['5'] = 5,
            ['6'] = 6,
            ['7'] = 7,
            ['8'] = 8,
            ['9'] = 9,
            ['A'] = 11,
            ['B'] = 12,
            ['C'] = 13,
            ['D'] = 14,
            ['E'] = 15,
            ['F'] = 16,
            ['G'] = 17,
            ['H'] = 18,
            ['I'] = 19,
            ['J'] = 21,
            ['K'] = 22,
            ['L'] = 23,
            ['M'] = 24,
            ['N'] = 25,
            ['O'] = 26,
            ['P'] = 27,
            ['Q'] = 28,
            ['R'] = 29,
            ['S'] = 32,
            ['T'] = 33,
            ['U'] = 34,
            ['V'] = 35,
            ['W'] = 36,
            ['X'] = 37,
            ['Y'] = 38,
            ['Z'] = 39,
            ['Ñ'] = 40
        };

        private static readonly Dictionary<int, char> ValoresAnexoII = new()
        {
            [0] = '1',
            [1] = '2',
            [2] = '3',
            [3] = '4',
            [4] = '5',
            [5] = '6',
            [6] = '7',
            [7] = '8',
            [8] = '9',
            [9] = 'A',
            [10] = 'B',
            [11] = 'C',
            [12] = 'D',
            [13] = 'E',
            [14] = 'F',
            [15] = 'G',
            [16] = 'H',
            [17] = 'I',
            [18] = 'J',
            [19] = 'K',
            [20] = 'L',
            [21] = 'M',
            [22] = 'N',
            [23] = 'P',
            [24] = 'Q',
            [25] = 'R',
            [26] = 'S',
            [27] = 'T',
            [28] = 'U',
            [29] = 'V',
            [30] = 'W',
            [31] = 'X',
            [32] = 'Y',
            [33] = 'Z'
        };

        private static readonly Dictionary<char, int> ValoresAnexoIII = new()
        {
            ['0'] = 0,
            ['1'] = 1,
            ['2'] = 2,
            ['3'] = 3,
            ['4'] = 4,
            ['5'] = 5,
            ['6'] = 6,
            ['7'] = 7,
            ['8'] = 8,
            ['9'] = 9,
            ['A'] = 10,
            ['B'] = 11,
            ['C'] = 12,
            ['D'] = 13,
            ['E'] = 14,
            ['F'] = 15,
            ['G'] = 16,
            ['H'] = 17,
            ['I'] = 18,
            ['J'] = 19,
            ['K'] = 20,
            ['L'] = 21,
            ['M'] = 22,
            ['N'] = 23,
            ['&'] = 24,
            ['O'] = 25,
            ['P'] = 26,
            ['Q'] = 27,
            ['R'] = 28,
            ['S'] = 29,
            ['T'] = 30,
            ['U'] = 31,
            ['V'] = 32,
            ['W'] = 33,
            ['X'] = 34,
            ['Y'] = 35,
            ['Z'] = 36,
            [' '] = 37,
            ['Ñ'] = 38
        };

        public static void CompletarIdentificadores(Persona persona)
        {
            persona.Ap1 ??= string.Empty;
            persona.Ap2 ??= string.Empty;
            persona.Estado = NormalizarEstadoClave(persona.Estado);

            var rfc10 = ConstruirRfc10(persona.Ap1, persona.Ap2, persona.Nombre, persona.FechaNacimiento);
            var nombreCompleto = ConstruirNombreCompleto(persona.Ap1, persona.Ap2, persona.Nombre);
            var homoYDigito = CalcularHomoclave(nombreCompleto, rfc10);

            persona.RFC10 = rfc10;
            persona.RFCHomoClave = homoYDigito;
            persona.CURP = ConstruirCurp(persona.Ap1, persona.Ap2, persona.Nombre, persona.FechaNacimiento, persona.Genero, persona.Estado);
        }

        public static string NormalizarEstadoClave(string? estado)
        {
            if (string.IsNullOrWhiteSpace(estado))
            {
                return string.Empty;
            }

            var texto = estado.Trim();
            var clave = texto.ToUpperInvariant();
            if (Persona.Estados.ContainsKey(clave))
            {
                return clave;
            }

            foreach (var item in Persona.Estados)
            {
                if (string.Equals(item.Value, texto, StringComparison.OrdinalIgnoreCase))
                {
                    return item.Key;
                }
            }

            return string.Empty;
        }

        public static string CalcularHomoclave(string nombreCompleto, string rfc10)
        {
            var homonimia = CalcularClaveHomonimia(nombreCompleto);
            var rfc12 = (rfc10 + homonimia).ToUpperInvariant();
            var verificador = CalcularDigitoVerificador(rfc12);
            return $"{homonimia}{verificador}";
        }

        public static string CalcularClaveHomonimia(string nombreCompleto)
        {
            var nombreNormalizado = NormalizarNombreHomonimia(nombreCompleto);
            var valores = new StringBuilder();

            foreach (var c in nombreNormalizado)
            {
                var valor = ValoresAnexoI.TryGetValue(c, out var encontrado) ? encontrado : 0;
                valores.Append(valor.ToString("00", CultureInfo.InvariantCulture));
            }

            var cadena = $"0{valores}";
            var suma = 0;

            for (var i = 0; i < cadena.Length - 1; i++)
            {
                var par = int.Parse(cadena.Substring(i, 2), CultureInfo.InvariantCulture);
                var segundoDigito = cadena[i + 1] - '0';
                suma += par * segundoDigito;
            }

            var ultimasTres = suma % 1000;
            var cociente = ultimasTres / 34;
            var residuo = ultimasTres % 34;

            return $"{ValoresAnexoII[cociente]}{ValoresAnexoII[residuo]}";
        }

        public static char CalcularDigitoVerificador(string rfc12)
        {
            var texto = rfc12.Trim().ToUpperInvariant();
            var suma = 0;

            for (var i = 0; i < 12; i++)
            {
                var valor = ValoresAnexoIII.TryGetValue(texto[i], out var encontrado) ? encontrado : 0;
                var factor = 13 - i;
                suma += valor * factor;
            }

            var residuo = suma % 11;
            if (residuo == 0)
            {
                return '0';
            }

            var resultado = 11 - residuo;
            if (resultado == 10)
            {
                return 'A';
            }

            return (char)('0' + resultado);
        }

        private static string ConstruirRfc10(string? ap1Raw, string? ap2Raw, string? nombreRaw, DateTime fecha)
        {
            var ap1 = LimpiarTextoNominal(ap1Raw);
            var ap2 = LimpiarTextoNominal(ap2Raw);
            var nombre = NombreParaClave(nombreRaw);

            return $"{PrimeraLetra(ap1)}{PrimeraVocalInterna(ap1)}{PrimeraLetra(ap2)}{PrimeraLetra(nombre)}{fecha:yyMMdd}";
        }

        private static string ConstruirNombreCompleto(string? ap1Raw, string? ap2Raw, string? nombreRaw)
        {
            var ap1 = NormalizarNombreHomonimia(ap1Raw);
            var ap2 = NormalizarNombreHomonimia(ap2Raw);
            var nombre = NormalizarNombreHomonimia(nombreRaw);

            return Cadenas.QuitarEspacios($"{ap1} {ap2} {nombre}");
        }

        private static string ConstruirCurp(string? ap1Raw, string? ap2Raw, string? nombreRaw, DateTime fecha, Persona.Generos genero, string estado)
        {
            var ap1 = LimpiarTextoNominal(ap1Raw);
            var ap2 = LimpiarTextoNominal(ap2Raw);
            var nombre = NombreParaClave(nombreRaw);

            var clave = $"{PrimeraLetra(ap1)}{PrimeraVocalInterna(ap1)}{PrimeraLetra(ap2)}{PrimeraLetra(nombre)}";
            clave = AjustarAltisonante(clave);

            var baseCurp =
                $"{clave}" +
                $"{fecha:yyMMdd}{(char)genero}{estado}" +
                $"{PrimeraConsonanteInterna(ap1)}{PrimeraConsonanteInterna(ap2)}{PrimeraConsonanteInterna(nombre)}";

            var c17 = DigitoDiferenciador(fecha, baseCurp);
            var c18 = DigitoVerificadorCurp($"{baseCurp}{c17}");
            return $"{baseCurp}{c17}{c18}";
        }

        private static string LimpiarTextoNominal(string? valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                return string.Empty;
            }

            var mayus = Cadenas.QuitarEspacios(valor).ToUpperInvariant();
            var sinAcentos = mayus.Replace("Ñ", "#ENIE#").QuitarAcentos().Replace("#ENIE#", "Ñ");
            var sb = new StringBuilder();

            foreach (var ch in sinAcentos)
            {
                if ((ch is >= 'A' and <= 'Z') || ch == ' ' || ch == '&' || ch == 'Ñ')
                {
                    sb.Append(ch == 'Ñ' ? 'X' : ch);
                }
            }

            return sb.ToString().Trim();
        }

        private static string NormalizarNombreHomonimia(string? texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                return string.Empty;
            }

            var mayus = Cadenas.QuitarEspacios(texto).ToUpperInvariant();
            var sinAcentos = mayus.Replace("Ñ", "#ENIE#").QuitarAcentos().Replace("#ENIE#", "Ñ");
            var sb = new StringBuilder();
            var ultimoEspacio = false;

            foreach (var c in sinAcentos)
            {
                var esValido = (c is >= 'A' and <= 'Z') || (c is >= '0' and <= '9') || c == 'Ñ' || c == '&' || c == ' ';
                if (!esValido)
                {
                    continue;
                }

                if (c == ' ')
                {
                    if (!ultimoEspacio)
                    {
                        sb.Append(' ');
                        ultimoEspacio = true;
                    }

                    continue;
                }

                ultimoEspacio = false;
                sb.Append(c);
            }

            return sb.ToString().Trim();
        }

        private static string NombreParaClave(string? nombreRaw)
        {
            var limpio = LimpiarTextoNominal(nombreRaw);
            var partes = limpio.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (partes.Length <= 1)
            {
                return limpio;
            }

            var ignorar = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "JOSE", "MARIA", "MA", "J" };
            foreach (var parte in partes)
            {
                if (!ignorar.Contains(parte))
                {
                    return parte;
                }
            }

            return partes[0];
        }

        private static char PrimeraLetra(string texto) => string.IsNullOrWhiteSpace(texto) ? 'X' : texto[0];

        private static char PrimeraVocalInterna(string texto)
        {
            if (texto.Length < 2)
            {
                return 'X';
            }

            for (var i = 1; i < texto.Length; i++)
            {
                if ("AEIOU".Contains(texto[i]))
                {
                    return texto[i];
                }
            }

            return 'X';
        }

        private static char PrimeraConsonanteInterna(string texto)
        {
            if (texto.Length < 2)
            {
                return 'X';
            }

            for (var i = 1; i < texto.Length; i++)
            {
                var c = texto[i];
                if (c is >= 'A' and <= 'Z' && !"AEIOU".Contains(c))
                {
                    return c;
                }
            }

            return 'X';
        }

        private static char DigitoDiferenciador(DateTime fecha, string _)
        {
            if (fecha.Year < 2000)
            {
                return '0';
            }

            return 'A';
        }

        private static string AjustarAltisonante(string clave)
        {
            if (!PalabrasAltisonantes.Contains(clave))
            {
                return clave;
            }

            var chars = clave.ToCharArray();
            for (var i = 0; i < chars.Length; i++)
            {
                if ("AEIOU".Contains(chars[i]))
                {
                    chars[i] = 'X';
                    break;
                }
            }

            return new string(chars);
        }

        private static char DigitoVerificadorCurp(string curp17)
        {
            const string tabla = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            var suma = 0;

            for (var i = 0; i < curp17.Length; i++)
            {
                var valor = tabla.IndexOf(curp17[i]);
                suma += Math.Max(valor, 0) * (18 - i);
            }

            var digito = 10 - (suma % 10);
            return (char)('0' + (digito == 10 ? 0 : digito));
        }

        private static int Semilla(string texto)
        {
            unchecked
            {
                var hash = 17;
                foreach (var c in texto)
                {
                    hash = (hash * 31) + c;
                }

                return Math.Abs(hash);
            }
        }
    }
}
