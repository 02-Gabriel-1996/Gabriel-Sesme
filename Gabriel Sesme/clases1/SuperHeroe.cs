using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriel_Sesme.clases1
{
    [Serializable]
    public class SuperHeroe
    {
        private int id;
        private string nivelPoder;
        private string afiliacionEquipo;
        private string origenEtnicoPlanetario;
        private string habilidadesSecundarias;
        private bool tieneIdentidadSecreta;
        private string debilidadPrincipal;
        private string codigo;

        public SuperHeroe(string nivelPoder1, int id, string nivelPoder, string afiliacionEquipo, string origenEtnicoPlanetario, string habilidadesSecundarias)
        {
            this.id = BaseDeDatos.BaseDatosSuperHeroe.Count() + 1;
            this.nivelPoder = nivelPoder;
            this.afiliacionEquipo = afiliacionEquipo;
            this.origenEtnicoPlanetario = origenEtnicoPlanetario;
            this.habilidadesSecundarias = habilidadesSecundarias;
            this.tieneIdentidadSecreta = false; // Por defecto, no tiene identidad secreta
            this.debilidadPrincipal = "Desconocida";
            

        }

        public SuperHeroe(string nivelPoder, string afiliacionEquipo, string origenEtnicoPlanetario, string habilidadesSecundarias, bool tieneIdentidadSecreta, string debilidadPrincipal)
        {
            this.nivelPoder = nivelPoder;
            this.afiliacionEquipo = afiliacionEquipo;
            this.origenEtnicoPlanetario = origenEtnicoPlanetario;
            this.habilidadesSecundarias = habilidadesSecundarias;
            this.tieneIdentidadSecreta = tieneIdentidadSecreta;
            this.debilidadPrincipal = debilidadPrincipal;
        }

        public int getId()
        {
            return id;
        }
        public string getNivelPoder()
        {
            return nivelPoder;
        }
        public string getAfiliacionEquipo()
        {
            return afiliacionEquipo;
        }
        public string getOrigenEtnicoPlanetario()
        {
            return origenEtnicoPlanetario;
        }
        public string getHabilidadesSecundarias()
        {
            return habilidadesSecundarias;
        }
        public bool getTieneIdentidadSecreta()
        {
            return tieneIdentidadSecreta;
        }
        public string getDebilidadPrincipal()
        {
            return debilidadPrincipal;
        }
        public void setNivelPoder(string nivelPoder)
        {
            this.nivelPoder = nivelPoder;
        }
        public void setAfiliacionEquipo(string afiliacionEquipo)
        {
            this.afiliacionEquipo = afiliacionEquipo;
        }
        public void setOrigenEtnicoPlanetario(string origenEtnicoPlanetario)
        {
            this.origenEtnicoPlanetario = origenEtnicoPlanetario;
        }
        public void setHabilidadesSecundarias(string habilidadesSecundarias)
        {
            this.habilidadesSecundarias = habilidadesSecundarias;
        }
        public void setTieneIdentidadSecreta(bool tieneIdentidadSecreta)
        {
            this.tieneIdentidadSecreta = tieneIdentidadSecreta;
        }
        public void setDebilidadPrincipal(string debilidadPrincipal)
        {
            this.debilidadPrincipal = debilidadPrincipal;
        }
        public string getCodigo()
        {
            return "SH" + id.ToString("D3"); // Genera un código único para el superhéroe
        }
        public void ImprimirSuperHeroe()
        {
            Console.WriteLine($"ID: {id}");
            Console.WriteLine($"Nivel de Poder: {nivelPoder}");
            Console.WriteLine($"Afiliación a Equipo: {afiliacionEquipo}");
            Console.WriteLine($"Origen Étnico/Planetario: {origenEtnicoPlanetario}");
            Console.WriteLine($"Habilidades Secundarias: {habilidadesSecundarias}");
            Console.WriteLine($"Tiene Identidad Secreta: {tieneIdentidadSecreta}");
            Console.WriteLine($"Debilidad Principal: {debilidadPrincipal}");
            Console.WriteLine($"Código: {getCodigo()}");
            Console.WriteLine("-------------------------------");
        }

        internal void AgregarSuperHeroe()
        {
            throw new NotImplementedException();
        }

        internal void BuscarSuperHeroePorCodigo()
        {
            throw new NotImplementedException();
        }
    }
}
