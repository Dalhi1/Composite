using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading.Tasks;

namespace Composite
{
    public abstract class Componente
    {
        string _nombre;
        public Componente(string nombre)
        {
            _nombre = nombre;
        }
        public string Nombre
        {
            get { return _nombre; }
        }
        public abstract void AgregarHijo(Componente c); 
        public abstract IList<Componente> ObtenerHijo ();
        public abstract int ObtenerTamaño { get; }    
    }
}
