using HelixToolkit.Geometry;
using HelixToolkit.Wpf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace Geometry3DView
{
    public class MeshGenerator
    {
        private readonly HelixViewport3D viewPort;
        public double Opacity = 1;

        public bool IsSurfaceView { get; set; } = true;

        public MeshGenerator(HelixViewport3D viewportControl)
        {
            this.viewPort = viewportControl;
        }

        public void InitializeAndLoadModel()
        {
            List<Part> parts = ReadModel.Model();

            var geometry = new GeometryData { Parts = parts };

            LoadGeometry(geometry);
        }

        private void LoadGeometry(GeometryData geometry)
        {
            viewPort.Children.Clear();
            viewPort.Children.Add(new DefaultLights());

            foreach (var part in geometry.Parts)
            {
                var random = new Random(part.Name.GetHashCode());
                var color = Color.FromRgb(
                    (byte)random.Next(80, 200),
                    (byte)random.Next(80, 200),
                    (byte)random.Next(80, 200));

                color.A = (byte)(255 * Opacity);

                var material = MaterialHelper.CreateMaterial(color);

                foreach (var component in part.Components)
                {
                    var meshBuilder = new MeshBuilder(false, false);
                    var wireframePoints = new List<Point3D>();

                    var allStations = component.Stations
                                          .OrderBy(s => s.X)
                                          .ToList();

                    if (!allStations.Any()) continue;

                    for (int i = 0; i < component.Stations.Count - 1; i++)
                    {
                        var s1 = component.Stations[i];
                        var s2 = component.Stations[i + 1];

                        if (s1.Points.Count > 0 && s2.Points.Count > 0)
                        {
                            // -----------------------------------------------------
                            // Fix for non-uniform station points: Resample to Max Count
                            // -----------------------------------------------------

                            int targetCount = Math.Max(s1.Points.Count, s2.Points.Count);

                            var s1ResampledPoints = GetResampledPoints(s1.Points, targetCount);
                            var s2ResampledPoints = GetResampledPoints(s2.Points, targetCount);

                            // Update 'count' to the new target count
                            var count = targetCount;

                            for (int j = 0; j < count; j++)
                            {
                                // Wireframe generation uses the resampled points
                                if (!IsSurfaceView && j < count - 1)
                                {
                                    // Station 1: Point j to j+1
                                    wireframePoints.Add(s1ResampledPoints[j]);
                                    wireframePoints.Add(s1ResampledPoints[j + 1]);

                                    // Station 2: Point j to j+1
                                    wireframePoints.Add(s2ResampledPoints[j]);
                                    wireframePoints.Add(s2ResampledPoints[j + 1]);

                                    // Cross-station (s1 to s2)
                                    wireframePoints.Add(s1ResampledPoints[j]);
                                    wireframePoints.Add(s2ResampledPoints[j]);
                                    wireframePoints.Add(s1ResampledPoints[j + 1]);
                                    wireframePoints.Add(s2ResampledPoints[j + 1]);
                                }

                                if (j < count - 1)
                                {
                                    // Quad generation uses the resampled points
                                    var p1 = s1ResampledPoints[j].ToVector3();
                                    var p2 = s1ResampledPoints[j + 1].ToVector3();
                                    var p3 = s2ResampledPoints[j].ToVector3();
                                    var p4 = s2ResampledPoints[j + 1].ToVector3();

                                    // Order is crucial for normal direction
                                    meshBuilder.AddQuad(p1, p2, p4, p3);
                                }
                            }
                        }
                    }

                    var mesh = meshBuilder.ToMesh().ToWndMeshGeometry3D();

                    if (IsSurfaceView)
                    {
                        var model = new GeometryModel3D(mesh, material)
                        {
                            BackMaterial = material
                        };
                        viewPort.Children.Add(new ModelVisual3D { Content = model });
                    }
                    else
                    {
                        viewPort.Children.Add(new LinesVisual3D
                        {
                            Points = new Point3DCollection(wireframePoints),
                            Thickness = 1.0,
                            Color = color
                        });
                    }
                }
            }
            //AddManualAxes();
        }
        /// <summary>
        /// Adds three LinesVisual3D manually to represent X, Y, and Z axes.
        /// </summary>
        private void AddManualAxes()
        {
            // A large extent calculated based on model size or a fixed large number.
            const double MaxAxisExtent = 200;

            // 1. X-Axis (Red)
            var xAxis = new LinesVisual3D // <-- CORRECTED: Must use LinesVisual3D
            {
                Points = new Point3DCollection { new Point3D(0, 0, 0), new Point3D(MaxAxisExtent, 0, 0) },
                Color = Colors.Red,
                Thickness = 1.0
            };

            // 2. Y-Axis (Green)
            var yAxis = new LinesVisual3D // <-- CORRECTED
            {
                Points = new Point3DCollection { new Point3D(0, 0, 0), new Point3D(0, MaxAxisExtent, 0) },
                Color = Colors.Green,
                Thickness = 1.0
            };

            // 3. Z-Axis (Blue)
            var zAxis = new LinesVisual3D // <-- CORRECTED
            {
                Points = new Point3DCollection { new Point3D(0, 0, 0), new Point3D(0, 0, MaxAxisExtent) },
                Color = Colors.Blue,
                Thickness = 1.0
            };

            // Add axes to the viewport
            viewPort.Children.Add(xAxis);
            viewPort.Children.Add(yAxis);
            viewPort.Children.Add(zAxis);

            // Optional: Add labels. If BillboardTextVisual3D is also missing, comment these out.
            // viewPort.Children.Add(new BillboardTextVisual3D { Text = "X", Position = new Point3D(MaxAxisExtent, 0, 0), Foreground = Brushes.Red });
            // viewPort.Children.Add(new BillboardTextVisual3D { Text = "Y", Position = new Point3D(0, MaxAxisExtent, 0), Foreground = Brushes.Green });
            // viewPort.Children.Add(new BillboardTextVisual3D { Text = "Z", Position = new Point3D(0, 0, MaxAxisExtent), Foreground = Brushes.Blue });
        }
        private List<Point3D> GetResampledPoints(List<Point3D> originalPoints, int targetCount)
        {
            if (originalPoints.Count == targetCount)
            {
                return originalPoints;
            }

            if (originalPoints.Count < 2 || targetCount < 2)
            {
                // Cannot resample if there are less than 2 points
                return originalPoints;
            }

            var resampledPoints = new List<Point3D>();
            // The ratio determines the step size for interpolation
            double stepRatio = (double)(originalPoints.Count - 1) / (targetCount - 1);

            for (int i = 0; i < targetCount; i++)
            {
                double originalIndex = i * stepRatio;
                int p1Index = (int)Math.Floor(originalIndex);
                int p2Index = (int)Math.Ceiling(originalIndex);

                if (p1Index >= originalPoints.Count - 1)
                {
                    // If we are at or past the last index, just use the last point
                    resampledPoints.Add(originalPoints.Last());
                }
                else
                {
                    // Linear interpolation between p1 and p2
                    var p1 = originalPoints[p1Index];
                    var p2 = originalPoints[p2Index];

                    double t = originalIndex - p1Index; // Interpolation factor (0 to 1)

                    double x = p1.X + (p2.X - p1.X) * t;
                    double y = p1.Y + (p2.Y - p1.Y) * t;
                    double z = p1.Z + (p2.Z - p1.Z) * t;

                    resampledPoints.Add(new Point3D(x, y, z));
                }
            }

            return resampledPoints;
        }
    }
}
