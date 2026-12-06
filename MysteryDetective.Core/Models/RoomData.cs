
using System.Collections.Generic;

namespace MysteryDetective.Core.Models
{
    public class RoomData
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public List<DoorData> Doors { get; set; }
    }
}
