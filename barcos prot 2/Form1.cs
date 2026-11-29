using System.Text;

namespace barcos_prot_2
{
    public partial class Form1 : Form
    {
        ColaCamiones colaCamiones = new ColaCamiones();

        Barco barco = new Barco();

        public Form1()
        {
            InitializeComponent();
        }

        private void MostrarContenedores_Click(object sender, EventArgs e)
        {
            FalsaPantalla.Clear();
            FalsaPantalla.Text = barco.MostrarContenedores();
        }

        private void MostrarContenedoresPeso_Click(object sender, EventArgs e)
        {
            FalsaPantalla.Clear();
            FalsaPantalla.Text = barco.MostrarContenedoresPeso();
        }

        private void ActivarContenedoresSeguridad_Click(object sender, EventArgs e)
        {
            FalsaPantalla.Clear();
            barco.ActivarContenedoresSeguridad();
            FalsaPantalla.Text = "Contenedores de seguridad activados en el barco.";
        }

        private void ActivarContenedoresTemperatura_Click(object sender, EventArgs e)
        {
            FalsaPantalla.Clear();
            barco.ActivarContenedoresTemperatura();
            FalsaPantalla.Text = "Contenedores de temperatura activados en el barco.";
        }

        private void MostrarContenedoresOrdenados_Click(object sender, EventArgs e)
        {
            FalsaPantalla.Clear();
            FalsaPantalla.Text = barco.MostrarContenedoresOrdenados();
        }

        private void MostrarColaDeCamiones_Click(object sender, EventArgs e)
        {
            FalsaPantalla.Clear();
            FalsaPantalla.Text = colaCamiones.MostrarColaDeCamiones();
        }

        private void MostrarPilaContenedoresConMaximoPeso_Click(object sender, EventArgs e)
        {
            FalsaPantalla.Clear();
            FalsaPantalla.Text = barco.MostrarPilaContenedoresConMaximoPeso();
        }

        private void DescargarContenedoresConMaximoPesoPila_Click(object sender, EventArgs e)
        {
            FalsaPantalla.Clear();
            barco.DescargarContenedoresConMaximoPesoPila(colaCamiones);
            FalsaPantalla.Text = "Contenedores descargados con éxito.";
        }

        private void MostrarContenedoresDeLaColaDeCamionesConPeso_Click(object sender, EventArgs e)
        {
            FalsaPantalla.Clear();
            FalsaPantalla.Text = colaCamiones.MostrarContenedoresDeLaColaDeCamionesConPeso();
        }

        private void QuitarCamionDeLaCola_Click(object sender, EventArgs e)
        {
            FalsaPantalla.Clear();
            colaCamiones.QuitarCamionDeLaCola();
            FalsaPantalla.Text = "Camión retirado de la cola de camiones.";
        }

        private void Salir_Click(object sender, EventArgs e)
        {
            this.Close(); // Cerrar la aplicación
        }


        private void FalsaPantalla_TextChanged(object sender, EventArgs e)
        {

        }

        class ComparadorCamiones : IComparer<ColaCamiones>
        {
            public int Compare(ColaCamiones x, ColaCamiones y)
            {
                // Implementación de la comparación para IComparer
                return x.ObtenerPesoTotal().CompareTo(y.ObtenerPesoTotal());

            }
        }


        class ComparadorPilasContenedores : IComparer<PilaContenedores>
        {
            public int Compare(PilaContenedores x, PilaContenedores y)
            {
                // Implementación de la comparación para IComparer
                //return x.ObtenerPesoTotal().CompareTo(y.ObtenerPesoTotal());
                return x.pesoPila.CompareTo(y.pesoPila);

            }
        }



        class Barco
        {
            private PilaContenedores[] pilasContenedores;

            public Barco()
            {
                pilasContenedores = new PilaContenedores[5];

                for (int i = 0; i < 5; i++)
                {
                    pilasContenedores[i] = new PilaContenedores(("A" + i.ToString()));
                }

                pilasContenedores[0].Push(new ContenedorNormal(100));
                pilasContenedores[0].Push(new ContenedorNormal(130));

                pilasContenedores[1].Push(new ContenedorRefrigerado(200));

                pilasContenedores[2].Push(new ContenedorRefrigerado(50));
                pilasContenedores[2].Push(new ContenedorSeguridad(100));
                pilasContenedores[2].Push(new ContenedorNormal(400));

                pilasContenedores[3].Push(new ContenedorSeguridad(100));
                pilasContenedores[4].Push(new ContenedorSeguridad(100));


            }
            public string MostrarContenedoresOrdenados()
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Contenedores en el barco:");

                var pilasOrdenadas = pilasContenedores.OrderBy(pila => pila, new ComparadorPilasContenedores());

