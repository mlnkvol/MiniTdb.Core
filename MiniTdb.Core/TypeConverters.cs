using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace MiniTdb.Core;

public static class TypeConverters
{
    private static readonly Regex EmailRx = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

    public static bool TryConvert(Column col, object? input, out object? result)
    {
        try
        {
            switch (col.Type)
            {
                case DataType.Integer:
                    if (input is long l) { result = l; return true; }
                    if (input is int i) { result = (long)i; return true; }
                    result = Convert.ToInt64(input, CultureInfo.InvariantCulture); return true;

                case DataType.Real:
                    if (input is double d) { result = d; return true; }
                    if (input is float f) { result = (double)f; return true; }
                    result = Convert.ToDouble(input, CultureInfo.InvariantCulture); return true;

                case DataType.Char:
                    {
                        var s = Convert.ToString(input, CultureInfo.InvariantCulture) ?? string.Empty;
                        if (s.Length != 1) { result = null; return false; }
                        if (col.MaxLength.HasValue && s.Length > col.MaxLength.Value) { result = null; return false; }
                        result = s; return true;
                    }

                case DataType.String:
                    {
                        var s = Convert.ToString(input, CultureInfo.InvariantCulture) ?? string.Empty;
                        if (col.MaxLength.HasValue && s.Length > col.MaxLength.Value) { result = null; return false; }
                        result = s; return true;
                    }

                case DataType.Enum:
                    {
                        var s = (Convert.ToString(input, CultureInfo.InvariantCulture) ?? string.Empty).Trim();
                        if (col.AllowedValues is null || col.AllowedValues.Count == 0) { result = null; return false; }
                        var match = col.AllowedValues.FirstOrDefault(v => string.Equals(v, s, StringComparison.OrdinalIgnoreCase));
                        if (match is null) { result = null; return false; }
                        result = match; return true;
                    }

                case DataType.Email:
                    {
                        var s = (Convert.ToString(input, CultureInfo.InvariantCulture) ?? string.Empty).Trim();
                        if (!EmailRx.IsMatch(s)) { result = null; return false; }
                        result = s; return true;
                    }
            }

            result = null;
            return false;
        }
        catch
        {
            result = null;
            return false;
        }
    }
}
