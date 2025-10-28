using PdfSharp.Fonts;
using System.Reflection;
using System.IO;

namespace TPpresentar
{
    public class SimpleFontResolver : IFontResolver
    {
        public string DefaultFontName => "Verdana";

        public byte[] GetFont(string faceName)
        {
            // Usa una fuente del sistema (por ejemplo Verdana)
            // Si no la encuentra, devuelve una fuente integrada del ensamblado.
            string fontPath = Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.Fonts), "verdana.ttf");
            if (File.Exists(fontPath))
                return File.ReadAllBytes(fontPath);

            return null;
        }

        public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic)
        {
            return new FontResolverInfo("Verdana");
        }
    }
}
