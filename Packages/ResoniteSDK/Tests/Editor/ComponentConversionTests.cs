using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace ResoniteSDK.Tests
{
    public class ComponentConversionTests
    {
        GameObject _gameObject;
        readonly IConversionContext _context = StubConversionContext.Create();

        [SetUp]
        public void CreateGameObject()
        {
            _gameObject = new GameObject("ConversionTest");
        }

        [TearDown]
        public void DestroyGameObject()
        {
            Object.DestroyImmediate(_gameObject);
        }

        [TestCase(LightType.Point, Renderite.Shared.LightType.Point)]
        [TestCase(LightType.Spot, Renderite.Shared.LightType.Spot)]
        [TestCase(LightType.Directional, Renderite.Shared.LightType.Directional)]
        public void LightTypeIsMapped(LightType unityType, Renderite.Shared.LightType expected)
        {
            var unity = _gameObject.AddComponent<Light>();
            unity.type = unityType;
            var resonite = new FrooxEngine.Light();

            resonite.SetFrom(unity, _context);

            Assert.AreEqual(expected, resonite.LightType);
        }

        [TestCase(LightShadows.None, Renderite.Shared.ShadowType.None)]
        [TestCase(LightShadows.Hard, Renderite.Shared.ShadowType.Hard)]
        [TestCase(LightShadows.Soft, Renderite.Shared.ShadowType.Soft)]
        public void LightShadowsAreMapped(LightShadows unityShadows, Renderite.Shared.ShadowType expected)
        {
            var unity = _gameObject.AddComponent<Light>();
            unity.shadows = unityShadows;
            var resonite = new FrooxEngine.Light();

            resonite.SetFrom(unity, _context);

            Assert.AreEqual(expected, resonite.ShadowType);
        }

        [Test]
        public void SolidColliderIsStaticAndBlocksCharacters()
        {
            var unity = _gameObject.AddComponent<BoxCollider>();
            var resonite = new FrooxEngine.BoxCollider();

            resonite.SetFrom(unity);

            Assert.AreEqual(FrooxEngine.ColliderType.Static, resonite.Type);
            Assert.IsTrue(resonite.CharacterCollider);
        }

        [Test]
        public void TriggerColliderIsATriggerAndIgnoresCharacters()
        {
            var unity = _gameObject.AddComponent<BoxCollider>();
            unity.isTrigger = true;
            var resonite = new FrooxEngine.BoxCollider();

            resonite.SetFrom(unity);

            Assert.AreEqual(FrooxEngine.ColliderType.Trigger, resonite.Type);
            Assert.IsFalse(resonite.CharacterCollider);
        }

        [Test]
        public void ConvexMeshColliderRefusesTheNonConvexBinding()
        {
            var unity = _gameObject.AddComponent<MeshCollider>();
            unity.convex = true;

            Assert.Throws<System.InvalidOperationException>(() => new FrooxEngine.MeshCollider().SetFrom(unity, _context));
        }

        [Test]
        public void MutedAudioSourceIsSilentUntilUnmuted()
        {
            var unity = _gameObject.AddComponent<AudioSource>();
            unity.volume = 0.75f;
            unity.mute = true;
            var resonite = new FrooxEngine.AudioOutput();

            resonite.SetFrom(unity);
            Assert.AreEqual(0f, resonite.Volume);

            unity.mute = false;
            resonite.SetFrom(unity);
            Assert.AreEqual(0.75f, resonite.Volume);
        }

        [Test]
        public void CustomRolloffFallsBackToLogarithmicWithAWarning()
        {
            var unity = _gameObject.AddComponent<AudioSource>();
            unity.rolloffMode = AudioRolloffMode.Custom;
            var resonite = new FrooxEngine.AudioOutput();

            LogAssert.Expect(LogType.Warning, "Custom audio rolloff isn't currently supported");
            resonite.SetFrom(unity);

            Assert.AreEqual(Awwdio.AudioRolloffCurve.Logarithmic, resonite.RolloffMode);
        }

        [TestCase(UnityEngine.Rendering.ReflectionProbeMode.Baked, Renderite.Shared.ReflectionProbeType.Baked)]
        [TestCase(UnityEngine.Rendering.ReflectionProbeMode.Realtime, Renderite.Shared.ReflectionProbeType.Realtime)]
        [TestCase(UnityEngine.Rendering.ReflectionProbeMode.Custom, Renderite.Shared.ReflectionProbeType.OnChanges)]
        public void ReflectionProbeModeIsMapped(UnityEngine.Rendering.ReflectionProbeMode unityMode, Renderite.Shared.ReflectionProbeType expected)
        {
            var unity = _gameObject.AddComponent<ReflectionProbe>();
            unity.mode = unityMode;
            var resonite = new FrooxEngine.ReflectionProbe();

            resonite.SetFrom(unity, _context);

            Assert.AreEqual(expected, resonite.ProbeType);
        }

        [Test]
        public void ReflectionProbeWithEverythingCulledIsSkyboxOnly()
        {
            var unity = _gameObject.AddComponent<ReflectionProbe>();
            unity.cullingMask = 0;
            var resonite = new FrooxEngine.ReflectionProbe();

            resonite.SetFrom(unity, _context);

            Assert.IsTrue(resonite.SkyboxOnly);
        }
    }
}
