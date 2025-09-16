using System.Text;

var c = new Complex(2, 3);
Console.WriteLine(c.ToString());
var c2 = new Complex(imaginary: 3);
Console.WriteLine(c2);
var c3 = new Complex(imaginary: -3, real: 7);
Console.WriteLine(c3);
var c4 = new Complex() { Imaginary = 1 };
Console.WriteLine(c4);
var c5 = new Complex() { Imaginary = -1 };
Console.WriteLine(c5);
var c6 = new Complex();
Console.WriteLine(c6);
Complex c7 = new (-5);
Console.WriteLine(c7);

var c8 = c + c3;
Console.WriteLine(c8);
Console.WriteLine(c8["re"]);
Console.WriteLine(c8["im"]);
Console.WriteLine(c8["hello"]?.ToString() ?? "Неверный индекс");

class Complex
{
    private double _real;
    private double _imaginary;

    public double Real
    {
        get { return _real; }
        set { _real = value; }
    }
    public double Imaginary
    {
        get => _imaginary;
        set => _imaginary = value;
    }
   
    public double Abs => Math.Sqrt(_real*_real + _imaginary*_imaginary);

    public double? this[string part]
    {
        get
        {
            switch (part.ToLower())
            {
                case "r":
                case "re":
                case "real":
                    return Real;

                case "i":
                case "im":
                case "imaginary":
                    return Imaginary;
                default:
                    return null;

            }
        }
    }

    public Complex(double real = 0, double imaginary = 0)
    {
        Console.WriteLine("С параметрами:");
        _real = real;
        _imaginary = imaginary;
    }   
    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        if (_real != 0 || _imaginary == 0) {
            sb.Append(_real);
        }
        if (_imaginary != 0) {
            if (_imaginary > 0)
            {
                if(_real != 0)
                {
                    sb.Append('+');
                }
            }
            else
            {
                sb.Append("-");
            }

            if (_imaginary != 1 && _imaginary != -1)
            {
                sb.Append(Math.Abs(_imaginary));
            }
                sb.Append('i');
        }
        
        return sb.ToString();
    }
    public static Complex operator +(Complex a, Complex b) {
        return new Complex()
        {
            Real = a.Real + b.Real,
            Imaginary = a.Imaginary + b.Imaginary,
        };
    }
    public static Complex operator -(Complex a, Complex b)
    {
        return new Complex()
        {
            Real = a.Real - b.Real,
            Imaginary = a.Imaginary - b.Imaginary,
        };
    }

    public static Complex operator *(Complex a, Complex b) =>
        new Complex(
            a.Real * b.Real - a.Imaginary * b.Imaginary,
            a.Real * b.Imaginary + a.Imaginary * b.Real
        );

    public static Complex operator /(Complex a, Complex b)
    {
        var denominator = b.Real * b.Real + b.Imaginary * b.Imaginary;
        return new Complex(
            (a.Real * b.Real + a.Imaginary * b.Imaginary)/denominator,
            (a.Imaginary * b.Real - a.Real * b.Imaginary)/denominator
        );
    }
}

