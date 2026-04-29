# ColorApp — Documentación de Desarrollo

## Descripción general

Aplicación móvil desarrollada en **.NET MAUI** para Android.  
Permite generar colores mediante sliders RGB o aleatoriamente, visualizar el color resultante como fondo de pantalla y copiar el valor hexadecimal al portapapeles.

---

## Funcionalidades implementadas

| Funcionalidad | Descripción |
|---|---|
| Selección RGB con sliders | 3 sliders (R, G, B) con rango 0–255. Actualización del color en tiempo real. |
| Entrada numérica manual | Caja de texto editable junto a cada slider, sincronizada bidireccionalmente. |
| Generación aleatoria | Botón que asigna valores aleatorios a los 3 canales y actualiza el color. |
| Fondo dinámico | El fondo de la pantalla cambia al color seleccionado en tiempo real. |
| Visualización HEX | Label central que muestra el código `#RRGGBB` del color actual. |
| Copia al portapapeles | Botón que copia el HEX y muestra un mensaje temporal de confirmación (2 s). |

---

## Archivos del proyecto

### Modificados

#### `MainPage.xaml`
Interfaz principal de la aplicación. Define todos los controles visibles:

- **`Shell.NavBarIsVisible="False"`** — oculta la barra de navegación superior generada por el Shell.
- **`Border`** con `StrokeShape="RoundRectangle 20"` — contenedor blanco con bordes redondeados, dimensionado al contenido (`VerticalOptions="Start"`).
- **3 filas `Grid`** (una por canal R/G/B), cada una con:
  - `Label` con color identificativo del canal.
  - `Slider` (`Minimum=0`, `Maximum=255`, `Value=0`) enlazado a `OnSliderChanged`.
  - `Entry` numérica enlazada al handler del canal correspondiente.
- **`Button`** "Generar aleatorio" → `OnRandomClicked`.
- **`Label` `LabelHex`** — muestra el código HEX actual.
- **`Button`** "Copiar HEX" → `OnCopyHexClicked`.
- **`Label` `LabelCopied`** — mensaje de confirmación, oculto por defecto (`IsVisible="False"`).

#### `MainPage.xaml.cs`
Lógica completa de la aplicación (code-behind). Sin patrones externos ni capas adicionales.

| Miembro | Tipo | Descripción |
|---|---|---|
| `_random` | `Random` | Instancia para generación aleatoria de canales. |
| `_currentHex` | `string` | Almacena el HEX del color activo para copiarlo. |
| `_updating` | `bool` | Bandera que evita actualizaciones circulares entre sliders y entries. |
| `OnSliderChanged` | Event handler | Al mover un slider: actualiza la entry correspondiente y llama a `UpdateColorFromSliders`. |
| `OnEntryRChanged / G / B` | Event handlers | Cada entry tiene su handler propio para evitar búsqueda por referencia. |
| `SyncEntryToSlider` | Método privado | Valida el valor escrito (0–255) y actualiza el slider; ignora entradas fuera de rango. |
| `OnRandomClicked` | Event handler | Asigna valores aleatorios a los 3 sliders y entries bajo la bandera `_updating`. |
| `OnCopyHexClicked` | `async` event handler | Copia `_currentHex` al portapapeles, muestra `LabelCopied` y lo oculta tras 2 s. |
| `UpdateColorFromSliders` | Método privado | Lee los 3 sliders y delega a `ApplyColor`. |
| `ApplyColor(int r, int g, int b)` | Método privado | Punto único que actualiza `_currentHex`, `this.BackgroundColor` y `LabelHex.Text`. |

---

### Sin modificar (archivos de framework)

#### `MauiProgram.cs`
Punto de entrada de la aplicación MAUI. Configura el builder, registra la clase `App` como aplicación principal y añade las fuentes `OpenSans`. No se modificó.

#### `App.xaml` / `App.xaml.cs`
Clase raíz de la aplicación. `App.xaml` referencia los recursos globales de estilos y colores. `App.xaml.cs` instancia el `Window` con `AppShell` como página raíz. No se modificaron.

#### `AppShell.xaml` / `AppShell.xaml.cs`
Define la navegación mediante Shell. Contiene un único `ShellContent` que apunta a `MainPage`. La barra de navegación se ocultó desde `MainPage.xaml` con `Shell.NavBarIsVisible="False"` sin necesidad de modificar este archivo.

#### `Platforms/Android/MainActivity.cs`
Activity principal de Android. Hereda de `MauiAppCompatActivity` y sirve como punto de entrada nativo. No se modificó.

#### `Platforms/Android/MainApplication.cs`
Clase de aplicación Android. Inicializa el runtime de MAUI. No se modificó.

#### `Resources/Styles/Colors.xaml` / `Styles.xaml`
Recursos de estilos globales generados por el template. No se utilizaron estilos personalizados; la UI usa propiedades directas en los controles. No se modificaron.

---

## Dependencias externas

Ninguna. La aplicación usa exclusivamente:
- Controles estándar de `.NET MAUI` (`Slider`, `Entry`, `Button`, `Label`, `Border`, `BoxView`).
- `Color.FromRgb` del namespace `Microsoft.Maui.Graphics`.
- `Clipboard.SetTextAsync` de `Microsoft.Maui.ApplicationModel.DataTransfer`.
- `Task.Delay` de `System.Threading.Tasks`.
