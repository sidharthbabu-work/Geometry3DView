using HelixToolkit.Geometry;
using HelixToolkit.Wpf;
using System.Numerics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Geometry3DView
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private MeshGenerator meshGenerator;
        public bool IsSurfaceView { get; set; } = true;
        public MainWindow()
        {
            InitializeComponent();

            meshGenerator = new MeshGenerator(this.viewPort)
            {
                IsSurfaceView = true
            };

            meshGenerator.Opacity = OpacitySlider.Value;
            meshGenerator.InitializeAndLoadModel();
        }
        public void ToggleViewType(object sender, RoutedEventArgs e)
        {
        }
        // =========================================================================================
        // UI INTERACTION HANDLERS
        // =========================================================================================

        /// <summary>
        /// Handles the click events for view buttons (Iso, Plan, Profile, Body).
        /// </summary>
        private void ForcePerspectiveCamera()
        {
            // Force camera to Perspective
            if (viewPort.Camera is not PerspectiveCamera pc)
            {
                viewPort.Camera = new PerspectiveCamera
                {
                    Position = new Point3D(1000, 1000, 1000),
                    LookDirection = new Vector3D(-1, -1, -1),
                    UpDirection = new Vector3D(0, 0, 1),
                    FieldOfView = 45
                };
            }

            // Ensure zooming is enabled
            if (viewPort.CameraController != null)
            {
                viewPort.CameraController.IsZoomEnabled = true;
                viewPort.CameraController.IsChangeFieldOfViewEnabled = true;
                viewPort.CameraController.IsRotationEnabled = true;
                viewPort.CameraController.IsPanEnabled = true;
            }
        }

        private void SetView_Click(object sender, RoutedEventArgs e)
        {
            string viewType = (sender as Button)?.Tag?.ToString();

            ForcePerspectiveCamera();

            const double CameraDistance = 1000;
            Point3D target = new Point3D(0, 0, 0);

            switch (viewType)
            {
                case "Iso":
                    {
                        Point3D position = new Point3D(CameraDistance, CameraDistance, CameraDistance);
                        Vector3D look = target - position;

                        viewPort.SetView(position, look, new Vector3D(0, 0, 1), 0);
                        break;
                    }

                case "Plan": // TOP
                    {
                        Point3D position = new Point3D(0, 0, CameraDistance);
                        Vector3D look = target - position;

                        viewPort.SetView(position, look, new Vector3D(0, 1, 0), 0);
                        break;
                    }

                case "Profile": // SIDE
                    {
                        Point3D position = new Point3D(0, CameraDistance, 0);
                        Vector3D look = target - position;

                        viewPort.SetView(position, look, new Vector3D(0, 0, 1), 0);
                        break;
                    }

                case "Body": // FRONT
                    {
                        Point3D position = new Point3D(CameraDistance, 0, 0);
                        Vector3D look = target - position;

                        viewPort.SetView(position, look, new Vector3D(0, 0, 1), 0);
                        break;
                    }
            }
        }
        private void OpacitySlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if(meshGenerator != null)
            {
                double opacity = OpacitySlider.Value;
                meshGenerator.Opacity = opacity;
                meshGenerator.InitializeAndLoadModel();
            }
        }
        private void WireframeToggle_Checked(object sender, RoutedEventArgs e)
        {
            if(meshGenerator != null)
            {
                meshGenerator.IsSurfaceView = !meshGenerator.IsSurfaceView;
                meshGenerator.InitializeAndLoadModel();
            }
        }
    }
}