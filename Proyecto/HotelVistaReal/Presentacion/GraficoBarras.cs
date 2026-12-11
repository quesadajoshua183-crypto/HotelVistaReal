namespace HotelVistaReal.Presentacion
{
    // Panel que se redibuja solo al cambiar de tamaño y sin parpadeos (se usa para los gráficos)
    public class PanelGrafico : Panel
    {
        public PanelGrafico()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }
    }

    // Dibuja un gráfico de barras sencillo con GDI+ (sin paquetes externos)
    public static class GraficoBarras
    {
        public static void Dibujar(Graphics g, Rectangle area, string titulo, List<string> etiquetas, List<decimal> valores, Color colorBarra)
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using (Font fuenteTitulo = new Font("Segoe UI", 12F, FontStyle.Bold))
            using (Font fuente = new Font("Segoe UI", 9F))
            using (Brush pincelTexto = new SolidBrush(Color.FromArgb(60, 60, 60)))
            using (Brush pincelBarra = new SolidBrush(colorBarra))
            using (Pen lapizEje = new Pen(Color.Silver))
            {
                g.DrawString(titulo, fuenteTitulo, pincelTexto, area.X + 12, area.Y + 10);

                if (valores.Count == 0)
                {
                    g.DrawString("Sin datos para mostrar", fuente, pincelTexto, area.X + 12, area.Y + 50);
                    return;
                }

                int margenLateral = 20;
                int margenSuperior = 50;
                int margenInferior = 40;

                int anchoUtil = area.Width - (margenLateral * 2);
                int altoUtil = area.Height - margenSuperior - margenInferior;

                if (anchoUtil <= 0 || altoUtil <= 30)
                {
                    return;
                }

                decimal maximo = valores.Max();

                if (maximo <= 0)
                {
                    maximo = 1;
                }

                int anchoColumna = anchoUtil / valores.Count;
                int baseY = area.Y + margenSuperior + altoUtil;

                g.DrawLine(lapizEje, area.X + margenLateral, baseY, area.X + margenLateral + anchoUtil, baseY);

                for (int i = 0; i < valores.Count; i++)
                {
                    int alto = (int)(valores[i] / maximo * (altoUtil - 25));
                    int anchoBarra = anchoColumna * 2 / 3;
                    int x = area.X + margenLateral + (i * anchoColumna) + (anchoColumna / 6);

                    g.FillRectangle(pincelBarra, x, baseY - alto, anchoBarra, alto);

                    string textoValor = valores[i].ToString("N0");
                    SizeF tamanoValor = g.MeasureString(textoValor, fuente);
                    g.DrawString(textoValor, fuente, pincelTexto, x + ((anchoBarra - tamanoValor.Width) / 2), baseY - alto - 20);

                    SizeF tamanoEtiqueta = g.MeasureString(etiquetas[i], fuente);
                    g.DrawString(etiquetas[i], fuente, pincelTexto, x + ((anchoBarra - tamanoEtiqueta.Width) / 2), baseY + 8);
                }
            }
        }
    }
}
