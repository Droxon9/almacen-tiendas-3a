using System;
using System.Collections.Generic;
using System.IO;
using AlmacenTiendas3A.Entidades;
using ClosedXML.Excel;

namespace AlmacenTiendas3A.Reportes
{
    /// <summary>
    /// Genera los archivos de Excel (.xlsx) de los reportes con ClosedXML.
    /// Devuelve los bytes del archivo; el controlador los entrega como descarga.
    /// </summary>
    public static class ExcelReporte
    {
        public const string TipoContenido = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

        private static readonly XLColor AzulOscuro = XLColor.FromHtml("#16236B");

        public static byte[] Kardex(string nomArticulo, DateTime inicio, DateTime fin, List<FilaKardex> filas)
        {
            using (XLWorkbook libro = new XLWorkbook())
            {
                IXLWorksheet hoja = libro.Worksheets.Add("Kardex");

                hoja.Cell(1, 1).Value = "Kardex de " + nomArticulo;
                hoja.Cell(1, 1).Style.Font.Bold = true;
                hoja.Cell(1, 1).Style.Font.FontSize = 14;
                hoja.Cell(2, 1).Value = "Del " + inicio.ToString("dd/MM/yyyy") + " al " + fin.ToString("dd/MM/yyyy");

                string[] titulos = { "Fecha", "Tipo", "Cantidad", "Precio unitario (S/)", "Saldo" };
                for (int c = 0; c < titulos.Length; c++)
                {
                    hoja.Cell(4, c + 1).Value = titulos[c];
                }
                Encabezado(hoja.Range(4, 1, 4, titulos.Length));

                int fila = 5;
                foreach (FilaKardex f in filas)
                {
                    hoja.Cell(fila, 1).Value = f.Fecha;
                    hoja.Cell(fila, 1).Style.DateFormat.Format = "dd/MM/yyyy HH:mm";
                    hoja.Cell(fila, 2).Value = f.Tipo;
                    hoja.Cell(fila, 3).Value = f.Cantidad;
                    if (f.PrecioUnitario.HasValue)
                    {
                        hoja.Cell(fila, 4).Value = f.PrecioUnitario.Value;
                        hoja.Cell(fila, 4).Style.NumberFormat.Format = "#,##0.00";
                    }
                    hoja.Cell(fila, 5).Value = f.SaldoAcumulado;
                    fila++;
                }

                hoja.Columns().AdjustToContents();
                return Guardar(libro);
            }
        }

        public static byte[] StockBajo(List<FilaStockBajo> filas)
        {
            using (XLWorkbook libro = new XLWorkbook())
            {
                IXLWorksheet hoja = libro.Worksheets.Add("Stock bajo");

                hoja.Cell(1, 1).Value = "Artículos con stock bajo";
                hoja.Cell(1, 1).Style.Font.Bold = true;
                hoja.Cell(1, 1).Style.Font.FontSize = 14;
                hoja.Cell(2, 1).Value = "Generado el " + DateTime.Now.ToString("dd/MM/yyyy HH:mm");

                string[] titulos = { "Artículo", "Categoría", "Stock actual", "Stock mínimo", "Stock máximo", "Faltante al mínimo", "Cantidad sugerida a reponer" };
                for (int c = 0; c < titulos.Length; c++)
                {
                    hoja.Cell(4, c + 1).Value = titulos[c];
                }
                Encabezado(hoja.Range(4, 1, 4, titulos.Length));

                int fila = 5;
                foreach (FilaStockBajo f in filas)
                {
                    hoja.Cell(fila, 1).Value = f.NomArticulo;
                    hoja.Cell(fila, 2).Value = f.NomCategoria;
                    hoja.Cell(fila, 3).Value = f.StockActual;
                    hoja.Cell(fila, 4).Value = f.StockMinimo;
                    hoja.Cell(fila, 5).Value = f.StockMaximo;
                    hoja.Cell(fila, 6).Value = f.Diferencia;
                    hoja.Cell(fila, 7).Value = f.CantidadSugerida;
                    fila++;
                }

                hoja.Columns().AdjustToContents();
                return Guardar(libro);
            }
        }

        private static void Encabezado(IXLRange rango)
        {
            rango.Style.Font.Bold = true;
            rango.Style.Font.FontColor = XLColor.White;
            rango.Style.Fill.BackgroundColor = AzulOscuro;
        }

        private static byte[] Guardar(XLWorkbook libro)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                libro.SaveAs(ms);
                return ms.ToArray();
            }
        }
    }
}
