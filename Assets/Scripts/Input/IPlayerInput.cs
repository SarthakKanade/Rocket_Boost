// METADATA file_path: Assets/Scripts/Input/IPlayerInput.cs
namespace RocketBoost.Input
{
    public interface IPlayerInput
    {
        bool IsThrusting { get; }
        float RotationValue { get; }
    }
}
