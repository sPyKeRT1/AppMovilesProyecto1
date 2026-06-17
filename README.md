# BillsApp — Registro de gastos personales

Aplicación móvil (.NET MAUI) para registrar **ingresos** y **gastos** personales,
mostrar el **balance total**, los **totales por tipo** y el **listado de
transacciones**, persistiendo todo en **SQLite** y siguiendo el patrón **MVVM**
con **CommunityToolkit.Mvvm**.

Este proyecto se construyó reutilizando el esqueleto de un proyecto anterior
(`ColorApp` / `PropinApp`, una calculadora de propinas). A continuación se
documenta **qué se renombró**, **qué se creó/modificó** y **cómo funciona** el
código (se excluyen los objetos propios del framework).

---

## 1. Renombrado del proyecto (ColorApp / PropinApp → BillsApp)

Se reemplazó toda referencia al proyecto anterior:

| Antes | Ahora |
|-------|-------|
| `ColorApp.csproj` / `ColorApp.sln` | `BillsApp.csproj` / `BillsApp.sln` |
| `RootNamespace` = `ColorApp` | `RootNamespace` = `BillsApp` |
| `namespace ColorApp` (todos los `.cs`) | `namespace BillsApp` (y subnamespaces) |
| `ApplicationTitle` = `PropinApp` | `ApplicationTitle` = `BillsApp` |
| `ApplicationId` = `com.companyname.colorapp` | `com.companyname.billsapp` |
| `xmlns`/`x:Class` `ColorApp.*` en XAML | `BillsApp.*` |
| `ColorApp.WinUI` (Windows) | `BillsApp.WinUI` |

Archivos tocados por el renombrado: `BillsApp.csproj`, `BillsApp.sln`,
`App.xaml(.cs)`, `AppShell.xaml(.cs)`, `MauiProgram.cs`,
`Platforms/**` (Android, iOS, MacCatalyst, Windows) y
`Platforms/Windows/app.manifest`.

> Las carpetas `bin/` y `obj/` (artefactos de compilación con el nombre
> antiguo) se eliminaron; se regeneran al compilar.

---

## 2. Estructura del código

La aplicación usa **una sola página** (`MainPage`). El formulario para registrar
una transacción **no es otra pantalla**: es un cuadro que se **superpone**
sobre la misma página y se muestra/oculta según una propiedad del ViewModel.

```
BillsApp/
├─ Models/
│  └─ Transaction.cs        (entidad de datos)
├─ Services/
│  └─ DatabaseService.cs    (acceso a SQLite)
├─ ViewModels/
│  └─ MainViewModel.cs      (único ViewModel: resumen + listado + formulario)
├─ MainPage.xaml(.cs)       (única página: resumen, listado y formulario superpuesto)
├─ Money.cs                 (formato de moneda)
├─ MauiProgram.cs           (inyección de dependencias)
├─ App.xaml(.cs) / AppShell.xaml(.cs)
└─ ...
```

---

## 3. Archivos creados / modificados (funcionamiento)

### `Models/Transaction.cs` *(nuevo)*
Entidad que representa **una transacción**. Una misma clase modela ingreso y
gasto; la propiedad `IsIncome` (`true` = ingreso, `false` = gasto) los distingue.

- Campos persistidos en SQLite: `Id` (clave primaria autoincremental), `Glosa`,
  `Amount` (siempre positivo), `Date`, `IsIncome`.
- Propiedades **solo de presentación**, marcadas con `[Ignore]` para que SQLite
  no intente persistirlas:
  - `AmountDisplay` → monto con signo y formato moneda (`"+ $1.000"` / `"- $500"`).
  - `AmountColor` → **verde** (`#2E7D32`) si es ingreso, **rojo** (`#C62828`) si es gasto.
  - `DateDisplay` → fecha como `dd-MM-yyyy`.

### `Services/DatabaseService.cs` *(nuevo)*
Encapsula el acceso a **SQLite** (librería `sqlite-net-pcl`). La conexión se crea
de forma diferida (*lazy*) y la tabla `Transaction` se crea automáticamente si no
existe (`CreateTableAsync`). El archivo de base de datos vive en
`FileSystem.AppDataDirectory/billsapp.db3`.

