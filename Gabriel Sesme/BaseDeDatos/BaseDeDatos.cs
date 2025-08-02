using Gabriel_Sesme.clases1;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;

namespace Gabriel_Sesme.BaseDeDatos
{
    public class BaseDeDatos
    {
        public static List<SuperHeroe> BaseDatosSuperHeroe = new List<SuperHeroe>();
        private static string nombreBaseDatosSuperHeroe = "SuperHeroe.dat";

        private static object archivoExistente;

        public static void ArchivoSuperHeroe()
        {
            using (FileStream nuevoArchivo = new FileStream(nombreBaseDatosSuperHeroe, FileMode.Create))
            {
                BinaryFormatter bf = new BinaryFormatter();
                bf.Serialize(nuevoArchivo, BaseDatosSuperHeroe);
            }
        }

        public static void cargarDatosDesdeArchivoSuperHeroes()
        {
            if (File.Exists(nombreBaseDatosSuperHeroe))
            {
                using (FileStream abrirArchivo = new FileStream(nombreBaseDatosSuperHeroe, FileMode.Open)) //
                {
                    BinaryFormatter bf = new BinaryFormatter();
                    FileStream archivoExistente = new FileStream(nombreBaseDatosSuperHeroe, FileMode.Open);
                    BaseDatosSuperHeroe = (List<SuperHeroe>)bf.Deserialize(abrirArchivo); //archivoExistente

                    archivoExistente.Close();
                }
            }
        }
        public static SuperHeroe GetBeneficiariosXCodigo(string codigo)
        {
            foreach (var item in BaseDatosSuperHeroe)
            {
                if (item.getCodigo() == codigo)
                {
                    return item;
                }
            }
            return null;
        }
        public static void MostrarSuperHeroe()
        {
            if (SuperHeroe.Count == 0)
            {
                Console.WriteLine("No hay superhéroes registrados.");
                return;
            }

            Console.WriteLine("Lista de superhéroes:");
            foreach (var superHeroe in SuperHeroe)
            {
                Console.WriteLine($"Código: {superHeroe.Codigo}, Nombre: {superHeroe.Nombre}");
            }
        }
        public static void ArchivoSuperHeroe()
        {
            // Implementación para guardar datos en un archivo  
            Console.WriteLine("Datos de superhéroes guardados en el archivo.");
        }
    }
}
