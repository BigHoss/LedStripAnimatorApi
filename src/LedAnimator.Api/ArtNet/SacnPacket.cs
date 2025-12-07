using System.Text;

namespace LedAnimator.Api.ArtNet;

/// <summary>
/// sACN (E1.31) DMX packet builder.
/// </summary>
public static class SacnPacket
{
    private static readonly byte[] AcnPacketIdentifier =
    [
        0x41, 0x53, 0x43, 0x2D, 0x45, 0x31, 0x2E, 0x31, 0x37, 0x00, 0x00, 0x00
    ];

    private const int RootLayerSize = 38;
    private const int FramingLayerSize = 77;
    private const int DmpLayerSize = 523; // 11 + 512

    /// <summary>
    /// Creates a sACN (E1.31) DMX packet.
    /// </summary>
    /// <param name="universe">Universe number (1-63999)</param>
    /// <param name="dmxData">DMX channel data (up to 512 bytes)</param>
    /// <param name="sourceName">Source name (up to 64 characters)</param>
    /// <param name="priority">Priority (0-200, default 100)</param>
    /// <param name="sequence">Sequence number</param>
    /// <param name="cid">Component ID (UUID)</param>
    public static byte[] CreateDmxPacket(
        int universe,
        byte[] dmxData,
        string sourceName = "LedAnimator",
        byte priority = 100,
        byte sequence = 0,
        Guid? cid = null)
    {
        var componentId = cid ?? Guid.NewGuid();
        var dataLength = Math.Min(dmxData.Length, 512);
        var packet = new byte[126 + dataLength];

        var offset = 0;

        // Root Layer
        // Preamble Size (2 bytes)
        packet[offset++] = 0x00;
        packet[offset++] = 0x10;

        // Post-amble Size (2 bytes)
        packet[offset++] = 0x00;
        packet[offset++] = 0x00;

        // ACN Packet Identifier (12 bytes)
        Array.Copy(AcnPacketIdentifier, 0, packet, offset, 12);
        offset += 12;

        // Flags and Length (2 bytes)
        var rootLength = 22 + FramingLayerSize - 10 + 11 + dataLength;
        packet[offset++] = (byte)(0x70 | ((rootLength >> 8) & 0x0F));
        packet[offset++] = (byte)(rootLength & 0xFF);

        // Vector (4 bytes) - VECTOR_ROOT_E131_DATA
        packet[offset++] = 0x00;
        packet[offset++] = 0x00;
        packet[offset++] = 0x00;
        packet[offset++] = 0x04;

        // CID (16 bytes)
        var cidBytes = componentId.ToByteArray();
        Array.Copy(cidBytes, 0, packet, offset, 16);
        offset += 16;

        // Framing Layer
        // Flags and Length (2 bytes)
        var framingLength = 11 + 64 + 2 + 4 + 2 + 11 + dataLength;
        packet[offset++] = (byte)(0x70 | ((framingLength >> 8) & 0x0F));
        packet[offset++] = (byte)(framingLength & 0xFF);

        // Vector (4 bytes) - VECTOR_E131_DATA_PACKET
        packet[offset++] = 0x00;
        packet[offset++] = 0x00;
        packet[offset++] = 0x00;
        packet[offset++] = 0x02;

        // Source Name (64 bytes)
        var sourceNameBytes = Encoding.UTF8.GetBytes(sourceName);
        Array.Copy(sourceNameBytes, 0, packet, offset, Math.Min(sourceNameBytes.Length, 63));
        offset += 64;

        // Priority (1 byte)
        packet[offset++] = priority;

        // Synchronization Address (2 bytes)
        packet[offset++] = 0x00;
        packet[offset++] = 0x00;

        // Sequence Number (1 byte)
        packet[offset++] = sequence;

        // Options (1 byte)
        packet[offset++] = 0x00;

        // Universe (2 bytes)
        packet[offset++] = (byte)((universe >> 8) & 0xFF);
        packet[offset++] = (byte)(universe & 0xFF);

        // DMP Layer
        // Flags and Length (2 bytes)
        var dmpLength = 11 + dataLength;
        packet[offset++] = (byte)(0x70 | ((dmpLength >> 8) & 0x0F));
        packet[offset++] = (byte)(dmpLength & 0xFF);

        // Vector (1 byte) - VECTOR_DMP_SET_PROPERTY
        packet[offset++] = 0x02;

        // Address Type & Data Type (1 byte)
        packet[offset++] = 0xA1;

        // First Property Address (2 bytes)
        packet[offset++] = 0x00;
        packet[offset++] = 0x00;

        // Address Increment (2 bytes)
        packet[offset++] = 0x00;
        packet[offset++] = 0x01;

        // Property value count (2 bytes)
        var propertyCount = dataLength + 1;
        packet[offset++] = (byte)((propertyCount >> 8) & 0xFF);
        packet[offset++] = (byte)(propertyCount & 0xFF);

        // Start Code (1 byte)
        packet[offset++] = 0x00;

        // DMX Data
        Array.Copy(dmxData, 0, packet, offset, dataLength);

        return packet;
    }
}
