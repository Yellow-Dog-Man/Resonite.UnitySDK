using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace ResoniteSDK.Tests
{
    public class TextureConversionTests
    {
        const int Size = 8;
        const int Half = Size / 2;
        const float LosslessTolerance = 0.01f;
        const float CompressedTolerance = 0.06f;

        UnityEngine.Texture2D _texture;

        [TearDown]
        public void DestroyTexture()
        {
            Object.DestroyImmediate(_texture);
        }

        // Solid 4x4 quadrants survive block compression, so only the layout can differ.
        UnityEngine.Texture2D MakeQuadrants(TextureFormat compressedFormat, bool makeNonReadable)
        {
            var texture = new UnityEngine.Texture2D(Size, Size, TextureFormat.RGBA32, true, true);
            var pixels = new Color32[Size * Size];
            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    bool top = y >= Half;
                    bool left = x < Half;
                    pixels[y * Size + x] = top ? (left ? new Color32(255, 0, 0, 255) : new Color32(0, 255, 0, 255))
                                               : (left ? new Color32(0, 0, 255, 255) : new Color32(255, 255, 255, 255));
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(true);
            if (compressedFormat != TextureFormat.RGBA32)
                EditorUtility.CompressTexture(texture, compressedFormat, TextureCompressionQuality.Best);
            texture.Apply(false, makeNonReadable);
            return texture;
        }

        static void AssertPixel(ResoniteLink.ImportTexture2DRawData data, int x, int topRow, Color expected, float tolerance, string where)
        {
            var actual = data.AccessRawData()[x, topRow];
            Assert.AreEqual(expected.r, actual.r / 255f, tolerance, where + " red");
            Assert.AreEqual(expected.g, actual.g / 255f, tolerance, where + " green");
            Assert.AreEqual(expected.b, actual.b / 255f, tolerance, where + " blue");
        }

        static void AssertQuadrants(ResoniteLink.ImportTexture2DRawData data, float tolerance)
        {
            Assert.AreEqual(Size, data.Width);
            Assert.AreEqual(Size, data.Height);
            AssertPixel(data, 1, 1, Color.red, tolerance, "top left");
            AssertPixel(data, Size - 2, 1, Color.green, tolerance, "top right");
            AssertPixel(data, 1, Size - 2, Color.blue, tolerance, "bottom left");
            AssertPixel(data, Size - 2, Size - 2, Color.white, tolerance, "bottom right");
        }

        [Test]
        public void ReadableTextureKeepsItsLayoutTopRowFirst()
        {
            _texture = MakeQuadrants(TextureFormat.RGBA32, false);

            var data = (ResoniteLink.ImportTexture2DRawData)Texture2DConverter.ConvertTexture2D(_texture, false);

            AssertQuadrants(data, LosslessTolerance);
        }

        [TestCase(TextureFormat.DXT1)]
        [TestCase(TextureFormat.DXT5)]
        [TestCase(TextureFormat.DXT5Crunched)]
        public void NonReadableCompressedTextureConvertsToTheSameLayout(TextureFormat format)
        {
            _texture = MakeQuadrants(format, true);
            Assert.IsFalse(_texture.isReadable);

            var data = (ResoniteLink.ImportTexture2DRawData)Texture2DConverter.ConvertTexture2D(_texture, false);

            AssertQuadrants(data, CompressedTolerance);
        }

        [Test]
        public void ConvertingNonReadableTextureLeavesItNonReadable()
        {
            _texture = MakeQuadrants(TextureFormat.DXT5, true);

            Texture2DConverter.ConvertTexture2D(_texture, false);

            Assert.IsFalse(_texture.isReadable);
        }
    }
}
