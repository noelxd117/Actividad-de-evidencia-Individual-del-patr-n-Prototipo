using Prototype;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Prototype
{
    public abstract class ExamenPrototype
    {
        protected string _docente;
        protected string _modalidad;

        public string Docente { set => _docente = value; }
        public string Modalidad { set => _modalidad = value; }

        public abstract ExamenPrototype Clone();
        public abstract string VerExamen();
    }

    public class PrologPrototype : ExamenPrototype
    {
        public override ExamenPrototype Clone()
        {
            return (PrologPrototype)this.MemberwiseClone();
        }

        public override string VerExamen()
        {
            return $"Prolog {_modalidad} Docente {_docente}";
        }
    }

    public class AlgebraPrototype : ExamenPrototype
    {
        public override ExamenPrototype Clone()
        {
            return (AlgebraPrototype)this.MemberwiseClone();
        }

        public override string VerExamen()
        {
            return $"Algebra {_modalidad} Docente {_docente}";
        }
    }

    public class ProgwebPrototype : ExamenPrototype
    {
        public override ExamenPrototype Clone()
        {
            return (ProgwebPrototype)this.MemberwiseClone();
        }

        public override string VerExamen()
        {
            return $"Progweb {_modalidad} Docente {_docente}";
        }
    }

    public class RedesPrototype : ExamenPrototype
    {
        public override ExamenPrototype Clone()
        {
            return (RedesPrototype)this.MemberwiseClone();
        }

        public override string VerExamen()
        {
            return $"Redes {_modalidad} Docente {_docente}";
        }
    }

    public class InvestigacionPrototype : ExamenPrototype
    {
        public override ExamenPrototype Clone()
        {
            return (InvestigacionPrototype)this.MemberwiseClone();
        }

        public override string VerExamen()
        {
            return $"Investigacion {_modalidad} Docente {_docente}";
        }
    }

    public class BaseDatosPrototype : ExamenPrototype
    {
        public override ExamenPrototype Clone()
        {
            return (BaseDatosPrototype)this.MemberwiseClone();
        }

        public override string VerExamen()
        {
            return $"BaseDatos {_modalidad} Docente {_docente}";
        }
    }

    public class GestionSoftwarePrototype : ExamenPrototype
    {
        public override ExamenPrototype Clone()
        {
            return (GestionSoftwarePrototype)this.MemberwiseClone();
        }

        public override string VerExamen()
        {
            return $"GestionSoftware {_modalidad} Docente {_docente}";
        }
    }

    public class IAPrototype : ExamenPrototype
    {
        public override ExamenPrototype Clone()
        {
            return (IAPrototype)this.MemberwiseClone();
        }

        public override string VerExamen()
        {
            return $"IA {_modalidad} Docente {_docente}";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            ExamenPrototype prototipoProlog = new PrologPrototype();
            ExamenPrototype prototipoAlgebra = new AlgebraPrototype();
            ExamenPrototype prototipoProgweb = new ProgwebPrototype();
            ExamenPrototype prototipoRedes = new RedesPrototype();
            ExamenPrototype prototipoInvestigacion = new InvestigacionPrototype();
            ExamenPrototype prototipoBaseDatos = new BaseDatosPrototype();
            ExamenPrototype prototipoGestionSoftware = new GestionSoftwarePrototype();
            ExamenPrototype prototipoIA = new IAPrototype();


            ExamenPrototype PrologClase = prototipoProlog.Clone();
            PrologClase.Modalidad = "Presencial";
            PrologClase.Docente = "Juan Meza";
            Console.WriteLine(PrologClase.VerExamen());


            ExamenPrototype AlgebraClase = prototipoAlgebra.Clone();
            AlgebraClase.Modalidad = "Semi-presencial";
            AlgebraClase.Docente = "Arturo Sanchez";
            Console.WriteLine(AlgebraClase.VerExamen());


            ExamenPrototype ProgwebClase = prototipoProgweb.Clone();
            ProgwebClase.Modalidad = "En linea";
            ProgwebClase.Docente = "Pedro Aguiniga";
            Console.WriteLine(ProgwebClase.VerExamen());

            ExamenPrototype ProgwebClaseB = prototipoProgweb.Clone();
            ProgwebClaseB.Modalidad = "Presencial";
            ProgwebClaseB.Docente = "Carmen Reyes";
            Console.WriteLine(ProgwebClaseB.VerExamen());


            // CORREGIDO: ahora usa prototipoRedes
            ExamenPrototype RedesClase = prototipoRedes.Clone();
            RedesClase.Modalidad = "Semi-presencial";
            RedesClase.Docente = "Mariela Sanchez";
            Console.WriteLine(RedesClase.VerExamen());

            ExamenPrototype RedesClaseB = prototipoRedes.Clone();
            RedesClaseB.Modalidad = "Presencial";
            RedesClaseB.Docente = "Edwin Leal";
            Console.WriteLine(RedesClaseB.VerExamen());


            ExamenPrototype InvestigacionClase = prototipoInvestigacion.Clone();
            InvestigacionClase.Modalidad = "En linea";
            InvestigacionClase.Docente = "Miguel Moreno";
            Console.WriteLine(InvestigacionClase.VerExamen());

            ExamenPrototype InvestigacionClaseB = prototipoInvestigacion.Clone();
            InvestigacionClaseB.Modalidad = "Presencial";
            InvestigacionClaseB.Docente = "Angel Velazco";
            Console.WriteLine(InvestigacionClaseB.VerExamen());


            // AGREGADO: BaseDatos
            ExamenPrototype BaseDatosClase = prototipoBaseDatos.Clone();
            BaseDatosClase.Modalidad = "Presencial";
            BaseDatosClase.Docente = "Luis Torres";
            Console.WriteLine(BaseDatosClase.VerExamen());


            // AGREGADO: GestionSoftware
            ExamenPrototype GestionSoftwareClase = prototipoGestionSoftware.Clone();
            GestionSoftwareClase.Modalidad = "En linea";
            GestionSoftwareClase.Docente = "Ana Lopez";
            Console.WriteLine(GestionSoftwareClase.VerExamen());


            ExamenPrototype IAClase = prototipoIA.Clone();
            IAClase.Modalidad = "Presencial";
            IAClase.Docente = "Angel Velazco";
            Console.WriteLine(IAClase.VerExamen());


            Console.ReadKey();
        }
    }
}