using Gabriel_Sesme.clases1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gabriel_Sesme
{
    internal class Program
    {
        private static readonly clases1.SuperHeroe gestionUsuarios = new clases1.SuperHeroe();
        static void Main(string[] args)
        {
            BaseDatos.cargarDatosDesdeArchivoSuperHeroe();
            MostrarMenuPrincipal();
        }
        public static void MostrarMenuPrincipal()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Clear();
            Console.WriteLine("╔═══════════════════════════════════════════════════════╗  ");
            Console.WriteLine("║                  MENU PRINCIPAL                       ║  ");
            Console.WriteLine("╠═══════════════════════════════════════════════════════╣  ");
            Console.WriteLine("║  1.  REGISTRAR NUEVO BENEFICIARIO                     ║  ");//C
            Console.WriteLine("║  2.  LISTADO DE TODOS LOS SuperHeroe               ║  ");//RALL
            Console.WriteLine("║  3.  CONSULTAR DATOS DE UN SuperHeroe              ║  ");//R
            Console.WriteLine("║  4.  ACTUALIZAR DATOS DE UN SuperHeroe             ║  ");//U
            Console.WriteLine("║  5.  ELIMINAR DATOS DE UN SuperHeroe                ║  ");
            Console.WriteLine("=========================================================  ");
            Console.ResetColor();
            Console.WriteLine("\n");
            Console.Write("Seleccione una opción: ");
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    CreateBeneficiario();
                    break;
                case "2":
                    ReadAllBeneficiario();
                    break;
                case "3":
                    ReadBeneficiario();
                    break;
                case "4":
                    UpdateBeneficiario();
                    break;
                case "5":
                    DeleteBeneficiario();
                    break;
                default:
                    Console.WriteLine("Opción no válida. Por favor, intente de nuevo.");
                    Console.ReadKey();
                    MostrarMenuPrincipal();
                    break;

            }

        }

        private static void DeleteBeneficiario()
        {
            Console.Clear();
            Console.WriteLine("╔═══════════════════════════════════════════════════════╗  ");
            Console.WriteLine("║                  ELIMINAR SuperHeroe                   ║  ");
            Console.WriteLine("╠═══════════════════════════════════════════════════════╣  ");
            Console.WriteLine("║  Ingrese el código del SuperHeroe a eliminar:          ║  ");
            Console.WriteLine("╚═══════════════════════════════════════════════════════╝  ");
            Console.Write("Código del SuperHeroe: ");
            string codigo = Console.ReadLine();
            SuperHeroe superHeroe = BaseDatos.GetBeneficiariosXCodigo(codigo);
            if (superHeroe != null)
            {
                BaseDeDatos.BaseDatosSuperHeroe.Remove(superHeroe);
                BaseDeDatos.cargarDatosdeArchivoSuperHeroe();
                Console.WriteLine("Superhéroe eliminado exitosamente.");
            }
            else
            {
                Console.WriteLine("No se encontró un Superhéroe con ese código.");
            }



        }

        private static void UpdateBeneficiario()
        {
            Console.Clear();
            Console.WriteLine("╔═══════════════════════════════════════════════════════╗  ");
            Console.WriteLine("║                  ACTUALIZAR SuperHeroe                 ║  ");
            Console.WriteLine("╠═══════════════════════════════════════════════════════╣  ");
            Console.WriteLine("║  Ingrese el código del SuperHeroe a actualizar:        ║  ");
            Console.WriteLine("╚═══════════════════════════════════════════════════════╝  ");
            Console.Write("Código del SuperHeroe: ");
            string codigo = Console.ReadLine();
            SuperHeroe superHeroe = BaseDeDatos.GetBeneficiariosXCodigo(codigo);
            if (superHeroe != null)
            {
                Console.WriteLine("Ingrese los nuevos datos del SuperHeroe (deje en blanco para no cambiar):");
                Console.Write("Nivel de Poder (actual: " + superHeroe.getNivelPoder() + "): ");
                string nuevoNivelPoder = Console.ReadLine();
                if (!string.IsNullOrEmpty(nuevoNivelPoder))
                {
                    superHeroe.setNivelPoder(nuevoNivelPoder);
                }
                Console.Write("Afiliación a Equipo (actual: " + superHeroe.getAfiliacionEquipo() + "): ");
                string nuevaAfiliacionEquipo = Console.ReadLine();
                if (!string.IsNullOrEmpty(nuevaAfiliacionEquipo))
                {
                    superHeroe.setAfiliacionEquipo(nuevaAfiliacionEquipo);
                }
                Console.Write("Origen Étnico/Planetario (actual: " + superHeroe.getOrigenEtnicoPlanetario() + "): ");
                string nuevoOrigenEtnicoPlanetario = Console.ReadLine();
                if (!string.IsNullOrEmpty(nuevoOrigenEtnicoPlanetario))
                {
                    superHeroe.setOrigenEtnicoPlanetario(nuevoOrigenEtnicoPlanetario);
                }
                Console.Write("Habilidades Secundarias (actual: " + superHeroe.getHabilidadesSecundarias() + "): ");
                string nuevasHabilidadesSecundarias = Console.ReadLine();
                if (!string.IsNullOrEmpty(nuevasHabilidadesSecundarias))
                {
                    superHeroe.setHabilidadesSecundarias(nuevasHabilidadesSecundarias);
                }
                Console.Write("Tiene Identidad Secreta (actual: " + (superHeroe.getTieneIdentidadSecreta() ? "Sí" : "No") + ") (S/N): ");
                string respuestaIdentidadSecreta = Console.ReadLine().ToUpper();
                if (respuestaIdentidadSecreta == "S" || respuestaIdentidadSecreta == "SI")
                {
                    superHeroe.setTieneIdentidadSecreta(true);
                }
                else
                {
                    superHeroe.setTieneIdentidadSecreta(false);
                }
                Console.Write("Debilidad Principal (actual: " + superHeroe.getDebilidadPrincipal() + "): ");
                string nuevaDebilidadPrincipal = Console.ReadLine();
            }
        }

        private static void ReadBeneficiario()
        {
            Console.Clear();
            Console.WriteLine("╔═══════════════════════════════════════════════════════╗  ");
            Console.WriteLine("║                  CONSULTAR SuperHeroe                  ║  ");
            Console.WriteLine("╠═══════════════════════════════════════════════════════╣  ");
            
        }

        private static void ReadAllBeneficiario()
        {
            throw new NotImplementedException();
        }

        private static void CreateBeneficiario()
        {
            string nivelPoder;
            string afiliacionEquipo;
            string origenEtnicoPlanetario;
            string habilidadesSecundarias;
            Console.Clear();
            Console.WriteLine("╔═══════════════════════════════════════════════════════╗  ");
            Console.WriteLine("║                  REGISTRAR NUEVO SuperHeroe          ║  ");
            Console.WriteLine("╠═══════════════════════════════════════════════════════╣  ");
            Console.WriteLine("║  Ingrese el nivel de poder del SuperHeroe:            ║  ");
            Console.WriteLine("║  Ingrese la afiliación del SuperHeroe:                ║  ");
            Console.WriteLine("║  Ingrese el origen étnico o planetario del SuperHeroe:║  ");
            Console.WriteLine("║  Ingrese las habilidades secundarias del SuperHeroe:  ║  ");
            Console.WriteLine("║  Ingrese si el SuperHeroe tiene identidad secreta (S/N):║  ");
            Console.WriteLine("║  Ingrese la debilidad principal del SuperHeroe:       ║  ");
            Console.WriteLine("╚═══════════════════════════════════════════════════════╝  ");
            Console.WriteLine("Presione cualquier tecla para continuar...");
            Console.Write("Ingrese los nivel de poder del superheroe: ");
            nivelPoder = Console.ReadLine();
            Console.WriteLine();

            Console.Write("Ingrese la afiliacion de equipos del superHeroe: ");
            afiliacionEquipo = Console.ReadLine();
            Console.WriteLine();

            Console.Write("Ingrese el origen Etnico Planetario del SuperHeroe: ");
            origenEtnicoPlanetario = Console.ReadLine();
            Console.WriteLine();

            Console.Write("Ingrese las habilidades Secundarias del SuperHeroe: ");
            habilidadesSecundarias = Console.ReadLine();
            Console.WriteLine();

            Console.WriteLine("Ingrese si el SuperHeroe tiene identidad secreta (S/N): ");
            string respuesta = Console.ReadLine().ToUpper();
            bool tieneIdentidadSecreta = respuesta == "S" || respuesta == "SI";

            Console.WriteLine("Ingrese la debilidad principal del SuperHeroe: ");
            string debilidadPrincipal = Console.ReadLine();
            Console.WriteLine();

            SuperHeroe nuevoSuperHeroe = new SuperHeroe(nivelPoder, afiliacionEquipo, origenEtnicoPlanetario, habilidadesSecundarias, tieneIdentidadSecreta, debilidadPrincipal);
            Console.WriteLine("Superhéroe registrado exitosamente.");
            Console.WriteLine("Código del Superhéroe: " + nuevoSuperHeroe.getCodigo());
            Console.WriteLine();
            nuevoSuperHeroe.ImprimirSuperHeroe();
            BaseDeDatos.BaseDatosSuperHeroe.Add(nuevoSuperHeroe);
            BaseDeDatos.ArchivoSuperHeroe();
            Console.WriteLine("Presione cualquier tecla para continuar...");



        }
    }
}