Métodos:
- `GetTransactionsAsync()` → lista todas las transacciones ordenadas de la más
  reciente a la más antigua.
- `AddAsync(transaction)` → inserta una transacción.
- `DeleteAsync(transaction)` → elimina una transacción (se usa al confirmar el
  borrado de un elemento del listado).

### `ViewModels/MainViewModel.cs` *(único ViewModel)*
Hereda de `ObservableObject` de CommunityToolkit.Mvvm y concentra **todo** el
estado de la app: el resumen, el listado y el formulario superpuesto.

- `ObservableCollection<Transaction> Transactions` → fuente del listado;
  la vista se actualiza automáticamente al agregar/limpiar elementos.
- **Resumen** — propiedades observables (`[ObservableProperty]`): `Balance`,
  `TotalIncome`, `TotalExpense`, `HasTransactions`. Cada una notifica a su
  versión con formato de moneda (`BalanceDisplay`, etc.) mediante
  `[NotifyPropertyChangedFor]`.
- **Formulario** — propiedades observables: `IsFormVisible` (muestra/oculta el
  cuadro superpuesto), `Glosa`, `AmountText`, `Date`, `IsIncome`.
- **Eliminar** — propiedades observables: `IsDeleteVisible` (muestra/oculta el
  cuadro de confirmación) y `SelectedTransaction` (la transacción que se tocó).
- Comandos generados con `[RelayCommand]`:
  - `LoadCommand` → recarga desde SQLite y recalcula totales.
  - `ShowFormCommand` → limpia los campos y muestra el cuadro (`IsFormVisible = true`).
  - `SaveCommand` → valida (glosa no vacía y cantidad > 0; si falla muestra un
    alert), guarda con `DatabaseService.AddAsync`, cierra el cuadro y recarga.
  - `CancelCommand` → cierra el cuadro sin guardar (`IsFormVisible = false`).
  - `SelectTransactionCommand` → recibe la transacción tocada en el listado,
    la guarda en `SelectedTransaction` y muestra la confirmación de borrado.
  - `DeleteCommand` → elimina `SelectedTransaction` con `DatabaseService.DeleteAsync`,
    cierra el cuadro y recarga.
  - `CancelDeleteCommand` → cierra la confirmación sin eliminar.
- `Recalculate()` → calcula `TotalIncome` (suma de ingresos), `TotalExpense`
  (suma de gastos) y `Balance = TotalIncome − TotalExpense`.

### `MainPage.xaml(.cs)` *(única página)*
Diseño azul/blanco minimalista. Contiene dos capas en un mismo `Grid`:

**Capa de contenido:**
- Cabecera azul con el nombre de la app.
- **Tarjeta de resumen** blanca: Balance total (azul), Ingresos (verde) y
  Gastos (rojo).
- **Listado** de transacciones (`CollectionView`) con `EmptyView`
  ("Sin datos. Toca el botón + …") cuando no hay registros. Cada item tiene un
  `TapGestureRecognizer` que ejecuta `SelectTransactionCommand` enviando la
  transacción como `CommandParameter`.
- **Botón flotante `+`** (azul) que dispara `ShowFormCommand`.

**Capa de formulario superpuesto** (`IsVisible="{Binding IsFormVisible}"`):
- Fondo semitransparente que oscurece la pantalla; tocarlo ejecuta
  `CancelCommand` (cierra el cuadro).
- Cuadro blanco centrado con: **Glosa** (`Entry`), **Cantidad** (`Entry`
  numérico), **Fecha** (`DatePicker`), `CheckBox` **"¿Es ingreso?"** y los
  botones **Guardar** (azul) y **Cancelar** (rojo).

**Capa de confirmación de borrado** (`IsVisible="{Binding IsDeleteVisible}"`):
- Aparece al **tocar una transacción** del listado. Muestra la glosa del
  elemento seleccionado y los botones **Eliminar** (rojo, `DeleteCommand`) y
  **Cancelar** (gris, `CancelDeleteCommand`). Tocar el fondo también cancela.

