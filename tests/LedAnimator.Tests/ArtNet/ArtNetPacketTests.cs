using LedAnimator.Api.ArtNet;
using Xunit;

namespace LedAnimator.Tests.ArtNet;

public class ArtNetPacketTests
{
    [Fact]
    public void CreateDmxPacket_HasCorrectHeader()
    {
        var dmxData = new byte[512];
        var packet = ArtNetPacket.CreateDmxPacket(0, dmxData);

        // Art-Net header
        Assert.Equal((byte)'A', packet[0]);
        Assert.Equal((byte)'r', packet[1]);
        Assert.Equal((byte)'t', packet[2]);
        Assert.Equal((byte)'-', packet[3]);
        Assert.Equal((byte)'N', packet[4]);
        Assert.Equal((byte)'e', packet[5]);
        Assert.Equal((byte)'t', packet[6]);
        Assert.Equal(0, packet[7]);
    }

    [Fact]
    public void CreateDmxPacket_HasCorrectOpCode()
    {
        var dmxData = new byte[512];
        var packet = ArtNetPacket.CreateDmxPacket(0, dmxData);

        // OpCode for DMX is 0x5000 (little-endian)
        Assert.Equal(0x00, packet[8]);
        Assert.Equal(0x50, packet[9]);
    }

    [Fact]
    public void CreateDmxPacket_HasCorrectProtocolVersion()
    {
        var dmxData = new byte[512];
        var packet = ArtNetPacket.CreateDmxPacket(0, dmxData);

        // Protocol version 14 (big-endian)
        Assert.Equal(0, packet[10]);
        Assert.Equal(14, packet[11]);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(255)]
    [InlineData(32767)]
    public void CreateDmxPacket_SetsUniverseCorrectly(int universe)
    {
        var dmxData = new byte[3];
        var packet = ArtNetPacket.CreateDmxPacket(universe, dmxData);

        // Universe is at bytes 14-15 (little-endian)
        var packetUniverse = packet[14] | (packet[15] << 8);
        Assert.Equal(universe, packetUniverse);
    }

    [Fact]
    public void CreateDmxPacket_SetsSequenceCorrectly()
    {
        var dmxData = new byte[3];
        var packet = ArtNetPacket.CreateDmxPacket(0, dmxData, 42);

        Assert.Equal(42, packet[12]);
    }

    [Fact]
    public void CreateDmxPacket_IncludesDmxData()
    {
        var dmxData = new byte[] { 255, 128, 64 };
        var packet = ArtNetPacket.CreateDmxPacket(0, dmxData);

        // DMX data starts at byte 18
        Assert.Equal(255, packet[18]);
        Assert.Equal(128, packet[19]);
        Assert.Equal(64, packet[20]);
    }

    [Fact]
    public void CreateDmxPacket_HasCorrectLength()
    {
        var dmxData = new byte[100];
        var packet = ArtNetPacket.CreateDmxPacket(0, dmxData);

        // Length is at bytes 16-17 (big-endian), should be even
        var length = (packet[16] << 8) | packet[17];
        Assert.Equal(100, length);

        // Total packet size: 18 header + 100 data
        Assert.Equal(118, packet.Length);
    }

    [Fact]
    public void CreateDmxPacket_EnsuresEvenLength()
    {
        var dmxData = new byte[99]; // Odd number
        var packet = ArtNetPacket.CreateDmxPacket(0, dmxData);

        var length = (packet[16] << 8) | packet[17];
        Assert.Equal(100, length); // Should be padded to even
    }
}
