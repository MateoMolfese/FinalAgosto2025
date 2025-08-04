using FinalAgosto2025.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinalAgosto2025.Datos
{
    public class RepositorioFiguras
    {
        private List<Figura3D>  listaFiguras;
        private string nombreArchivo = "Figuras.txt";
        private string rutaProyecto = Environment.CurrentDirectory;
        private string? rutaCompletaArchivo;
        public RepositorioFiguras()
        {
            listaFiguras = new List<Figura3D>();
            rutaCompletaArchivo= System.IO.Path.Combine(rutaProyecto, nombreArchivo);
            LeerArchivo(rutaCompletaArchivo);
        }
        public int ObtenerCantidad(out int cantidad)
        {
            cantidad = listaFiguras.Count;
            return cantidad; 
        }
        public bool Existe(Figura3D figura)
        {
            if (figura == null)
            {
                throw new ArgumentNullException(nameof(figura), "La figura no puede ser nula.");
            }
            return listaFiguras.Any(f => f.Tipo == figura.Tipo && f.Material == figura.Material);
        }
        public bool Agregar(Figura3D figura)
        { 
            if (figura == null)
            {
                throw new ArgumentNullException(nameof(figura), "La figura no puede ser nula.");
            }
            if (listaFiguras.Any(f => f.Tipo == figura.Tipo && f.Material == figura.Material))
            {
                return false;
            }
            listaFiguras.Add(figura);
            return true;
        }
        public List <Figura3D> ObtenerLista()
        {
            return listaFiguras; 
        }
        public void LeerArchivo(string rutaArchivo)
        {
            if (string.IsNullOrWhiteSpace(rutaArchivo))
            {
                throw new ArgumentException("La ruta del archivo no puede ser nula o vacía.", nameof(rutaArchivo));
            }
        }

        public void Borrar(Figura3D figura)
        {
            listaFiguras.Remove(figura);
        }

        public void GuardarDatos()
        {
            using (var escritor = new StreamWriter(rutaCompletaArchivo!))
            {
                foreach (var figura in listaFiguras)
                {
                    string linea = construirLinea(figura);
                    escritor.WriteLine(linea);

                }
            }
        }

        private string construirLinea(Figura3D figura)
        {
            return $"{figura.Tipo},{figura.Material},{figura.Lado},{figura.Radio},{figura.Altura}";
        }
    }
}
