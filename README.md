# The Hunter — After the Flood

## Open on a second computer

Copy the complete project folder or clone this private repository. Install Unity 6000.0.85f2 and Windows Build Support in Unity Hub. In Hub choose Add project from disk and select the folder containing Assets, Packages and ProjectSettings. Open Assets/Scenes/Jungle.unity and press Play.

Signing in to Unity Hub alone does not copy this project. Git stores source and assets. Machine-local PlayerPrefs such as saves, coins and graphics settings are separate.

## Settings

Laptop renders at 1280 × 720, Balanced at 1920 × 1080, and Ultra at 3840 × 2160 in the Windows player. A lower-resolution monitor scales down Ultra. The editor uses the Game view dimensions. Try Balanced on a laptop, and use Laptop if needed.

## Story

Move with WASD or arrows. Press E at gold markers. At the two decisions, use the mouse or choose G to give up the payment and E to keep it. The story has four endings. Choices persist through checkpoints and reset on replay. More controls are in Assets/Documentation/FieldGuide.txt.

## Verification

From Tests run dotnet run using .NET 8. Tests/Results.txt records the latest simulation results. Credits.txt lists asset sources. Generated builds and Unity caches are excluded from Git.
