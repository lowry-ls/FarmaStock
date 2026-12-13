-- FarmaStock: vistas de consulta para PostgreSQL

-- 1. Existencias actuales por medicamento y farmacia
CREATE OR REPLACE VIEW vw_stock_medicamentos AS
SELECT
    m.id AS medicamento_id,
    m.nombre AS medicamento,
    m.principio_activo,
    m.presentacion,
    f.id AS farmacia_id,
    f.nombre AS farmacia,
    c.nombre AS categoria,
    m.stock_minimo,
    COALESCE(SUM(l.cantidad_actual), 0) AS stock_actual,
    CASE
        WHEN COALESCE(SUM(l.cantidad_actual), 0) = 0
            THEN 'SIN EXISTENCIAS'
        WHEN COALESCE(SUM(l.cantidad_actual), 0) <= m.stock_minimo
            THEN 'STOCK BAJO'
        ELSE 'DISPONIBLE'
    END AS estado_stock
FROM medicamentos m
INNER JOIN farmacias f ON f.id = m.farmacia_id
LEFT JOIN categorias c ON c.id = m.categoria_id
LEFT JOIN lotes l ON l.medicamento_id = m.id
GROUP BY
    m.id, m.nombre, m.principio_activo, m.presentacion,
    f.id, f.nombre, c.nombre, m.stock_minimo;


-- 2. Lotes y fechas de vencimiento
CREATE OR REPLACE VIEW vw_lotes_vencimiento AS
SELECT
    l.id AS lote_id,
    l.codigo_lote,
    m.id AS medicamento_id,
    m.nombre AS medicamento,
    f.nombre AS farmacia,
    l.cantidad_inicial,
    l.cantidad_actual,
    l.fecha_fabricacion,
    l.fecha_vencimiento,
    l.fecha_vencimiento - CURRENT_DATE AS dias_para_vencer,
    CASE
        WHEN l.fecha_vencimiento < CURRENT_DATE THEN 'VENCIDO'
        WHEN l.fecha_vencimiento = CURRENT_DATE THEN 'VENCE HOY'
        WHEN l.fecha_vencimiento <= CURRENT_DATE + 30 THEN 'POR VENCER'
        ELSE 'VIGENTE'
    END AS estado_vencimiento
FROM lotes l
INNER JOIN medicamentos m ON m.id = l.medicamento_id
INNER JOIN farmacias f ON f.id = m.farmacia_id;


-- 3. Resumen de compras
CREATE OR REPLACE VIEW vw_resumen_compras AS
SELECT
    c.id AS compra_id,
    c.numero_documento,
    c.fecha_compra,
    p.razon_social AS proveedor,
    f.nombre AS farmacia,
    c.estado,
    c.total,
    COUNT(d.id)::integer AS cantidad_detalles,
    COALESCE(SUM(d.cantidad), 0) AS unidades_compradas
FROM compras c
INNER JOIN proveedores p ON p.id = c.proveedor_id
INNER JOIN farmacias f ON f.id = c.farmacia_id
LEFT JOIN detalle_compras d ON d.compra_id = c.id
GROUP BY
    c.id, c.numero_documento, c.fecha_compra,
    p.razon_social, f.nombre, c.estado, c.total;


-- 4. Historial detallado de movimientos
CREATE OR REPLACE VIEW vw_historial_movimientos AS
SELECT
    mi.id AS movimiento_id,
    mi.fecha_movimiento,
    mi.tipo,
    mi.cantidad,
    mi.referencia,
    mi.motivo,
    l.id AS lote_id,
    l.codigo_lote,
    m.id AS medicamento_id,
    m.nombre AS medicamento,
    f.nombre AS farmacia
FROM movimientos_inventario mi
INNER JOIN lotes l ON l.id = mi.lote_id
INNER JOIN medicamentos m ON m.id = l.medicamento_id
INNER JOIN farmacias f ON f.id = m.farmacia_id;
