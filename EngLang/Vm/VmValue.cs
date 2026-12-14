namespace EngLang.Vm;

public class VmValue
{
    public enum VmValueType
    {
        Long,
        Rational,
        String
    }
    public VmValueType Type { get; }
    public object Value { get; }
    public long? Divisor { get; }
    public string? Metric { get; }

    public VmValue(long rawValue)
    {
        this.Value = rawValue;
        this.Type = VmValueType.Long;
    }

    public VmValue(string rawValue)
    {
        this.Value = rawValue;
        this.Type = VmValueType.String;
    }
    public VmValue(long rawValue, long divisor)
    {
        if (divisor == 0)
        {
            throw new DivideByZeroException("Divisor cannot be zero.");
        }
        this.Value = rawValue;
        this.Divisor = divisor;
        this.Type = VmValueType.Rational;
    }
    public VmValue(long rawValue, string metric)
    {
        this.Value = rawValue;
        this.Metric = metric;
        this.Type = VmValueType.Long;
    }
    public VmValue(long rawValue, long divisor, string metric)
    {
        this.Value = rawValue;
        this.Divisor = divisor;
        this.Metric = metric;
        this.Type = VmValueType.Rational;
    }

    public static VmValue operator +(VmValue a, VmValue b)
    {
        if (a.Metric != b.Metric)
        {
            throw new InvalidOperationException("Cannot perform operations on values with different metrics.");
        }
        if (a.Type == VmValueType.Long && b.Type == VmValueType.Long)
        {
            return new VmValue((long)a.Value + (long)b.Value);
        }
        if (a.Type == VmValueType.Rational && b.Type == VmValueType.Rational)
        {
            long numerator = (long)a.Value * b.Divisor!.Value + (long)b.Value * a.Divisor!.Value;
            long denominator = (long)a.Divisor * (long)b.Divisor;
            return new VmValue(numerator, denominator);
        }
        throw new InvalidOperationException("Addition is only supported for Long types.");
    }

    public static VmValue operator -(VmValue a, VmValue b)
    {
        if (a.Metric != b.Metric)
        {
            throw new InvalidOperationException("Cannot perform operations on values with different metrics.");
        }
        if (a.Type == VmValueType.Long && b.Type == VmValueType.Long)
        {
            return new VmValue((long)a.Value - (long)b.Value);
        }
        if (a.Type == VmValueType.Rational && b.Type == VmValueType.Rational)
        {
            long numerator = (long)a.Value * b.Divisor!.Value - (long)b.Value * a.Divisor!.Value;
            long denominator = (long)a.Divisor * (long)b.Divisor;
            return new VmValue(numerator, denominator);
        }
        throw new InvalidOperationException("Subtraction is only supported for Long types.");
    }

    public static VmValue operator *(VmValue a, VmValue b)
    {
        if (a.Metric != b.Metric)
        {
            throw new InvalidOperationException("Cannot perform operations on values with different metrics.");
        }
        if (a.Type == VmValueType.Long && b.Type == VmValueType.Long)
        {
            return new VmValue((long)a.Value * (long)b.Value);
        }
        if (a.Type == VmValueType.Rational && b.Type == VmValueType.Rational)
        {
            long numerator = (long)a.Value * (long)b.Value;
            long denominator = (long)a.Divisor! * (long)b.Divisor!;
            return new VmValue(numerator, denominator);
        }
        throw new InvalidOperationException("Multiplication is only supported for Long types.");
    }

    public static VmValue operator /(VmValue a, VmValue b)
    {
        if (a.Metric != b.Metric)
        {
            throw new InvalidOperationException("Cannot perform operations on values with different metrics.");
        }
        if (a.Type == VmValueType.Long && b.Type == VmValueType.Long)
        {
            if ((long)b.Value == 0)
            {
                throw new DivideByZeroException("Cannot divide by zero.");
            }
            return new VmValue((long)a.Value / (long)b.Value);
        }
        if (a.Type == VmValueType.Rational && b.Type == VmValueType.Rational)
        {
            long numerator = (long)a.Value * (long)b.Divisor!;
            long denominator = (long)a.Divisor! * (long)b.Value;
            if (denominator == 0)
            {
                throw new DivideByZeroException("Cannot divide by zero.");
            }
            return new VmValue(numerator, denominator);
        }
        throw new InvalidOperationException("Division is only supported for Long types.");
    }

