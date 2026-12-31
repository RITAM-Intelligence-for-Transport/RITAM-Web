using NetTopologySuite.Geometries;

namespace RITAM.Domain.Entities
{
    public class Stop
    {
        public int Id { get; set; }

        public required string Name { get; set; }

        /// <summary>
        /// WGS 84 (SRID 4326) position. X is longitude and Y is latitude, both in degrees:
        /// <c>new Point(longitude, latitude) { SRID = 4326 }</c>.
        /// </summary>
        public required Point Location { get; set; }
    }
}
