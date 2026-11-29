# Gestión de un puerto de contenedores

Aplicación de escritorio en **C# con Windows Forms** que simula la descarga de un barco de mercancías en un puerto. Los contenedores van apilados en el barco y se descargan en una cola de camiones. Proyecto de Programación de 1º DAW.

![Contenedores del barco](docs/contenedores.png)
![Cola de camiones tras descargar](docs/camiones.png)

## Qué hace

1. **Mostrar los contenedores** del barco, organizados en pilas, con el peso de cada pila.
2. **Activar la seguridad** de los contenedores de seguridad y poner a **7 grados** los refrigerados.
3. **Ordenar las pilas por peso** y encontrar la más pesada.
4. **Descargar** los contenedores de la pila más pesada en el primer camión de la cola.
5. **Gestionar la cola de camiones**: ver qué lleva cada uno y sacar camiones de la cola.

## Conceptos de programación que usa

| Concepto | Dónde |
|---|---|
| **Pila** (`Stack<Contenedor>`) | Cada pila de contenedores del barco (`PilaContenedores`) |
| **Cola** (`Queue<Camion>`) | La fila de camiones esperando carga (`ColaCamiones`) |
| **Herencia y polimorfismo** | `Contenedor` → `ContenedorNormal`, `ContenedorSeguridad`, `ContenedorRefrigerado` |
| **Ordenación con `IComparer`** | `ComparadorPilasContenedores` y `ComparadorCamiones` |
| **Interfaz gráfica** | Windows Forms con eventos de botón |

## Cómo ejecutarlo

Necesitas Windows y el [SDK de .NET](https://dotnet.microsoft.com/download) 8 o superior.

```bash
git clone https://github.com/Antonixix2/gestion-puerto-contenedores.git
cd gestion-puerto-contenedores
dotnet run --project "barcos prot 2"
```

También puedes abrir `barcos prot 2.sln` con Visual Studio y pulsar ▶️.

> Si solo tienes instalada una versión de .NET más nueva que la 8, ejecútalo con la variable `DOTNET_ROLL_FORWARD=Major`.
