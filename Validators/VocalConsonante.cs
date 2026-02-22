using System.ComponentModel.DataAnnotations;

namespace _02_razor.Validators
{
    public class VocalConsonante : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            // si esta vacia la cadena
            if (value == null || (value is string str && string.IsNullOrWhiteSpace(str)))
            {
                return ValidationResult.Success;
            }

            if (value is string str1)
            {
                bool hasVowel = false;
                bool hasConsonant = false;

                // str1 no debe contener espacios antes ni despues
                str1 = Normalizators.Cadenas.QuitarEspacios(str1);
                // str1 no puede tener acentos
                str1 = Normalizators.Cadenas.QuitarAcentos(str1);

                // cada palabra de str1 debe tener por lo menos 2 caracteres
                if (!DosCaracteres(str1))
                {
                    return new ValidationResult(
                        $"Cada palabra de {validationContext.DisplayName} debe tener por lo menos 2 caracteres.");
                }

                foreach (char c in str1)
                {
                    if (char.IsLetter(c))
                    {
                        if ("AEIOUaeiou".Contains(c))
                        {
                            hasVowel = true;
                        }
                        else
                        {
                            hasConsonant = true;
                        }
                    }

                    if (hasVowel && hasConsonant)
                    {
                        return ValidationResult.Success;
                    }
                }
            }

            return new ValidationResult($"El {validationContext.DisplayName} debe contener al menos una vocal y una consonante.");
        }

        private bool DosCaracteres(string str)
        {
            string[] palabras = str.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            foreach (string palabra in palabras)
            {
                if (palabra.Length < 2)
                {
                    return false;
                }
            }
            return true;
        }
    }
}