namespace KladSim.Models
{
    public class Crate
    {
        public Crate(CrateColor color, CrateType type, double x, double y)
        {
            Color = color;
            Type = type;
            X = x;
            Y = y;
        }

        public CrateColor Color { get; }
        public CrateType Type { get; }
        public double X { get; set; }
        public double Y { get; set; }
        public bool IsCarried { get; set; }
        public bool IsOnConveyor { get; set; } = true;
    }
}
