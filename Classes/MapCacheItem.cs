namespace ExileMaps_POE1
{
    public class MapCacheItem
    {
        public int Id { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public string Title { get; set; }
        public int Tier { get; set; }
        public bool Bonus { get; set; }
        public string Boss { get; set; }
        public double DensityScore { get; set; }
        public double LayoutScore { get; set; }
        public double DivCardScore { get; set; }
        public string Color { get; set; }
        public bool Favorited { get; set; }
    }
}
