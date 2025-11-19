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
        private void SetView_Click(object sender, RoutedEventArgs e)
        {
            string viewType = (sender as Button)?.Tag?.ToString();

            viewPort.ModelUpDirection = new Vector3D(0, 0, 1);

            const double CameraDistance = 1000;

            Point3D target = new Point3D(0, 0, 0);

            switch (viewType)
            {
                case "Iso":
                    Point3D isoPosition = new Point3D(CameraDistance, CameraDistance, CameraDistance);

                    Vector3D isoLookDirection = target - isoPosition;

                    viewPort.SetView(isoPosition, isoLookDirection, viewPort.ModelUpDirection, 0);
                    break;

                case "Plan":
                    viewPort.SetView(new Point3D(0, 0, CameraDistance), new Vector3D(0, 0, -1), new Vector3D(0, 1, 0), 0);
                    break;

                case "Profile":
                    viewPort.SetView(new Point3D(0, CameraDistance, 0), new Vector3D(0, -1, 0), viewPort.ModelUpDirection, 0);
                    break;

                case "Body":
                    viewPort.SetView(new Point3D(CameraDistance, 0, 0), new Vector3D(-1, 0, 0), viewPort.ModelUpDirection, 0);
                    break;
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