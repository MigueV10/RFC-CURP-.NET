using _02_razor.Models;
using _02_razor.Models.Rfc;
using _02_razor.Normalizators;
using System.Globalization;
using System.Text;

namespace _02_razor.Services.Rfc
{
    public class RfcService : IRfcService
    {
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

        public RfcComputationResult Calcular(RfcComputationRequest request)
        {
            var rfc10 = ConstruirRfc10(request);
            var nombreCompleto = ConstruirNombreCompleto(request);
            var homonimia = CalcularClaveHomonimia(nombreCompleto);
            var rfc12 = $"{rfc10}{homonimia}";
            var digito = CalcularDigitoVerificador(rfc12);

            return new RfcComputationResult
            {
                RFC10 = rfc10,
                Homonimia = homonimia,
                DigitoVerificador = digito,
                CURP = ConstruirCurp(request)
            };
        }

        private static string ConstruirRfc10(RfcComputationRequest request)
        {
            var ap1 = LimpiarTextoNominal(request.ApellidoPaterno);
            var ap2 = LimpiarTextoNominal(request.ApellidoMaterno);
            var nombre = NombreParaClave(request.Nombre);

            var inicialAp1 = PrimeraLetra(ap1);
            var vocalAp1 = PrimeraVocalInterna(ap1);
            var inicialAp2 = PrimeraLetra(ap2);
            var inicialNombre = PrimeraLetra(nombre);

            return $"{inicialAp1}{vocalAp1}{inicialAp2}{inicialNombre}{request.FechaNacimiento:yyMMdd}";
        }

        private static string ConstruirNombreCompleto(RfcComputationRequest request)
        {
            var ap1 = LimpiarTextoHomonimia(request.ApellidoPaterno);
            var ap2 = LimpiarTextoHomonimia(request.ApellidoMaterno);
            var nombre = LimpiarTextoHomonimia(request.Nombre);

            return Cadenas.QuitarEspacios($"{ap1} {ap2} {nombre}");
        }

        private static string CalcularClaveHomonimia(string nombreCompleto)
        {
            var valores = new StringBuilder();
            foreach (var c in nombreCompleto)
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

        private static char CalcularDigitoVerificador(string rfc12)
        {
            var texto = rfc12.Trim().ToUpperInvariant();
            var suma = 0;

            for (var i = 0; i < 12; i++)
            {
                var caracter = texto[i];
                var valor = ValoresAnexoIII.TryGetValue(caracter, out var encontrado) ? encontrado : 0;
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

        private static string ConstruirCurp(RfcComputationRequest request)
        {
            var ap1 = LimpiarTextoNominal(request.ApellidoPaterno);
            var ap2 = LimpiarTextoNominal(request.ApellidoMaterno);
            var nombre = NombreParaClave(request.Nombre);

            var c1 = PrimeraLetra(ap1);
            var c2 = PrimeraVocalInterna(ap1);
            var c3 = PrimeraLetra(ap2);
            var c4 = PrimeraLetra(nombre);
            var fecha = request.FechaNacimiento.ToString("yyMMdd", CultureInfo.InvariantCulture);
            var sexo = (char)request.Genero;
            var estado = LimpiarEstado(request.Estado);
            var c14 = PrimeraConsonanteInterna(ap1);
            var c15 = PrimeraConsonanteInterna(ap2);
            var c16 = PrimeraConsonanteInterna(nombre);

            var baseCurp = $"{c1}{c2}{c3}{c4}{fecha}{sexo}{estado}{c14}{c15}{c16}";
            var c17 = DigitoDiferenciador(request.FechaNacimiento, baseCurp);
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
            var conservandoEnie = mayus.Replace("Ñ", "#ENIE#");
            var sinAcentos = conservandoEnie.QuitarAcentos().Replace("#ENIE#", "Ñ");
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

        private static string LimpiarTextoHomonimia(string? valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
            {
                return string.Empty;
            }

            var mayus = Cadenas.QuitarEspacios(valor).ToUpperInvariant();
            var conservandoEnie = mayus.Replace("Ñ", "#ENIE#");
            var sinAcentos = conservandoEnie.QuitarAcentos().Replace("#ENIE#", "Ñ");
            var sb = new StringBuilder();

            foreach (var ch in sinAcentos)
            {
                if ((ch is >= 'A' and <= 'Z') || (ch is >= '0' and <= '9') || ch == ' ' || ch == '&' || ch == 'Ñ')
                {
                    sb.Append(ch);
                }
            }

            return Cadenas.QuitarEspacios(sb.ToString());
        }

        private static string NombreParaClave(string? nombre)
        {
            var limpio = LimpiarTextoNominal(nombre);
            var partes = limpio.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (partes.Length <= 1)
            {
                return limpio;
            }

            var ignorar = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "JOSE", "MARIA", "MA", "J"
            };

            foreach (var parte in partes)
            {
                if (!ignorar.Contains(parte))
                {
                    return parte;
                }
            }

            return partes[0];
        }

        private static char PrimeraLetra(string valor)
        {
            return string.IsNullOrWhiteSpace(valor) ? 'X' : valor[0];
        }

        private static char PrimeraVocalInterna(string valor)
        {
            if (valor.Length < 2)
            {
                return 'X';
            }

            for (var i = 1; i < valor.Length; i++)
            {
                if ("AEIOU".Contains(valor[i]))
                {
                    return valor[i];
                }
            }

            return 'X';
        }

        private static char PrimeraConsonanteInterna(string valor)
        {
            if (valor.Length < 2)
            {
                return 'X';
            }

            for (var i = 1; i < valor.Length; i++)
            {
                var c = valor[i];
                if (c is >= 'A' and <= 'Z' && !"AEIOU".Contains(c))
                {
                    return c;
                }
            }

            return 'X';
        }

        private static string LimpiarEstado(string? estado)
        {
            if (string.IsNullOrWhiteSpace(estado))
            {
                return "NE";
            }

            var clave = estado.Trim().ToUpperInvariant();
            if (Persona.Estados.ContainsKey(clave))
            {
                return clave;
            }

            return "NE";
        }

        private static char DigitoDiferenciador(DateTime fechaNacimiento, string baseCurp)
        {
            var hash = Semilla(baseCurp);
            if (fechaNacimiento.Year < 2000)
            {
                return (char)('0' + (hash % 10));
            }

            const string letras = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            return letras[hash % letras.Length];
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
            if (digito == 10)
            {
                digito = 0;
            }

            return (char)('0' + digito);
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
