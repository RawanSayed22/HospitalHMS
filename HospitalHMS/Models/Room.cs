using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalHMS.Models
{
    /// <summary>
    /// Represents a hospital room. This struct is immutable.
    /// </summary>
    public struct Room
    {
        public int RoomNumber { get; }
        public RoomType Type { get; }
        public bool IsOccupied { get; }

        /// <summary>
        /// Initializes a new Room with a room number, type, and occupancy status.
        /// </summary>
        public Room(int roomNumber, RoomType type, bool isOccupied = false)
        {
            RoomNumber = roomNumber;
            Type = type;
            IsOccupied = isOccupied;
        }

        /// <summary>
        /// Books the room and returns a new Room instance marked as occupied.
        /// </summary>
        public Room Book()
        {
            return new Room(RoomNumber, Type, true);
        }

        /// <summary>
        /// Releases the room and returns a new Room instance marked as available.
        /// </summary>
        public Room Release()
        {
            return new Room(RoomNumber, Type, false);
        }

        /// <summary>
        /// Returns a string representation of the room details.
        /// </summary>
        public override string ToString()
        {
            return $"Room {RoomNumber} - {Type} - {(IsOccupied ? "Occupied" : "Available")}";
        }
    }
}

