using SharpVoronoiLib;

namespace VoronoiStippling
{
    internal class VoronoiDiagram
    {
        /// <summary> Voronoi sites (= generators) </summary>
        public List<VoronoiSite> sites;
        /// <summary> Edges of the voronoi cells </summary>
        public List<VoronoiEdge>? edges;

        int width;
        int height;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="origSites"> Original location of the voronoi sites </param>
        public VoronoiDiagram(List<VoronoiSite> origSites, int width, int height)
        {
            // create a deep copy
            sites = new List<VoronoiSite>();
            for (int i = 0; i < origSites.Count; i++)
            {
                VoronoiSite curr = origSites[i];
                VoronoiSite ns = new VoronoiSite(curr.X, curr.Y);
                sites.Add(ns);
            }
            this.width = width;
            this.height = height;
        }

        /// <summary>
        /// Build voronoi diagram
        /// </summary>
        public void BuildDiagram()
        {
            edges = VoronoiPlane.TessellateOnce(sites, 0, 0, width, height);
        }

        /// <summary>
        /// Draw voronoi diagram
        /// </summary>
        /// <param name="g"> Graphics context </param>
        /// <param name="drawLines"> Draw the edges? </param>
        public void DrawDiagram(Graphics g, bool drawLines)
        {
            for (int i = 0; i < sites.Count; i++)
                g.FillEllipse(Brushes.Black, (float)sites[i].X - 2, (float)sites[i].Y - 2, 4, 4);

            if (drawLines)
            {
                for (int i = 0; i < edges.Count; i++)
                {
                    VoronoiEdge e = edges[i];
                    g.DrawLine(Pens.Turquoise, new Point((int)Math.Round(e.Start.X), (int)Math.Round(e.Start.Y)), new Point((int)Math.Round(e.End.X), (int)Math.Round(e.End.Y)));
                }
            }
        }

    }
}
