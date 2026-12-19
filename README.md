# HappyPet | Gestión veterinaria

Aplicación de consola en C# que amplía el ejercicio de Programación con Objetos de la UNAJ. Esta versión de portfolio fue reconstruida con asistencia de IA a partir del enunciado corregido y el proyecto de referencia de SharpDevelop. Se mantuvieron nombres del modelo, fórmulas y los cuatro casos de ejemplo; el código de esta versión no es una copia de la entrega ni se presenta como trabajo de autoría individual.

- Al iniciar por primera vez crea una base XML local con 2 perros y 2 gatos **ficticios** del parcial: atención total de 12.000 y mascota de mayor edad, Otto (15 años).
- Da de alta mascotas, muestra el listado y su atención estimada, suma los costos e identifica la de mayor edad (ante empate, muestra la primera registrada).
- Agenda turnos futuros, evita superponer horarios y permite registrar la última vacunación informada. Es un registro administrativo de ejemplo, no una recomendación veterinaria.
- Conserva las fórmulas del enunciado corregido: perros, peso × 80 + 1.500; gatos de interior, 2.000; otros gatos, 3.000. Son importes del ejercicio, no tarifas reales ni facturas.
- Trabaja con una sola instancia local. No tiene usuarios, base de datos remota, sugerencias clínicas, ni historial de vacunaciones.

## Ejecutar

Con el SDK .NET 8 instalado, abrir una terminal en esta carpeta:
También podés abrir `HappyPet.sln` en Visual Studio.

```sh
dotnet run --project HappyPet.csproj
dotnet run --project HappyPet.csproj -- --pruebas
```

En SharpDevelop, usar `HappyPet.SharpDevelop.sln` con .NET Framework 4.5. Esta ruta se incluye por compatibilidad de código y formato; no se verificó en SharpDevelop. Usar la opción de .NET 8 si no está disponible el entorno anterior.

Los datos se guardan al confirmar cada alta en `happypet.xml`, en el directorio de trabajo. Se puede pasar otra ruta: `dotnet run --project HappyPet.csproj -- demo.xml`. No subir bases con datos reales al repositorio.

## Diseño

`Mascota` define los datos comunes y el costo abstracto. `Perro` y `Gato` redefinen el costo; el cálculo del total los usa sin preguntar por su tipo. `IVacunable` representa el registro de una vacunación realizada. `Veterinaria` encapsula las colecciones y el menú hace sus recorridos mediante `CantidadMascotas` y `VerMascota`. `Archivo` es el adaptador de persistencia XML; el I/O no forma parte del dominio.

```mermaid
classDiagram
    IVacunable <|.. Mascota
    Mascota <|-- Perro
    Mascota <|-- Gato
    Veterinaria "1" o-- "0..*" Mascota
    Veterinaria "1" o-- "0..*" Turno
    Turno --> Mascota : ID
    Program --> Veterinaria
    Program --> Archivo
    Archivo --> Veterinaria
```

## English

HappyPet is a C# console application adapted from a UNAJ object-oriented programming exercise. It manages fictional pet records and appointments, calculates sample fees using polymorphism, stores the latest reported vaccination record, and persists data to a local XML file. See the commands above to run the .NET 8 project and its built-in checks. This portfolio adaptation was reconstructed with AI assistance; it is not the original submission or a clinical product.
