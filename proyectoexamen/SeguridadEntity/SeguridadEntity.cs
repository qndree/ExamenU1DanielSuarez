using System;
using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace proyectoexamen.SeguridadEntity
{
    public class UppercaseAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            string s = value as string;
            if (string.IsNullOrEmpty(s)) return false;
            foreach (char c in s) if (char.IsUpper(c)) return true;
            return false;
        }
    }

    public class LowercaseAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            string s = value as string;
            if (string.IsNullOrEmpty(s)) return false;
            foreach (char c in s) if (char.IsLower(c)) return true;
            return false;
        }
    }

    public class DigitAttribute : ValidationAttribute
    {
        public override bool IsValid(object value)
        {
            string s = value as string;
            if (string.IsNullOrEmpty(s)) return false;
            foreach (char c in s) if (char.IsDigit(c)) return true;
            return false;
        }
    }

    public class SpecialCharAttribute : ValidationAttribute
    {
        private readonly string _specials = "@#$%&*";
        public override bool IsValid(object value)
        {
            string s = value as string;
            if (string.IsNullOrEmpty(s)) return false;
            foreach (char c in s) if (_specials.IndexOf(c) >= 0) return true;
            return false;
        }
    }

    public class SimpleRequisitos
    {
        public bool LongitudMinima { get; set; }
        public bool TieneMayuscula { get; set; }
        public bool TieneMinuscula { get; set; }
        public bool TieneNumero { get; set; }
        public bool TieneEspecial { get; set; }
    }

    // entidad: contiene la contraseña y las propiedades de resultado
    public class PasswordEntity
    {
        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [MinLength(8, ErrorMessage = "La contraseña debe tener al menos 8 caracteres.")]
        [Uppercase(ErrorMessage = "La contraseña debe contener al menos una letra mayúscula.")]
        [Lowercase(ErrorMessage = "La contraseña debe contener al menos una letra minúscula.")]
        [Digit(ErrorMessage = "La contraseña debe contener al menos un número.")]
        [SpecialChar(ErrorMessage = "La contraseña debe contener al menos un carácter especial (@, #, $, %, &, *).")]
        public string Password { get; set; }

        // Propiedades de resultado (rellenadas por el controlador)
        public bool EsValida { get; set; }
        public SimpleRequisitos Requisitos { get; set; }
    }
}

