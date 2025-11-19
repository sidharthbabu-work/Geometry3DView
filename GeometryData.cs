using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Media3D;

namespace Geometry3DView
{
    public class GeometryData
    {
        public List<Part> Parts { get; set; } = new();
    }

    public class Part
    {
        public string Name { get; set; }
        public List<Component> Components { get; set; } = new();
    }

    public class Component
    {
        public string Name { get; set; }
        public bool IsCenter { get; set; } = false;
        public List<Station> Stations { get; set; } = new();
    }

    public class Station
    {
        public double X { get; set; }
        public List<Point3D> Points { get; set; } = new();
    }
}
