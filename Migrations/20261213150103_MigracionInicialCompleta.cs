using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Actividad04Middleware.Migrations
{
    /// <inheritdoc />
    public partial class MigracionInicialCompleta : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "categorias",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    descripcion = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    activa = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_categorias", x => x.id);
                    table.CheckConstraint("ck_categorias_nombre", "length(trim(nombre)) >= 2");
                });

            migrationBuilder.CreateTable(
                name: "farmacias",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    direccion = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    telefono = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    nit = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_farmacias", x => x.id);
                    table.CheckConstraint("ck_farmacias_nombre", "length(trim(nombre)) >= 2");
                });

            migrationBuilder.CreateTable(
                name: "proveedores",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    razon_social = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    nit = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    contacto = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    telefono = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    correo = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    direccion = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_proveedores", x => x.id);
                    table.CheckConstraint("ck_proveedores_razon_social", "length(trim(razon_social)) >= 2");
                });

            migrationBuilder.CreateTable(
                name: "medicamentos",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    principio_activo = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    presentacion = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    stock_minimo = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    farmacia_id = table.Column<int>(type: "integer", nullable: false),
                    categoria_id = table.Column<int>(type: "integer", nullable: true),
                    codigo_barras = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    laboratorio = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    requiere_receta = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    fecha_creacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_medicamentos", x => x.id);
                    table.CheckConstraint("ck_medicamentos_nombre", "length(trim(nombre)) >= 2");
                    table.CheckConstraint("ck_medicamentos_stock_minimo", "stock_minimo >= 0");
                    table.ForeignKey(
                        name: "fk_medicamentos_categorias_categoria_id",
                        column: x => x.categoria_id,
                        principalTable: "categorias",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_medicamentos_farmacias_farmacia_id",
                        column: x => x.farmacia_id,
                        principalTable: "farmacias",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "compras",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    numero_documento = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    fecha_compra = table.Column<DateOnly>(type: "date", nullable: false, defaultValueSql: "CURRENT_DATE"),
                    proveedor_id = table.Column<int>(type: "integer", nullable: false),
                    farmacia_id = table.Column<int>(type: "integer", nullable: false),
                    observacion = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    estado = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false, defaultValue: "REGISTRADA"),
                    total = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, defaultValue: 0m),
                    fecha_registro = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_compras", x => x.id);
                    table.CheckConstraint("ck_compras_estado", "estado IN ('REGISTRADA', 'ANULADA')");
                    table.CheckConstraint("ck_compras_total", "total >= 0");
                    table.ForeignKey(
                        name: "fk_compras_farmacias_farmacia_id",
                        column: x => x.farmacia_id,
                        principalTable: "farmacias",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_compras_proveedores_proveedor_id",
                        column: x => x.proveedor_id,
                        principalTable: "proveedores",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "detalle_compras",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    compra_id = table.Column<int>(type: "integer", nullable: false),
                    medicamento_id = table.Column<int>(type: "integer", nullable: false),
                    cantidad = table.Column<int>(type: "integer", nullable: false),
                    precio_unitario = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    subtotal = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false, computedColumnSql: "cantidad * precio_unitario", stored: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_detalle_compras", x => x.id);
                    table.CheckConstraint("ck_detalle_compras_cantidad", "cantidad > 0");
                    table.CheckConstraint("ck_detalle_compras_precio", "precio_unitario > 0");
                    table.ForeignKey(
                        name: "fk_detalle_compras_compras_compra_id",
                        column: x => x.compra_id,
                        principalTable: "compras",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_detalle_compras_medicamentos_medicamento_id",
                        column: x => x.medicamento_id,
                        principalTable: "medicamentos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "lotes",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    codigo_lote = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    cantidad_inicial = table.Column<int>(type: "integer", nullable: false),
                    cantidad_actual = table.Column<int>(type: "integer", nullable: false),
                    fecha_fabricacion = table.Column<DateOnly>(type: "date", nullable: true),
                    fecha_vencimiento = table.Column<DateOnly>(type: "date", nullable: false),
                    precio_compra = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    medicamento_id = table.Column<int>(type: "integer", nullable: false),
                    detalle_compra_id = table.Column<int>(type: "integer", nullable: true),
                    fecha_registro = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_lotes", x => x.id);
                    table.CheckConstraint("ck_lotes_cantidad_actual", "cantidad_actual >= 0");
                    table.CheckConstraint("ck_lotes_cantidad_inicial", "cantidad_inicial > 0");
                    table.CheckConstraint("ck_lotes_fechas", "fecha_fabricacion IS NULL OR fecha_vencimiento > fecha_fabricacion");
                    table.CheckConstraint("ck_lotes_precio_compra", "precio_compra > 0");
                    table.ForeignKey(
                        name: "fk_lotes_detalles_compras_detalle_compra_id",
                        column: x => x.detalle_compra_id,
                        principalTable: "detalle_compras",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_lotes_medicamentos_medicamento_id",
                        column: x => x.medicamento_id,
                        principalTable: "medicamentos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "movimientos_inventario",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    lote_id = table.Column<int>(type: "integer", nullable: false),
                    tipo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    cantidad = table.Column<int>(type: "integer", nullable: false),
                    referencia = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true),
                    motivo = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    fecha_movimiento = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_movimientos_inventario", x => x.id);
                    table.CheckConstraint("ck_movimientos_cantidad", "cantidad > 0");
                    table.CheckConstraint("ck_movimientos_tipo", "tipo IN ('ENTRADA', 'SALIDA', 'AJUSTE_POSITIVO', 'AJUSTE_NEGATIVO', 'VENCIMIENTO', 'DEVOLUCION')");
                    table.ForeignKey(
                        name: "fk_movimientos_inventario_lotes_lote_id",
                        column: x => x.lote_id,
                        principalTable: "lotes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_categorias_nombre",
                table: "categorias",
                column: "nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_compras_farmacia_id",
                table: "compras",
                column: "farmacia_id");

            migrationBuilder.CreateIndex(
                name: "ix_compras_fecha_compra",
                table: "compras",
                column: "fecha_compra");

            migrationBuilder.CreateIndex(
                name: "ix_compras_proveedor_id_numero_documento",
                table: "compras",
                columns: new[] { "proveedor_id", "numero_documento" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_detalle_compras_compra_id",
                table: "detalle_compras",
                column: "compra_id");

            migrationBuilder.CreateIndex(
                name: "ix_detalle_compras_medicamento_id",
                table: "detalle_compras",
                column: "medicamento_id");

            migrationBuilder.CreateIndex(
                name: "ix_farmacias_nit",
                table: "farmacias",
                column: "nit",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_lotes_detalle_compra_id",
                table: "lotes",
                column: "detalle_compra_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_lotes_fecha_vencimiento",
                table: "lotes",
                column: "fecha_vencimiento");

            migrationBuilder.CreateIndex(
                name: "ix_lotes_medicamento_id_codigo_lote",
                table: "lotes",
                columns: new[] { "medicamento_id", "codigo_lote" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_medicamentos_categoria_id",
                table: "medicamentos",
                column: "categoria_id");

            migrationBuilder.CreateIndex(
                name: "ix_medicamentos_codigo_barras",
                table: "medicamentos",
                column: "codigo_barras",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_medicamentos_farmacia_id",
                table: "medicamentos",
                column: "farmacia_id");

            migrationBuilder.CreateIndex(
                name: "ix_movimientos_inventario_lote_id_fecha_movimiento",
                table: "movimientos_inventario",
                columns: new[] { "lote_id", "fecha_movimiento" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "movimientos_inventario");

            migrationBuilder.DropTable(
                name: "lotes");

            migrationBuilder.DropTable(
                name: "detalle_compras");

            migrationBuilder.DropTable(
                name: "compras");

            migrationBuilder.DropTable(
                name: "medicamentos");

            migrationBuilder.DropTable(
                name: "proveedores");

            migrationBuilder.DropTable(
                name: "categorias");

            migrationBuilder.DropTable(
                name: "farmacias");
        }
    }
}
