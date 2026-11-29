namespace Fletch.Rendering.Model.TextureData
{
    internal readonly struct TextureData
    {
        public int Width { get; }
        
        public int Height { get; }
        
        public byte[] Data { get; }

        public TextureData(int width, int height, byte[] data)
        {
            Width = width;
            Height = height;
            Data = data;
        }
    }
}
