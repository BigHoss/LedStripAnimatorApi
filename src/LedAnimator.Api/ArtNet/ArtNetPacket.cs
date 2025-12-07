namespace LedAnimator.Api.ArtNet;

/// <summary>
/// Art-Net DMX packet builder following Art-Net 4 specification.
/// </summary>
public static class ArtNetPacket
{
    private static readonly byte[] ArtNetHeader = "Art-Net\0"u8.ToArray();
    private const ushort OpCodeDmx = 0x5000;
    private const ushort ProtocolVersion = 14;

    /// <summary>
    /// Creates an Art-Net DMX packet.
    /// </summary>
    /// <param name="universe">Universe number (0-32767)</param>
    /// <param name="dmxData">DMX channel data (up to 512 bytes)</param>
    /// <param name="sequence">Sequence number for packet ordering (0 = disabled)</param>
    public static byte[] CreateDmxPacket(int universe, byte[] dmxData, byte sequence = 0)
    {
        var length = Math.Min(dmxData.Length, 512);
        // Ensure even length
        if (length % 2 != 0) length++;

        var packet = new byte[18 + length];

        // Art-Net header (8 bytes)
        Array.Copy(ArtNetHeader, packet, 8);

        // OpCode (2 bytes, little-endian)
        packet[8] = (byte)(OpCodeDmx & 0xFF);
        packet[9] = (byte)(OpCodeDmx >> 8);

        // Protocol version (2 bytes, big-endian)
        packet[10] = (byte)(ProtocolVersion >> 8);
        packet[11] = (byte)(ProtocolVersion & 0xFF);

        // Sequence (1 byte)
        packet[12] = sequence;

        // Physical port (1 byte)
        packet[13] = 0;

        // Universe (2 bytes, little-endian)
        packet[14] = (byte)(universe & 0xFF);
        packet[15] = (byte)(universe >> 8);

        // Length (2 bytes, big-endian)
        packet[16] = (byte)(length >> 8);
        packet[17] = (byte)(length & 0xFF);

        // DMX data
        Array.Copy(dmxData, 0, packet, 18, Math.Min(dmxData.Length, length));

        return packet;
    }
}