    public static bool operator >(VmValue a, VmValue b)
    {
        if (a.Metric != b.Metric)
        {
            throw new InvalidOperationException("Cannot perform operations on values with different metrics.");
        }
        if (a.Type == VmValueType.Long && b.Type == VmValueType.Long)
        {
            return (long)a.Value > (long)b.Value;
        }
        if (a.Type == VmValueType.Rational && b.Type == VmValueType.Rational)
        {
            return (long)a.Value * (long)b.Divisor! > (long)b.Value * (long)a.Divisor!;
        }
        throw new InvalidOperationException("Comparison is only supported for Long types.");
    }
    public static bool operator <(VmValue a, VmValue b)
    {
        if (a.Metric != b.Metric)
        {
            throw new InvalidOperationException("Cannot perform operations on values with different metrics.");
        }
        if (a.Type == VmValueType.Long && b.Type == VmValueType.Long)
        {
            return (long)a.Value < (long)b.Value;
        }
        if (a.Type == VmValueType.Rational && b.Type == VmValueType.Rational)
        {
            return (long)a.Value * (long)b.Divisor! < (long)b.Value * (long)a.Divisor!;
        }
        throw new InvalidOperationException("Comparison is only supported for Long types.");
    }
    public static bool operator >=(VmValue a, VmValue b)
    {
        if (a.Metric != b.Metric)
        {
            throw new InvalidOperationException("Cannot perform operations on values with different metrics.");
        }
        if (a.Type == VmValueType.Long && b.Type == VmValueType.Long)
        {
            return (long)a.Value >= (long)b.Value;
        }
        if (a.Type == VmValueType.Rational && b.Type == VmValueType.Rational)
        {
            return (long)a.Value * (long)b.Divisor! >= (long)b.Value * (long)a.Divisor!;
        }
        throw new InvalidOperationException("Comparison is only supported for Long types.");
    }
    public static bool operator <=(VmValue a, VmValue b)
    {
        if (a.Metric != b.Metric)
        {
            throw new InvalidOperationException("Cannot perform operations on values with different metrics.");
        }
        if (a.Type == VmValueType.Long && b.Type == VmValueType.Long)
        {
            return (long)a.Value <= (long)b.Value;
        }
        if (a.Type == VmValueType.Rational && b.Type == VmValueType.Rational)
        {
            return (long)a.Value * (long)b.Divisor! <= (long)b.Value * (long)a.Divisor!;
        }
        throw new InvalidOperationException("Comparison is only supported for Long types.");
    }

    public static bool operator ==(VmValue? a, VmValue? b)
    {
        if (a is null && b is null) return true;
        if (a is null || b is null) return false;
        if (a.Metric != b.Metric) return false;
        if (a.Type == VmValueType.Long && b.Type == VmValueType.Long)
        {
            return (long)a.Value == (long)b.Value;
        }
        if (a.Type == VmValueType.Rational && b.Type == VmValueType.Rational)
        {
            return (long)a.Value * (long)b.Divisor! == (long)b.Value * (long)a.Divisor!;
        }
        throw new InvalidOperationException("Comparison is only supported for Long types.");
    }
    public static bool operator !=(VmValue? a, VmValue? b)
    {
        if (a is null && b is null) return false;
        if (a is null || b is null) return true;
        if (a.Metric != b.Metric) return true;
        if (a.Type == VmValueType.Long && b.Type == VmValueType.Long)
        {
            return (long)a.Value != (long)b.Value;
        }
        if (a.Type == VmValueType.Rational && b.Type == VmValueType.Rational)
        {
            return (long)a.Value * (long)b.Divisor! != (long)b.Value * (long)a.Divisor!;
        }
        throw new InvalidOperationException("Comparison is only supported for Long types.");
    }

    public static explicit operator long(VmValue b) => (long)b.Value;
    public static explicit operator string(VmValue b) => (string)b.Value;

    public override bool Equals(object obj)
    {
        if (ReferenceEquals(this, obj))
        {
            return true;
        }

        if (ReferenceEquals(obj, null))
        {
            return false;
        }

        return this == (VmValue)obj;
    }
}