                foreach (var pila in pilasOrdenadas)
                {
                    sb.AppendLine($"Pila {pila.nombre}: Peso Pila: {pila.pesoPila}");
                    foreach (var contenedor in pila.ObtenerContenedores())
                    {
                        sb.AppendLine(contenedor.ToString());
                    }
                }

                return sb.ToString();
            }

            public string MostrarContenedores()
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Contenedores en el barco:");

                for (int i = 0; i < 5; i++)
                {
                    sb.AppendLine($"Pila {pilasContenedores[i].nombre}: Peso Pila: {pilasContenedores[i].pesoPila}");
                    pilasContenedores[i].MostrarContenedores();
                }

                return sb.ToString();
            }

            public void ActivarContenedoresSeguridad()
            {
                Console.WriteLine("Contenedores en el barco:");

                for (int i = 0; i < 5; i++)
                {
                    pilasContenedores[i].ActivarContenedoresSeguridad();
                }
            }

            public void ActivarContenedoresTemperatura()
            {
                Console.WriteLine("Contenedores en el barco:");

                for (int i = 0; i < 5; i++)
                {
                    pilasContenedores[i].ActivarContenedoresTemperatura();
                }
            }
            public string MostrarContenedoresPeso()
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Contenedores en el barco:");

                for (int i = 0; i < 5; i++)
                {
                    sb.AppendLine($"Pila {pilasContenedores[i].nombre}   Peso Pila: {pilasContenedores[i].pesoPila} ");
                }

