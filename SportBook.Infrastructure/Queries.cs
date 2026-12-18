using System;
using System.Collections.Generic;
using System.Text;

namespace SportBook.Infrastructure.Queries.Reportes
{
    public static class Reportes
    {
        public static string ReservasPorCanchaMySql = @"
            SELECT
                c.id_cancha AS IdCancha,
                c.nombre AS NombreCancha,
                COUNT(r.id_reserva) AS TotalReservas,

                COALESCE(SUM(
                    CASE
                        WHEN UPPER(e.nombre) = 'CONFIRMADA'
                        THEN 1 ELSE 0
                    END
                ), 0) AS Confirmadas,

                COALESCE(SUM(
                    CASE
                        WHEN UPPER(e.nombre) = 'CANCELADA'
                        THEN 1 ELSE 0
                    END
                ), 0) AS Canceladas

            FROM cancha c

            LEFT JOIN reserva r
                ON r.id_cancha = c.id_cancha

            LEFT JOIN estado_reserva e
                ON e.id_estado = r.id_estado

            GROUP BY
                c.id_cancha,
                c.nombre

            ORDER BY TotalReservas DESC, c.id_cancha

            LIMIT @Limit;
        ";
        public static string ClientesFrecuentesMySql = @"
            SELECT
                u.id_usuario AS IdUsuario,
                CONCAT(u.nombre, ' ', u.apellido) AS Nombre,
                u.email AS Email,
                COUNT(r.id_reserva) AS CantidadReservas,
                MAX(r.fecha) AS UltimaFechaReserva

            FROM usuario u

            INNER JOIN reserva r
                ON r.id_usuario = u.id_usuario

            INNER JOIN estado_reserva e
                ON e.id_estado = r.id_estado

            WHERE r.fecha BETWEEN @Desde AND @Hasta
                AND UPPER(e.nombre) <> 'CANCELADA'

            GROUP BY
                u.id_usuario,
                u.nombre,
                u.apellido,
                u.email

            ORDER BY
                CantidadReservas DESC,
                UltimaFechaReserva DESC,
                u.id_usuario ASC;
        ";
    }
}
