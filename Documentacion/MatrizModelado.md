
# Modelado de la persistencia de datos

## Proyecto: FarmaStock - Sistema de inventario farmacéutico

### 1. Objetivo

Diseñar el modelo de datos para un sistema de inventario farmacéutico que permita administrar la información de la farmacia, registrar medicamentos, controlar lotes, consultar existencias y detectar productos con stock bajo o próximos a vencer.

### 2. Matriz de requisitos y entidades

| ID | Requerimiento funcional | Entidad | Atributos principales |
|---|---|---|---|
| RF01 | Registrar y administrar la información de la farmacia. | Farmacia | Id, Nombre, Direccion, Telefono, Nit |
| RF02 | Registrar y consultar medicamentos. | Medicamento | Id, Nombre, PrincipioActivo, Presentacion, StockMinimo, FarmaciaId |
| RF03 | Registrar lotes de medicamentos. | Lote | Id, CodigoLote, Cantidad, FechaVencimiento, PrecioCompra, MedicamentoId |
| RF04 | Consultar las existencias de cada medicamento. | Medicamento y Lote | StockMinimo, Cantidad |
| RF05 | Identificar medicamentos con existencias iguales o inferiores al stock mínimo. | Medicamento y Lote | StockMinimo, Cantidad |
| RF06 | Controlar las fechas de vencimiento de los lotes. | Lote | CodigoLote, FechaVencimiento |

### 3. Descripción de las entidades

**Farmacia**

Almacena los datos generales de la farmacia. Una farmacia puede registrar varios medicamentos.

**Medicamento**

Contiene la información de cada medicamento, incluyendo su nombre, principio activo, presentación y stock mínimo. Cada medicamento pertenece a una farmacia y puede tener varios lotes.

**Lote**

Representa un lote específico de un medicamento. Registra su código, cantidad disponible, fecha de vencimiento y precio de compra.

### 4. Relaciones entre entidades

- Farmacia (1) ─── (N) Medicamento.
- Medicamento (1) ─── (N) Lote.

Cada farmacia puede administrar múltiples medicamentos, mientras que cada medicamento puede tener múltiples lotes.

### 5. Reglas de negocio

1. Todo medicamento debe pertenecer a una farmacia.
2. Todo lote debe estar asociado a un medicamento.
3. Las cantidades y el stock mínimo no pueden ser negativos.
4. El precio de compra debe ser mayor que cero.
5. El stock actual de un medicamento se calcula sumando las cantidades de sus lotes.
6. Un medicamento se considera con stock bajo cuando su existencia es igual o inferior al stock mínimo.
7. Se consideran próximos a vencer los lotes cuya fecha de vencimiento se encuentra dentro de los siguientes 30 días.

### 6. Tecnologías utilizadas

- ASP.NET Core MVC.
- C# y Entity Framework Core.
- PostgreSQL 18.
- Proveedor Npgsql para Entity Framework Core.
- Migraciones de Entity Framework Core.

### 7. Persistencia de datos

La persistencia se implementa mediante Entity Framework Core utilizando `ApplicationDbContext`, que administra las entidades Farmacia, Medicamento y Lote.

La base de datos utilizada es `FarmaciaInventarioDb`, con las relaciones y restricciones correspondientes. Los valores monetarios utilizan precisión decimal de 18,2 y las fechas de vencimiento se almacenan como tipo DATE.
