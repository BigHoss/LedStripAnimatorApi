using LedAnimator.Shared.Enums;

namespace LedAnimator.Shared.DTOs;

public record EffectDto
{
    public int Id { get; init; }
    public required string Name { get; init; }
    public EffectType EffectType { get; init; }
    public EffectTarget Target { get; init; }
    public string PrimaryColor { get; init; } = "#FFFFFF";
    public string? SecondaryColor { get; init; }
    public string? TertiaryColor { get; init; }
    public byte Brightness { get; init; }
    public double Speed { get; init; }
    public byte Intensity { get; init; }
    public bool Mirror { get; init; }
    public bool Reverse { get; init; }
    public string? CustomParameters { get; init; }
    public string? Description { get; init; }
}

public record CreateEffectDto
{
    public required string Name { get; init; }
    public EffectType EffectType { get; init; }
    public EffectTarget Target { get; init; } = EffectTarget.Device;
    public string PrimaryColor { get; init; } = "#FFFFFF";
    public string? SecondaryColor { get; init; }
    public string? TertiaryColor { get; init; }
    public byte Brightness { get; init; } = 255;
    public double Speed { get; init; } = 1.0;
    public byte Intensity { get; init; } = 128;
    public bool Mirror { get; init; }
    public bool Reverse { get; init; }
    public string? CustomParameters { get; init; }
    public string? Description { get; init; }
}

public record UpdateEffectDto
{
    public string? Name { get; init; }
    public EffectType? EffectType { get; init; }
    public EffectTarget? Target { get; init; }
    public string? PrimaryColor { get; init; }
    public string? SecondaryColor { get; init; }
    public string? TertiaryColor { get; init; }
    public byte? Brightness { get; init; }
    public double? Speed { get; init; }
    public byte? Intensity { get; init; }
    public bool? Mirror { get; init; }
    public bool? Reverse { get; init; }
    public string? CustomParameters { get; init; }
    public string? Description { get; init; }
}
