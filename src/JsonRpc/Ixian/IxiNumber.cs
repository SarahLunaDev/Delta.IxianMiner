

namespace Delta.JsonRpc.Ixian
{

    using System.Numerics;
    using System.Text.Json.Serialization;


    [JsonConverter(typeof(IxiNumberConverter))]
    public class IxiNumber : IComparable<IxiNumber>
    {
        
        private static BigInteger Divisor = 100000000;

        private static Int32 Decimals = 8;

        public BigInteger Amount { get; set; } = BigInteger.Zero;

        public static readonly IxiNumber Zero = 0;

        public IxiNumber()
        {
            this.Amount = BigInteger.Zero;
        }

        public IxiNumber(IxiNumber src)
        {
            this.Amount = new BigInteger(src.Amount.ToByteArray());
        }

        public IxiNumber(BigInteger big_integer)
        {
            this.Amount = big_integer;
        }

        public IxiNumber(Byte[] bytes)
        {
            if (bytes.Length == 0)
            {
                throw new ArgumentException("Byte array cannot be empty.");
            }
            this.Amount = new BigInteger(bytes);
        }

        public IxiNumber(UInt64 number)
        {
            this.Amount = BigInteger.Multiply(number, IxiNumber.Divisor);
        }

        public IxiNumber(Int64 number)
        {
            this.Amount = BigInteger.Multiply(number, IxiNumber.Divisor);
        }

        public IxiNumber(Int32 number)
        {
            this.Amount = BigInteger.Multiply(number, IxiNumber.Divisor);
        }

        public IxiNumber(String str)
        {
            if (String.IsNullOrWhiteSpace(str))
                throw new ArgumentNullException(nameof(str));

            str = str.Trim();

            Boolean isNegative = str.StartsWith("-");
            if (isNegative)
                str = str.Substring(1);

            String[] parts = str.Split('.');
            String intPart = parts[0];
            String fracPart = (parts.Length > 1 ? parts[1] : "");

            if (fracPart.Length > 8)
                fracPart = fracPart.Substring(0, 8);
            else if (fracPart.Length < 8)
                fracPart = fracPart.PadRight(8, '0');

            String raw = intPart + fracPart;
            if (String.IsNullOrEmpty(raw))
                raw = "0";

            this.Amount = BigInteger.Parse(raw);
            if (isNegative)
                this.Amount = -this.Amount;
        }

        public Byte[] GetBytes()
        {
            return this.Amount.ToByteArray();
        }


        public static IxiNumber Add(IxiNumber num1, IxiNumber num2)
        {
            return new IxiNumber(BigInteger.Add(num1.Amount, num2.Amount));
        }

        public static IxiNumber Subtract(IxiNumber num1, IxiNumber num2)
        {
            return new IxiNumber(BigInteger.Subtract(num1.Amount, num2.Amount));
        }

        public static IxiNumber Multiply(IxiNumber num1, IxiNumber num2)
        {
            return new IxiNumber(BigInteger.Divide(BigInteger.Multiply(num1.Amount, num2.Amount), IxiNumber.Divisor));
        }

        public static IxiNumber Divide(IxiNumber num1, IxiNumber num2)
        {
            return new IxiNumber(BigInteger.Divide(BigInteger.Multiply(num1.Amount, IxiNumber.Divisor), num2.Amount));
        }

        public static implicit operator IxiNumber(String value)
        {
            return new IxiNumber(value);
        }

        public static implicit operator IxiNumber(UInt64 value)
        {
            return new IxiNumber(value);
        }

        public static implicit operator IxiNumber(Int64 value)
        {
            return new IxiNumber(value);
        }

        public static implicit operator IxiNumber(Int32 value)
        {
            return new IxiNumber(value);
        }

        public static Boolean operator ==(IxiNumber? a, IxiNumber? b)
        {
            if (a is null && b is null)
            {
                return true;
            }

            if (a is null || b is null)
            {
                return false;
            }

            Boolean status = false;
            if (BigInteger.Compare(a.Amount, b.Amount) == 0)
            {
                status = true;
            }
            return status;
        }

        public static Boolean operator !=(IxiNumber? a, IxiNumber? b)
        {
            return !(a == b);
        }
        public static Boolean operator >(IxiNumber a, IxiNumber b)
        {
            Boolean status = false;
            if (BigInteger.Compare(a.Amount, b.Amount) > 0)
            {
                status = true;
            }
            return status;
        }

        public static Boolean operator >=(IxiNumber a, IxiNumber b)
        {
            Boolean status = false;
            if (BigInteger.Compare(a.Amount, b.Amount) >= 0)
            {
                status = true;
            }
            return status;
        }

        public static Boolean operator <(IxiNumber a, IxiNumber b)
        {
            Boolean status = false;
            if (BigInteger.Compare(a.Amount, b.Amount) < 0)
            {
                status = true;
            }
            return status;
        }

        public static Boolean operator <=(IxiNumber a, IxiNumber b)
        {
            Boolean status = false;
            if (BigInteger.Compare(a.Amount, b.Amount) <= 0)
            {
                status = true;
            }
            return status;
        }

        public static IxiNumber operator +(IxiNumber a, IxiNumber b)
        {
            return IxiNumber.Add(a, b);
        }

        public static IxiNumber operator -(IxiNumber a, IxiNumber b)
        {
            return IxiNumber.Subtract(a, b);
        }


        public static IxiNumber operator *(IxiNumber a, IxiNumber b)
        {
            return IxiNumber.Multiply(a, b);
        }

        public static IxiNumber operator /(IxiNumber a, IxiNumber b)
        {
            return IxiNumber.Divide(a, b);
        }

        Int32 IComparable<IxiNumber>.CompareTo(IxiNumber? other)
        {
            if (other is null)
            {
                return 1;
            }
            return this.Amount.CompareTo(other.Amount);
        }

        // Returns a formatted string containing decimals
        public override String ToString()
        {
            try
            {
                BigInteger p2;
                BigInteger p1 = BigInteger.DivRem(this.Amount, IxiNumber.Divisor, out p2);

                Boolean isNegative = this.Amount < 0;
                if (isNegative)
                {
                    p1 = BigInteger.Abs(p1);
                    p2 = BigInteger.Abs(p2);
                }

                String secondPart = p2.ToString().PadLeft(IxiNumber.Decimals, '0');

                String result = $"{p1}.{secondPart}";
                return isNegative ? "-" + result : result;
            }
            catch
            {
                return "ERR";
            }
        }

        public override Boolean Equals(Object? obj)
        {
            if (obj is IxiNumber)
            {
                return this == (IxiNumber)obj;
            }
            if (obj is Int64)
            {
                return this == (Int64)obj;
            }
            return false;
        }

        public override Int32 GetHashCode()
        {
            return this.Amount.GetHashCode();
        }

    }

}