> **Nota sobre el binding dentro del `DataTemplate`:** dentro de la plantilla el
> `BindingContext` es cada `Transaction`, no el ViewModel. Para invocar un
> comando del ViewModel se le pone nombre a la página (`x:Name="Page"`) y se usa
> `Command="{Binding Source={x:Reference Page}, Path=BindingContext.SelectTransactionCommand}"`.

En el *code-behind*, `OnAppearing` ejecuta `LoadCommand` para cargar las
transacciones; el `BindingContext` (el ViewModel) se recibe por **inyección de
dependencias** en el constructor.

### `MauiProgram.cs` *(modificado)*
Registra en el contenedor de **inyección de dependencias**:
- `DatabaseService` como *singleton* (una sola conexión).
- `MainViewModel` + `MainPage` como *singletons*.

### `AppShell.xaml(.cs)` *(modificado)*
- `ShellContent` apunta a `MainPage` (única pantalla). No hay rutas de
  navegación adicionales, ya que el formulario es un overlay y no otra página.

### `Money.cs` *(nuevo)*
Ayudante estático que da formato de moneda (peso chileno, sin decimales:
`"$1.234.567"`) de forma consistente, sin depender de la cultura del dispositivo.

### Tema / colores
- `BillsApp.csproj`: color de ícono y splash → `#1565C0` (azul).
- `Platforms/Android/Resources/values/colors.xml`: `colorPrimary` azul.
- Paleta usada: fondo `#F0F4F8`, azul `#1565C0` / `#0D47A1`, **verde ingresos**
  `#2E7D32`, **rojo gastos/cancelar** `#C62828`.

---

## 4. Cómo se usa MVVM con CommunityToolkit.Mvvm

**MVVM** (Model–View–ViewModel) separa la app en tres capas que no se conocen
entre sí más de lo necesario:

| Capa | En este proyecto | Responsabilidad |
|------|------------------|-----------------|
| **Model** | `Models/Transaction.cs` + `Services/DatabaseService.cs` | Los datos y cómo se guardan/leen (SQLite). No saben nada de la UI. |
| **ViewModel** | `ViewModels/MainViewModel.cs` | El **estado** y la **lógica** de la pantalla (totales, visibilidad de cuadros, comandos). No conoce controles concretos. |
| **View** | `MainPage.xaml` | Solo presentación. Se **enlaza** (*binding*) al ViewModel; no contiene lógica de negocio. |

La comunicación View → ViewModel es por **data binding** y **comandos**; la
comunicación ViewModel → View es automática mediante notificaciones de cambio
de propiedad (`INotifyPropertyChanged`). El **CommunityToolkit.Mvvm** existe
justamente para no tener que escribir ese código repetitivo a mano: lo genera
en tiempo de compilación con *source generators*.

### 4.1 `ObservableObject` — la base del ViewModel
`MainViewModel` hereda de `ObservableObject`, que ya implementa
`INotifyPropertyChanged`. Gracias a eso, cuando una propiedad cambia, la View
enterada por *binding* se refresca sola.

### 4.2 `[ObservableProperty]` — propiedades observables sin boilerplate
Se escribe un **campo privado** y el toolkit genera la **propiedad pública**
con su notificación. Por convención, el campo `balance` genera la propiedad
`Balance`.

```csharp
[ObservableProperty]
private bool isFormVisible;   // genera la propiedad pública "IsFormVisible"
```

Equivale a escribir manualmente el campo, la propiedad, el `set` con
comparación y la llamada a `OnPropertyChanged()`. En el XAML se enlaza así:
`IsVisible="{Binding IsFormVisible}"`.

### 4.3 `[NotifyPropertyChangedFor]` — propiedades derivadas
Cuando una propiedad calculada depende de otra, se declara la dependencia para
que ambas se notifiquen juntas. Aquí `BalanceDisplay` (texto con formato de
moneda) depende de `Balance`:

```csharp
[ObservableProperty]
[NotifyPropertyChangedFor(nameof(BalanceDisplay))]
private double balance;

public string BalanceDisplay => Money.Format(Balance);
```

Así, al cambiar `Balance`, la View vuelve a leer también `BalanceDisplay`.

