using System.Net;
using System.Net.Sockets;
using LedAnimator.Shared.Enums;
using LedAnimator.Shared.Models;

namespace LedAnimator.Api.ArtNet;

/// <summary>
/// Sends LED data to WLED devices via Art-Net or sACN protocols.
/// </summary>
public class LedSender : IDisposable
{
    private readonly UdpClient _udpClient;
    private readonly ILogger<LedSender> _logger;
    private byte _sequence;
    private bool _disposed;

    public LedSender(ILogger<LedSender> logger)
    {
        _logger = logger;
        _udpClient = new UdpClient();
    }

    /// <summary>
    /// Sends pixel data to a device.
    /// </summary>
    /// <param name="device">Target device</param>
    /// <param name="pixels">RGB(W) pixel data</param>
    public async Task SendAsync(WledDevice device, byte[] pixels)
    {
        if (!device.IsEnabled) return;

        try
        {
            var endpoint = new IPEndPoint(IPAddress.Parse(device.IpAddress), device.Port);
            var orderedPixels = ReorderPixels(pixels, device.RgbConfiguration);

            // Split data into universes if needed (170 pixels per universe for RGB, 128 for RGBW)
            var bytesPerPixel = IsRgbw(device.RgbConfiguration) ? 4 : 3;
            var pixelsPerUniverse = 512 / bytesPerPixel;
            var totalPixels = orderedPixels.Length / bytesPerPixel;

            for (var i = 0; i < totalPixels; i += pixelsPerUniverse)
            {
                var universeOffset = i / pixelsPerUniverse;
                var pixelCount = Math.Min(pixelsPerUniverse, totalPixels - i);
                var dataLength = pixelCount * bytesPerPixel;

                var universeData = new byte[dataLength];
                Array.Copy(orderedPixels, i * bytesPerPixel, universeData, 0, dataLength);

                byte[] packet;
                if (device.Protocol == ProtocolType.ArtNet)
                {
                    packet = ArtNetPacket.CreateDmxPacket(
                        device.Universe + universeOffset,
                        universeData,
                        _sequence);
                }
                else
                {
                    packet = SacnPacket.CreateDmxPacket(
                        device.Universe + universeOffset,
                        universeData,
                        sequence: _sequence);
                }

                await _udpClient.SendAsync(packet, packet.Length, endpoint);
            }

            _sequence = (byte)((_sequence + 1) % 256);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send data to device {DeviceName} at {IpAddress}",
                device.Name, device.IpAddress);
            throw;
        }
    }

    /// <summary>
    /// Reorders RGB data based on device configuration.
    /// </summary>
    private static byte[] ReorderPixels(byte[] pixels, RgbConfiguration config)
    {
        var bytesPerPixel = IsRgbw(config) ? 4 : 3;
        var pixelCount = pixels.Length / bytesPerPixel;
        var result = new byte[pixels.Length];

        for (var i = 0; i < pixelCount; i++)
        {
            var srcOffset = i * bytesPerPixel;
            var dstOffset = i * bytesPerPixel;

            // Input is always RGB(W)
            var r = pixels[srcOffset];
            var g = pixels[srcOffset + 1];
            var b = pixels[srcOffset + 2];
            var w = bytesPerPixel == 4 ? pixels[srcOffset + 3] : (byte)0;

            switch (config)
            {
                case RgbConfiguration.RGB:
                case RgbConfiguration.RGBW:
                    result[dstOffset] = r;
                    result[dstOffset + 1] = g;
                    result[dstOffset + 2] = b;
                    break;
                case RgbConfiguration.RBG:
                case RgbConfiguration.RBGW:
                    result[dstOffset] = r;
                    result[dstOffset + 1] = b;
                    result[dstOffset + 2] = g;
                    break;
                case RgbConfiguration.GRB:
                case RgbConfiguration.GRBW:
                    result[dstOffset] = g;
                    result[dstOffset + 1] = r;
                    result[dstOffset + 2] = b;
                    break;
                case RgbConfiguration.GBR:
                case RgbConfiguration.GBRW:
                    result[dstOffset] = g;
                    result[dstOffset + 1] = b;
                    result[dstOffset + 2] = r;
                    break;
                case RgbConfiguration.BRG:
                case RgbConfiguration.BRGW:
                    result[dstOffset] = b;
                    result[dstOffset + 1] = r;
                    result[dstOffset + 2] = g;
                    break;
                case RgbConfiguration.BGR:
                case RgbConfiguration.BGRW:
                    result[dstOffset] = b;
                    result[dstOffset + 1] = g;
                    result[dstOffset + 2] = r;
                    break;
            }

            if (bytesPerPixel == 4)
            {
                result[dstOffset + 3] = w;
            }
        }

        return result;
    }

    private static bool IsRgbw(RgbConfiguration config) =>
        config is RgbConfiguration.RGBW or RgbConfiguration.RBGW or
                  RgbConfiguration.GRBW or RgbConfiguration.GBRW or
                  RgbConfiguration.BRGW or RgbConfiguration.BGRW;

    public void Dispose()
    {
        if (_disposed) return;
        _udpClient.Dispose();
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}
