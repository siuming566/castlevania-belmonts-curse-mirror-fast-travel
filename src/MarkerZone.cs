namespace MirrorFastTravel;

internal readonly record struct MarkerZone(string RoomId, int ZoneId)
{
    internal static bool CanTravel(bool mapEntered, bool saveEntered) => mapEntered && saveEntered;

    internal bool Matches(string roomId, int zoneId) => RoomId == roomId && ZoneId == zoneId;
}
