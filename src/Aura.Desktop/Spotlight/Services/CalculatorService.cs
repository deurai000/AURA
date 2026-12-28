using System;
using System.Globalization;

namespace Aura.Desktop.Spotlight.Services;

public static class CalculatorService
{
    public static bool TryCalculate(
        string input,
        out string result)
    {
        result = string.Empty;

        if (string.IsNullOrWhiteSpace(input) ||
            input.Length > 150)
            return false;

        string expression = input.Trim()
            .Replace("×", "*")
            .Replace("÷", "/")
            .Replace("−", "-");

        if (expression.StartsWith("="))
            expression = expression[1..].Trim();

        try
        {
            double value = new Parser(expression).Parse();

            if (!double.IsFinite(value))
                return false;

            result = value.ToString(
                "G15",
                CultureInfo.InvariantCulture);

            return true;
        }
        catch
        {
            return false;
        }
    }

    private sealed class Parser
    {
        private readonly string _text;
        private int _position;

        public Parser(string text)
        {
            _text = text;
        }

        public double Parse()
        {
            double value = Expression();

            SkipSpaces();

            if (_position != _text.Length)
                throw new FormatException();

            return value;
        }

        private double Expression()
        {
            double value = Term();

            while (true)
            {
                if (Match('+'))
                    value += Term();
                else if (Match('-'))
                    value -= Term();
                else
                    return value;
            }
        }

        private double Term()
        {
            double value = Unary();

            while (true)
            {
                if (Match('*'))
                    value *= Unary();
                else if (Match('/'))
                    value /= Unary();
                else
                    return value;
            }
        }

        private double Unary()
        {
            if (Match('+'))
                return Unary();

            if (Match('-'))
                return -Unary();

            return Power();
        }

        private double Power()
        {
            double value = Primary();

            while (Match('%'))
                value /= 100;

            if (Match('^'))
                value = Math.Pow(value, Unary());

            return value;
        }

        private double Primary()
        {
            if (Match('('))
            {
                double value = Expression();

                Require(')');

                return value;
            }

            SkipSpaces();

            if (_position >= _text.Length)
                throw new FormatException();

            if (char.IsLetter(_text[_position]))
                return Function();

            int start = _position;

            while (_position < _text.Length &&
                (char.IsDigit(_text[_position]) ||
                 _text[_position] == '.'))
            {
                _position++;
            }

            if (start == _position)
                throw new FormatException();

            return double.Parse(
                _text[start.._position],
                CultureInfo.InvariantCulture);
        }

        private double Function()
        {
            int start = _position;

            while (_position < _text.Length &&
                   char.IsLetter(_text[_position]))
            {
                _position++;
            }

            string name = _text[start.._position]
                .ToLowerInvariant();

            if (name == "pi")
                return Math.PI;

            if (name == "e")
                return Math.E;

            Require('(');

            double value = Expression();

            double result;

            switch (name)
            {
                case "sqrt":
                    result = Math.Sqrt(value);
                    break;

                case "abs":
                    result = Math.Abs(value);
                    break;

                case "sin":
                    result = Math.Sin(value);
                    break;

                case "cos":
                    result = Math.Cos(value);
                    break;

                case "tan":
                    result = Math.Tan(value);
                    break;

                case "log":
                    result = Math.Log10(value);
                    break;

                case "ln":
                    result = Math.Log(value);
                    break;

                case "round":
                    int digits = 0;

                    if (Match(','))
                    {
                        double precision = Expression();

                        if (precision < 0 ||
                            precision > 15 ||
                            precision != Math.Truncate(precision))
                            throw new FormatException();

                        digits = (int)precision;
                    }

                    result = Math.Round(value, digits);
                    break;

                default:
                    throw new FormatException();
            }

            Require(')');

            return result;
        }

        private bool Match(char character)
        {
            SkipSpaces();

            if (_position >= _text.Length ||
                _text[_position] != character)
                return false;

            _position++;
            return true;
        }

        private void Require(char character)
        {
            if (!Match(character))
                throw new FormatException();
        }

        private void SkipSpaces()
        {
            while (_position < _text.Length &&
                   char.IsWhiteSpace(_text[_position]))
            {
                _position++;
            }
        }
    }
}
