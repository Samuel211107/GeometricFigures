namespace Geometry
{
    public abstract class GeometryFigure
    {

        protected GeometryFigure(string name)
        {
            Name = name;
        }
        public string Name { get; set; } = null!;

        public abstract double GetArea();
        public abstract double GetPerimeter();

        public override string ToString()
        {
            return $"{Name,-15} => Area.....: {GetArea(),15:N5}   Perimiter: {GetPerimeter(),15:N5}";
        }

    }
}
