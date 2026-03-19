using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text;

namespace Composite
{
    public class Directorio : Componente
    {
        private List<Componente> _hijos;
        public Directorio(String nombre) : base(nombre)
        {
            _hijos = new List<Componente>();
        }
        public override void AgregarHijo(Componente c)
        {
            _hijos.Add(c);
        }
        public override IList<Componente> ObtenerHijo()
        { 
            return _hijos.ToArray(); 
        }
        public override int ObtenerTamaño
        {
            get
            {
                int t = 0;
                foreach (var item in _hijos)
                {
                    t += item.ObtenerTamaño;
                }
                return t;
            }
        }
    }
}
