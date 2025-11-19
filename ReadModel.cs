using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Geometry3DView.MainWindow;
using System.Windows.Media.Media3D;
using System.IO;

namespace Geometry3DView
{
    public static class ReadModel
    {
        public static List<Part> Model()
        {
            List<Part> parts = new List<Part>();
            var Lines = File.ReadAllLines("Hull.txt");
            Part part = new Part();
            Component component = new Component();
            foreach (var item in Lines)
            {
                var ordinate = item.Split(',');
                if (ordinate[0].StartsWith("**"))
                {
                    if (component.Stations.Any())
                    {
                        part.Components.Add(component);
                    }
                    component = new Component() { Name = ordinate[0].Replace("**", ""), Stations = new List<Station>(), IsCenter = ordinate[1] == "C" };
                }
                else if (ordinate[0].StartsWith("*"))
                {
                    if (part.Components.Any())
                    {
                        parts.Add(part);
                    }
                    part = new Part() { Name = ordinate[0].Replace("*", ""), Components = new List<Component>() };
                }
                else
                {
                    if (component.Stations.Count == 0)
                    {
                        List<Point3D> point3Ds = new List<Point3D>();
                        point3Ds.Add(new Point3D(double.Parse(ordinate[0]), double.Parse(ordinate[1]), double.Parse(ordinate[2])));
                        component.Stations.Add(new Station() { X = double.Parse(ordinate[0]), Points = point3Ds });
                    }
                    else
                    {
                        if (component.Stations.Any(x => x.X == double.Parse(ordinate[0])))
                        {
                            component.Stations.FirstOrDefault(x => x.X == double.Parse(ordinate[0])).Points.Add(new Point3D(double.Parse(ordinate[0]), double.Parse(ordinate[1]), double.Parse(ordinate[2])));
                        }
                        else
                        {
                            List<Point3D> point3Ds = new List<Point3D>();
                            point3Ds.Add(new Point3D(double.Parse(ordinate[0]), double.Parse(ordinate[1]), double.Parse(ordinate[2])));
                            component.Stations.Add(new Station() { X = double.Parse(ordinate[0]), Points = point3Ds });
                        }
                    }
                }
            }
            part.Components.Add(component);
            parts.Add(part);
            return parts;
        }
    }
}