### 4.4 `[RelayCommand]` — acciones enlazables desde el XAML
En MVVM los botones/gestos no llaman métodos del *code-behind*: ejecutan
**comandos** (`ICommand`) del ViewModel. `[RelayCommand]` convierte un método en
un comando. El método `Save` genera la propiedad `SaveCommand`:

```csharp
[RelayCommand]
private async Task SaveAsync() { ... }   // genera "SaveCommand"
```

```xml
<Button Text="Guardar" Command="{Binding SaveCommand}" />
```

- Si el método es `async Task`, el comando generado es asíncrono.
- Si recibe un parámetro, se pasa con `CommandParameter`. Es lo que se usa para
  saber **qué** transacción eliminar:

```csharp
[RelayCommand]
private void SelectTransaction(Transaction transaction) { ... }
```

```xml
<TapGestureRecognizer
    Command="{Binding Source={x:Reference Page}, Path=BindingContext.SelectTransactionCommand}"
    CommandParameter="{Binding .}" />
```

### 4.5 Enlace de la View con el ViewModel
- En `MainPage.xaml.cs` el ViewModel llega por **inyección de dependencias** y
  se asigna al `BindingContext`: `BindingContext = viewModel;`.
- En `MauiProgram.cs` se registran `DatabaseService`, `MainViewModel` y
  `MainPage` en el contenedor, de modo que MAUI los construye y conecta solo.
- `x:DataType="vm:MainViewModel"` en el XAML activa el *compiled binding*:
  enlaces verificados en compilación y más rápidos.

### 4.6 Flujo completo de ejemplo (eliminar una transacción)
1. El usuario **toca** un item → el `TapGestureRecognizer` ejecuta
   `SelectTransactionCommand` con la `Transaction` como parámetro.
2. El comando guarda `SelectedTransaction` y pone `IsDeleteVisible = true`
   (ambas `[ObservableProperty]`).
3. La capa de confirmación, enlazada con `IsVisible="{Binding IsDeleteVisible}"`,
   **aparece sola** (sin tocar el *code-behind*).
4. **Eliminar** ejecuta `DeleteCommand` → `DatabaseService.DeleteAsync`, oculta
   el cuadro y recarga; o **Cancelar** ejecuta `CancelDeleteCommand`.

---

## 5. Cumplimiento de requisitos

| Requisito | Dónde se resuelve |
|-----------|-------------------|
| Ingresar transacción como **gasto** | Formulario superpuesto en `MainPage` (`IsIncome = false`) |
| Ingresar transacción como **ingreso** | Mismo formulario con `CheckBox` "¿Es ingreso?" marcado |
| Mostrar **balance total** | `MainViewModel.Balance` → tarjeta de resumen |
| Mostrar **total de ingresos** | `MainViewModel.TotalIncome` |
| Mostrar **total de gastos** | `MainViewModel.TotalExpense` |
| Mostrar **listado de transacciones** | `CollectionView` en `MainPage` |
| **Eliminar** una transacción | Tocar el item → confirmación → `DeleteCommand` (`MainViewModel`) |
| Patrón **MVVM + CommunityToolkit.Mvvm** | `ViewModels/*` (`ObservableObject`, `[ObservableProperty]`, `[RelayCommand]`) |
| Persistencia con **SQLite** | `Services/DatabaseService.cs` (`sqlite-net-pcl`) |

---

## 6. Dependencias agregadas (`BillsApp.csproj`)

```xml
<PackageReference Include="CommunityToolkit.Mvvm" Version="8.4.0" />
<PackageReference Include="sqlite-net-pcl" Version="1.9.172" />
<PackageReference Include="SQLitePCLRaw.bundle_green" Version="2.1.10" />
```

---

## 7. Compilación

```powershell
dotnet build BillsApp.csproj -f net10.0-android
# o, en Windows:
dotnet build BillsApp.csproj -f net10.0-windows10.0.19041.0
```

> El build genera 0 errores. Aparecen advertencias `MVVMTK0045` informativas:
> solo afectan escenarios **AOT/WinRT** y no impactan a Android/iOS. Se pueden
> ignorar con seguridad para este proyecto.