                return sb.ToString();
            }

            public string MostrarPilaContenedoresConMaximoPeso()
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Pila de Contenedores con Peso Máximo:");

                PilaContenedores pilaMaxima = pilasContenedores.OrderByDescending(pila => pila.ObtenerPesoTotal()).FirstOrDefault();

                if (pilaMaxima != null)
                {
                    sb.AppendLine($"   Pila: {pilaMaxima.nombre}     Peso:  {pilaMaxima.ObtenerPesoTotal()}:");
                    foreach (var contenedor in pilaMaxima.ObtenerContenedores())
                    {
                        sb.AppendLine(contenedor.ToString());
                    }
                }
                else
                {
                    sb.AppendLine("No hay pilas de contenedores en el barco.");
                }

                return sb.ToString();
            }

            public void DescargarContenedoresConMaximoPesoPila(ColaCamiones colaCamiones)
            {


                PilaContenedores pilaMaxima = pilasContenedores.OrderByDescending(pila => pila.ObtenerPesoTotal()).FirstOrDefault();

                if (pilaMaxima != null)
                {
                    int posicion = Array.FindIndex(pilasContenedores, contenedores => contenedores.nombre == pilaMaxima.nombre);

                    Contenedor contenedor = pilasContenedores[posicion].Pop();

                    Camion primerCamion = colaCamiones.primerCamion();

                    if (primerCamion.estaCamionLleno() == true)
                    {
                        colaCamiones.QuitarCamionDeLaCola();
                        primerCamion = colaCamiones.primerCamion();
                    }

                    primerCamion.AgregarContenedor(contenedor);
                }
                else
                {
                    Console.WriteLine("No hay pilas de contenedores en el barco.");
                }
            }
        }

        class ColaCamiones
        {
            private Queue<Camion> camiones;
            public string nombre { get; set; }


            public ColaCamiones()
            {

                camiones = new Queue<Camion>();
                camiones.Enqueue(new Camion("Camion 1"));
                camiones.Enqueue(new Camion("Camion 2"));
                camiones.Enqueue(new Camion("Camion 3"));
                camiones.Enqueue(new Camion("Camion 4"));

                Camion camion5 = new Camion("Camion 5");
                camion5.AgregarContenedor(new ContenedorNormal(100));
                camiones.Enqueue(camion5);

                Camion camion6 = new Camion("Camion 6");
                camion6.AgregarContenedor(new ContenedorRefrigerado(150));
                camiones.Enqueue(camion6);
            }

            public Camion primerCamion()
            {


                return camiones.Peek();
            }



            public int ObtenerPesoTotal()
            {
                return camiones.Sum(contenedor => contenedor.ObtenerPeso());
            }

            public string MostrarColaDeCamiones()
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Cola de Camiones:");

                foreach (var camion in camiones)
                {
                    sb.AppendLine($"Camion {camion.nombre}:");
                }

                return sb.ToString();
            }

            public void MostrarContenedoresDeLaColaDeCamiones()
            {
                foreach (var camion in camiones)
                {
                    Console.WriteLine($"Camion {camion.nombre}");
                    camion.MostrarContenedores();
                }
            }

            public string MostrarContenedoresDeLaColaDeCamionesConPeso()
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("Cola de Camiones:");

                foreach (var camion in camiones)
                {
                    sb.AppendLine($" {camion.nombre} Peso Contenedores :{camion.ObtenerPeso()}");
                    camion.MostrarContenedores();
                }

                return sb.ToString();
            }

            public void QuitarCamionDeLaCola()
            {
                if (camiones.Count > 0)
                {
                    Camion camionQuitado = camiones.Dequeue();
                    Console.WriteLine($"Se quitó el Camion {camionQuitado.nombre} de la cola.");
                }
                else
                {
                    Console.WriteLine("La cola de camiones está vacía. No se puede quitar ningún camión.");
                }
            }

        }

        class PilaContenedores
        {
            private Stack<Contenedor> contenedores;
            public string nombre { get; set; }
            public int pesoPila { get; set; }
            public List<Contenedor> ObtenerContenedores()
            {
                return contenedores.ToList(); // Devuelve una copia de la lista para evitar modificaciones externas
            }

            public PilaContenedores(string nombre)
            {
                this.nombre = nombre;
                this.contenedores = new Stack<Contenedor>();
                this.pesoPila = 0;
            }
            public void Push(Contenedor contenedor)
            {
                pesoPila = pesoPila + contenedor.Peso;
                contenedores.Push(contenedor);
            }
            public Contenedor Pop()
            {
                Contenedor tmpContenedor = contenedores.Pop();

                pesoPila = pesoPila - tmpContenedor.Peso;
                return tmpContenedor;
            }
            public bool IsEmpty()
            {
                pesoPila = 0;
                return contenedores.Count == 0;
            }
            public void MostrarContenedores()
            {
                foreach (var contenedor in contenedores)
                    Console.WriteLine(contenedor + $"Peso: {contenedor.Peso}");
            }
            public void ActivarContenedoresSeguridad()
            {
                foreach (var contenedor in contenedores)
                    if (contenedor is ContenedorSeguridad)
                        ((ContenedorSeguridad)contenedor).Alarma = true;
            }
            public void ActivarContenedoresTemperatura()
            {
                foreach (var contenedor in contenedores)
                    if (contenedor is ContenedorRefrigerado)
                        ((ContenedorRefrigerado)contenedor).Temperatura = 7;
            }
            public void Contenedores()
            {
                foreach (var contenedor in contenedores)
                    Console.WriteLine(contenedor + $"Peso: {contenedor.Peso}");
            }
            public void MostrarContenedoresPeso()
            {
                foreach (var contenedor in contenedores)
                {
                    Console.WriteLine(contenedor);
                }
            }

            public int ObtenerPesoTotal()
            {
                return contenedores.Sum(contenedor => contenedor.Peso);
            }
        }

        abstract class Contenedor
        {
            public int Peso { get; set; }
            public Contenedor(int peso)
            {
                Peso = peso;
            }
            public override string ToString()
            {
                return $"     Tipo: {GetType().Name} ";
            }
        }
        class ContenedorNormal : Contenedor
        {
            public ContenedorNormal(int peso) : base(peso)
            {
            }
            public override string ToString()
            {
                return base.ToString();
            }
        }
        class ContenedorSeguridad : Contenedor
        {
            public bool Alarma { get; set; }
            public ContenedorSeguridad(int peso) : base(peso)
            {
                Alarma = false;
            }
            public override string ToString()
            {
                return base.ToString() + $" Alarma : {Alarma} ";
            }
        }

        class ContenedorRefrigerado : Contenedor
        {
            public int Temperatura { get; set; }
            public ContenedorRefrigerado(int peso) : base(peso)
            {
                Temperatura = 0;
            }

            public override string ToString()
            {
                return base.ToString() + $" Temperatura : {Temperatura} ";
            }
        }

        class Camion
        {
            private List<Contenedor> contenedores;
            private const int CapacidadMaxima = 2;

            public string nombre { get; set; }

            public Camion(string nombre)
            {
                contenedores = new List<Contenedor>();
                this.nombre = nombre;
            }


            public bool estaCamionLleno()
            {
                return (contenedores.Count == CapacidadMaxima);
            }

            public int numContendoresCargados()
            {
                return contenedores.Count;
            }

            public int ObtenerPeso()
            {
                return contenedores.Sum(contenedor => contenedor.Peso);
            }
            public bool AgregarContenedor(Contenedor contenedor)
            {
                if (contenedores.Count < CapacidadMaxima)
                {
                    contenedores.Add(contenedor);
                    return true;
                }
                else
                {
                    return false;
                }
            }

            public void MostrarContenedores()
            {
                foreach (var contenedor in contenedores)
                {
                    if (contenedor != null)
                    {
                        Console.WriteLine($"    Tipo: {contenedor.GetType().Name}, Peso: {contenedor.Peso}");
                    }
                }
            }

        }


    }
}
