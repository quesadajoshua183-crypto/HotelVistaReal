using ClosedXML.Excel;
using HotelVistaReal.Datos;
using HotelVistaReal.Entidades;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace HotelVistaReal.Negocio
{
    // Crea los archivos PDF (QuestPDF) y Excel (ClosedXML) del sistema
    public static class GeneradorReportes
    {
        public static void GenerarFacturaPdf(ResumenFactura resumen, string ruta)
        {
            string hotel = Configuracion.Obtener().NombreHotel;
            Factura factura = resumen.Factura;

            Document.Create(documento =>
            {
                documento.Page(pagina =>
                {
                    pagina.Size(PageSizes.A4);
                    pagina.Margin(40);
                    pagina.DefaultTextStyle(x => x.FontSize(11));

                    pagina.Header().Column(columna =>
                    {
                        columna.Item().Text(hotel).FontSize(22).Bold().FontColor(Colors.Blue.Darken3);
                        columna.Item().Text("Factura No. " + factura.IdFactura).FontSize(14);
                        columna.Item().Text("Fecha: " + factura.FechaFactura.ToString("dd/MM/yyyy HH:mm"));
                    });

                    pagina.Content().PaddingVertical(15).Column(columna =>
                    {
                        columna.Spacing(5);
                        columna.Item().Text("Cliente: " + resumen.NombreCliente).Bold();
                        columna.Item().Text("Habitación: " + resumen.NumeroHabitacion);
                        columna.Item().Text("Check-in: " + resumen.FechaCheckIn.ToString("dd/MM/yyyy HH:mm"));

                        if (resumen.FechaCheckOut.HasValue)
                        {
                            columna.Item().Text("Check-out: " + resumen.FechaCheckOut.Value.ToString("dd/MM/yyyy HH:mm"));
                        }

                        columna.Item().PaddingTop(10).Table(tabla =>
                        {
                            tabla.ColumnsDefinition(columnas =>
                            {
                                columnas.RelativeColumn(4);
                                columnas.RelativeColumn(1);
                                columnas.RelativeColumn(2);
                                columnas.RelativeColumn(2);
                            });

                            tabla.Header(encabezado =>
                            {
                                encabezado.Cell().Background(Colors.Blue.Darken3).Padding(5).Text("Concepto").FontColor(Colors.White).Bold();
                                encabezado.Cell().Background(Colors.Blue.Darken3).Padding(5).AlignRight().Text("Cant.").FontColor(Colors.White).Bold();
                                encabezado.Cell().Background(Colors.Blue.Darken3).Padding(5).AlignRight().Text("Precio").FontColor(Colors.White).Bold();
                                encabezado.Cell().Background(Colors.Blue.Darken3).Padding(5).AlignRight().Text("Subtotal").FontColor(Colors.White).Bold();
                            });

                            tabla.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text("Hospedaje (noches)");
                            tabla.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight().Text(resumen.Noches.ToString());
                            tabla.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight().Text(resumen.TarifaNoche.ToString("N2"));
                            tabla.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight().Text(resumen.CargoHabitacion.ToString("N2"));

                            foreach (DetalleServicio servicio in resumen.Servicios)
                            {
                                decimal precio = servicio.Cantidad > 0 ? servicio.Subtotal / servicio.Cantidad : servicio.Subtotal;

                                tabla.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text(servicio.NombreServicio);
                                tabla.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight().Text(servicio.Cantidad.ToString());
                                tabla.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight().Text(precio.ToString("N2"));
                                tabla.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).AlignRight().Text(servicio.Subtotal.ToString("N2"));
                            }
                        });

                        columna.Item().PaddingTop(15).AlignRight().Column(totales =>
                        {
                            totales.Spacing(3);
                            totales.Item().AlignRight().Text("Subtotal: " + factura.Subtotal.ToString("N2"));
                            totales.Item().AlignRight().Text("Descuento: " + factura.Descuento.ToString("N2"));
                            totales.Item().AlignRight().Text("Impuesto: " + factura.Impuesto.ToString("N2"));
                            totales.Item().AlignRight().Text("TOTAL: " + factura.Total.ToString("N2")).FontSize(14).Bold().FontColor(Colors.Blue.Darken3);
                        });
                    });

                    pagina.Footer().AlignCenter().Text("Gracias por hospedarse en " + hotel);
                });
            }).GeneratePdf(ruta);
        }

        public static void GenerarReporteFacturasPdf(List<Factura> facturas, DateTime desde, DateTime hasta, string ruta)
        {
            string hotel = Configuracion.Obtener().NombreHotel;

            Document.Create(documento =>
            {
                documento.Page(pagina =>
                {
                    pagina.Size(PageSizes.A4.Landscape());
                    pagina.Margin(30);
                    pagina.DefaultTextStyle(x => x.FontSize(10));

                    pagina.Header().Column(columna =>
                    {
                        columna.Item().Text(hotel + " - Reporte de facturación").FontSize(18).Bold().FontColor(Colors.Blue.Darken3);
                        columna.Item().Text("Del " + desde.ToString("dd/MM/yyyy") + " al " + hasta.ToString("dd/MM/yyyy"));
                    });

                    pagina.Content().PaddingVertical(10).Column(columna =>
                    {
                        columna.Item().Table(tabla =>
                        {
                            tabla.ColumnsDefinition(columnas =>
                            {
                                columnas.ConstantColumn(40);
                                columnas.RelativeColumn(2);
                                columnas.RelativeColumn(4);
                                columnas.ConstantColumn(50);
                                columnas.RelativeColumn(2);
                                columnas.RelativeColumn(2);
                                columnas.RelativeColumn(2);
                                columnas.RelativeColumn(2);
                            });

                            tabla.Header(encabezado =>
                            {
                                string[] titulos = { "No.", "Fecha", "Cliente", "Hab.", "Subtotal", "Descuento", "Impuesto", "Total" };

                                foreach (string titulo in titulos)
                                {
                                    encabezado.Cell().Background(Colors.Blue.Darken3).Padding(4).Text(titulo).FontColor(Colors.White).Bold();
                                }
                            });

                            foreach (Factura f in facturas)
                            {
                                tabla.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(f.IdFactura.ToString());
                                tabla.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(f.FechaFactura.ToString("dd/MM/yyyy"));
                                tabla.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(f.NombreCliente);
                                tabla.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(f.NumeroHabitacion.ToString());
                                tabla.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).AlignRight().Text(f.Subtotal.ToString("N2"));
                                tabla.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).AlignRight().Text(f.Descuento.ToString("N2"));
                                tabla.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).AlignRight().Text(f.Impuesto.ToString("N2"));
                                tabla.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4).AlignRight().Text(f.Total.ToString("N2"));
                            }
                        });

                        columna.Item().PaddingTop(12).AlignRight().Text("Facturas: " + facturas.Count + "     Total facturado: " + facturas.Sum(f => f.Total).ToString("N2")).FontSize(12).Bold();
                    });

                    pagina.Footer().AlignCenter().Text(texto =>
                    {
                        texto.Span("Página ");
                        texto.CurrentPageNumber();
                    });
                });
            }).GeneratePdf(ruta);
        }

        public static void GenerarReporteFacturasExcel(List<Factura> facturas, string ruta)
        {
            using (XLWorkbook libro = new XLWorkbook())
            {
                IXLWorksheet hoja = libro.Worksheets.Add("Facturas");

                string[] titulos = { "No.", "Fecha", "Cliente", "Habitación", "Subtotal", "Descuento", "Impuesto", "Total" };

                for (int i = 0; i < titulos.Length; i++)
                {
                    hoja.Cell(1, i + 1).Value = titulos[i];
                }

                IXLRange encabezado = hoja.Range(1, 1, 1, titulos.Length);
                encabezado.Style.Font.Bold = true;
                encabezado.Style.Font.FontColor = XLColor.White;
                encabezado.Style.Fill.BackgroundColor = XLColor.FromHtml("#1F4E79");

                int fila = 2;

                foreach (Factura f in facturas)
                {
                    hoja.Cell(fila, 1).Value = f.IdFactura;
                    hoja.Cell(fila, 2).Value = f.FechaFactura.ToString("dd/MM/yyyy");
                    hoja.Cell(fila, 3).Value = f.NombreCliente;
                    hoja.Cell(fila, 4).Value = f.NumeroHabitacion;
                    hoja.Cell(fila, 5).Value = f.Subtotal;
                    hoja.Cell(fila, 6).Value = f.Descuento;
                    hoja.Cell(fila, 7).Value = f.Impuesto;
                    hoja.Cell(fila, 8).Value = f.Total;
                    fila++;
                }

                hoja.Cell(fila, 7).Value = "TOTAL";
                hoja.Cell(fila, 7).Style.Font.Bold = true;
                hoja.Cell(fila, 8).Value = facturas.Sum(f => f.Total);
                hoja.Cell(fila, 8).Style.Font.Bold = true;

                hoja.Range(2, 5, fila, 8).Style.NumberFormat.Format = "#,##0.00";
                hoja.Columns().AdjustToContents();

                libro.SaveAs(ruta);
            }
        }
    }
}
