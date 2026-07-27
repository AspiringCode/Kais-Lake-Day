namespace LakeSafe.Kai.Editor
{
    public static class KaiWorldArtPaths
    {
        public const string EnvironmentTexture =
            "Assets/Kai/Art/ThirdParty/RetroPixelArt/Environment.png";
        public const string PathTexture =
            "Assets/Kai/Art/Original/Environment/LakePath.png";
        public const string TileFolder = "Assets/Kai/Art/Environment/Tiles";

        public static string Tile(string name) => $"{TileFolder}/{name}.asset";
    }
}
