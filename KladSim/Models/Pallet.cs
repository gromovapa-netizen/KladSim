namespace KladSim.Models
{
    public class Pallet
    {
        public Pallet(CrateColor color, double left, double top, double width, double height)
        {
            Color = color;
            Left = left;
            Top = top;
            Width = width;
            Height = height;
        }

        public CrateColor Color { get; }
        public double Left { get; }
        public double Top { get; }
        public double Width { get; }
        public double Height { get; }

        public bool Contains(double x, double y)
        {
            return x >= Left && x <= Left + Width && y >= Top && y <= Top + Height;
        }
    }
}
