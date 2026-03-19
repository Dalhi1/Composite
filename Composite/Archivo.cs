using System;
using System.Collections.Generic;
using System.Text;

namespace Composite
{
    public class Archivo : Componente
    {
        int _tamaño;
        public Archivo(String nombre, int tamaño) : base(nombre)
        {
            _tamaño = tamaño;
        }
        public int Tamaño { get { return _tamaño; } }
        public override void AgregarHijo(Componente c)
        {
        }
        public override IList<Componente> ObtenerHijo()
        {
            return null;
        }
        public override int ObtenerTamaño
        {
            get { return _tamaño; }
        }
    }
}
