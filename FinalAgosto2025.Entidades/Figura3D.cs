using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalAgosto2025.Entidades
{
    public class Figura3D
    {
        private double _lado;
        private double _radio;
        private int _altura;
        public TipoFigura Tipo { get; set; }
        public Material Material { get; set; }
        
        public double Lado  
        {
            get => _lado;
            set
            {
                if (value <= 0)
                {
                        throw new ArgumentException("El lado debe ser mayor que cero.");
                }
                _lado = (int)value;
            }
        }
        public double Radio
        {
            get => _radio;
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("El radio debe ser mayor que cero.");
                }
                _radio = value;
            }
        }
        public double Altura
        {
            get => _altura;
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("La altura debe ser mayor que cero.");
                }
                _altura = (int)value;
            }
        }
        public Figura3D(TipoFigura tipo, Material material)
        {
            Tipo = tipo;
            Material = material;
            switch (tipo)
            {
                case TipoFigura.Cubo:
                    Lado = 1; 
                    break;
                case TipoFigura.Esfera:
                    Radio = 1;
                    break;
                case TipoFigura.Cilindro:
                    Radio = 1; 
                    Altura = 1; 
                    break;
                default:
                    throw new ArgumentException("Tipo de figura no soportado.");
            }
        }

        public Figura3D(TipoFigura tipo, Material material, double lado, double radio, double altura) : this(tipo, material)
        {
            Lado = lado;
            Radio = radio;
            Altura = altura;             
        }

        public Figura3D()
        {
        }

        public double CalcularVolumen()
        {
            switch (Tipo)
            {
                case TipoFigura.Cubo:
                    return Math.Pow(Lado, 3);
                case TipoFigura.Esfera:
                    return (4.0 / 3.0) * Math.PI * Math.Pow(Radio, 3);
                case TipoFigura.Cilindro:
                    return Math.PI * Math.Pow(Radio, 2) * Altura;
                default:
                    throw new InvalidOperationException("Tipo de figura no soportado para el cálculo del volumen.");
            }
        }
        public double CalcularSuperficial()
        {
            switch (Tipo)
            {
                case TipoFigura.Cubo:
                    return 6 * Math.Pow(Lado, 2);
                case TipoFigura.Esfera:
                    return 4 * Math.PI * Math.Pow(Radio, 2);
                case TipoFigura.Cilindro:
                    return 2 * Math.PI * Radio * (Radio + Altura);
                default:
                    throw new InvalidOperationException("Tipo de figura no soportado para el cálculo de la superficie.");
            }
        }
        public string InformarDatos()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Tipo de figura: {Tipo}");
            sb.AppendLine($"Material: {Material}");
            sb.AppendLine($"Lado: {Lado}");
            sb.AppendLine($"Radio: {Radio}");
            sb.AppendLine($"Altura: {Altura}");
            sb.AppendLine($"Volumen: {CalcularVolumen()}");
            sb.AppendLine($"Superficie: {CalcularSuperficial()}");
            return sb.ToString();
        }
    }
}
