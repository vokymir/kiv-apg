using SharpVoronoiLib;

namespace VoronoiStippling
{
    internal class VoronoiStippling
    {
        // number of points
        int n;
        // background image
        Image background;
        // graphics context
        Graphics g;

        List<VoronoiSite>? origSites;
        VoronoiDiagram? diagram;

        // display with background
        bool withBG;
        // display with voronoi lines
        bool withLines;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="n"> Number of points </param>
        /// <param name="background"> Image in the background </param>
        /// <param name="canvas"> Display canvas </param>
        public VoronoiStippling(int n, Image background, Image canvas)
        {
            this.n = n;
            this.background = background;
            g = Graphics.FromImage(canvas);

            withBG = true;
            withLines = true;
        }

        /// <summary>
        /// Create initial points and voronoi diagram
        /// </summary>
        public void CreateInitialSetup()
        {
            // Generate n unique points
            origSites = CreateNUnique(n);
            
            // Create voronoi diagram
            diagram = new VoronoiDiagram(origSites, background.Width, background.Height);
            diagram.BuildDiagram();
        }

        /// <summary>
        /// Draw voronoi diagram and, if withBG is true, the background
        /// </summary>
        public void Draw()
        {
            g.Clear(Color.Transparent);
            if (withBG)
                g.DrawImage(background, 0, 0);
            diagram!.DrawDiagram(g, withLines);
        }

        /// <summary>
        /// Launch the stippling algorithm
        /// </summary>
        /// <param name="maxIt"> Maximum number of iterations </param>
        /// <param name="eps"> Iteration stops if change in energy lower than eps </param>
        /// <param name="funcDelegate"> Action performed each iteration </param>
        public void Stipple(int maxIt, double eps, Action funcDelegate)
        {
            LloydOptimizer lloyd = new LloydOptimizer(diagram!, background);

            double prevE = 0;
            double currE = 0;
            for (int i = 0; i < maxIt; i++)
            {
                lloyd.OptimizeDiagramStep();
                funcDelegate();
                Thread.Sleep(100);
                
                // energy evaluation
                if (eps > 0)
                {
                    currE = lloyd.LloydEnergy();
                    if (Math.Abs(currE - prevE) < eps)
                        break;
                }
                prevE = currE;
            }

        }

        /// <summary>
        /// Create n unique points
        /// </summary>
        /// <param name="n"> Number of points </param>
        private List<VoronoiSite> CreateNUnique(int n)
        {
            List<VoronoiSite> sites = new List<VoronoiSite>();

            // TODO
            // create n random voronoi sites
            // in the domain <0, background.Width>x<0, background.Height>
            // each point has to be unique!! (= no two points can have the same x and y coordinates)

            Random r = new Random();

            // throw new NotImplementedException();

            // the distribution of the points should copy the values in the background image
            // therefore we would like to add a new random point only if the brightness of the image is is lower than a certain threshold
            // - experiment with different threshold values
            // or use pobabilistic sampling
            // - spawn a point if random value is lower than (1-brightness)^(1.5)
            //      - if brightness in <0, 1> interval

            // example of voronoi site creation with the coordinates 10,10
            while (sites.Count < n)
            {
                var x = r.Next(background.Width);
                var y = r.Next(background.Height);
                if (sites.Contains(new VoronoiSite(x, y))) { continue; }
                var brightness = ((Bitmap)background).GetPixel(x, y).GetBrightness();
                var JUST_DO_IT = r.NextSingle() < MathF.Pow((1 - brightness), 1.5f);
                if (JUST_DO_IT)
                {
                    sites.Add(new VoronoiSite(x, y));
                }
            }

            return sites;
        }

        public void SwapDisplay()
        {
            withLines = !withLines;
            withBG = !withBG;
        }
    }
}
