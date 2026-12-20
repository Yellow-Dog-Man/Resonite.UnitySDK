using NUnit.Framework;
using UnityEngine;

namespace ResoniteSDK.Tests
{
    public class MeshConversionTests
    {
        UnityEngine.Mesh _mesh;

        [SetUp]
        public void CreateMesh()
        {
            _mesh = new UnityEngine.Mesh();
            _mesh.vertices = new[] { new Vector3(0, 0, 0), new Vector3(1, 0, 0), new Vector3(0, 1, 0), new Vector3(1, 1, 0) };
            _mesh.normals = new[] { Vector3.back, Vector3.back, Vector3.back, Vector3.back };
            _mesh.tangents = new[] { new Vector4(1, 0, 0, 1), new Vector4(1, 0, 0, 1), new Vector4(1, 0, 0, -1), new Vector4(1, 0, 0, -1) };
            _mesh.uv = new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1) };
            _mesh.uv2 = new[] { new Vector2(0.25f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.75f, 0.5f), new Vector2(1f, 0.5f) };
            _mesh.colors = new[] { Color.red, Color.green, Color.blue, Color.white };
            _mesh.subMeshCount = 2;
            _mesh.SetTriangles(new[] { 0, 2, 1 }, 0);
            _mesh.SetTriangles(new[] { 1, 2, 3 }, 1);
        }

        [TearDown]
        public void DestroyMesh()
        {
            Object.DestroyImmediate(_mesh);
        }

        [Test]
        public void VertexCountAndPositionsAreCopied()
        {
            var data = MeshConverter.ConvertMesh(_mesh);

            Assert.AreEqual(4, data.VertexCount);
            Assert.AreEqual(1f, data.Positions[3].x);
            Assert.AreEqual(1f, data.Positions[3].y);
            Assert.AreEqual(0f, data.Positions[3].z);
        }

        [Test]
        public void NormalsAndTangentsAreCopiedIncludingHandedness()
        {
            var data = MeshConverter.ConvertMesh(_mesh);

            Assert.IsTrue(data.HasNormals);
            Assert.IsTrue(data.HasTangents);
            Assert.AreEqual(-1f, data.Normals[0].z);
            Assert.AreEqual(1f, data.Tangents[0].w);
            Assert.AreEqual(-1f, data.Tangents[3].w);
        }

        [Test]
        public void ColorsAreCopied()
        {
            var data = MeshConverter.ConvertMesh(_mesh);

            Assert.IsTrue(data.HasColors);
            Assert.AreEqual(1f, data.Colors[0].r);
            Assert.AreEqual(1f, data.Colors[1].g);
            Assert.AreEqual(1f, data.Colors[2].b);
        }

        [Test]
        public void BothUvChannelsAreCopiedInOrder()
        {
            var data = MeshConverter.ConvertMesh(_mesh);

            Assert.AreEqual(2, data.UV_Channel_Dimensions.Count);
            Assert.AreEqual(1f, data.AccessUV_2D(0)[3].x);
            Assert.AreEqual(1f, data.AccessUV_2D(0)[3].y);
            Assert.AreEqual(0.75f, data.AccessUV_2D(1)[2].x);
            Assert.AreEqual(0.5f, data.AccessUV_2D(1)[2].y);
        }

        [Test]
        public void MissingMiddleUvChannelIsPaddedWithZeroDimensions()
        {
            _mesh.uv2 = null;
            _mesh.uv3 = new[] { Vector2.zero, Vector2.one, Vector2.zero, Vector2.one };

            var data = MeshConverter.ConvertMesh(_mesh);

            CollectionAssert.AreEqual(new[] { 2, 0, 2 }, data.UV_Channel_Dimensions);
        }

        [Test]
        public void SubmeshesKeepTheirOwnIndices()
        {
            var data = MeshConverter.ConvertMesh(_mesh);

            Assert.AreEqual(2, data.Submeshes.Count);
            Assert.AreEqual(1, ((ResoniteLink.TriangleSubmeshRawData)data.Submeshes[0]).TriangleCount);
            Assert.AreEqual(0, data.Submeshes[0].Indices[0]);
            Assert.AreEqual(2, data.Submeshes[0].Indices[1]);
            Assert.AreEqual(1, data.Submeshes[0].Indices[2]);
            Assert.AreEqual(3, data.Submeshes[1].Indices[2]);
        }

        [Test]
        public void MeshWithoutBindPosesHasNoBoneWeights()
        {
            var data = MeshConverter.ConvertMesh(_mesh);

            Assert.AreEqual(0, data.BoneWeightCount);
        }

        [Test]
        public void BoneWeightsAndBindPosesAreCopied()
        {
            _mesh.boneWeights = new[]
            {
                new BoneWeight { boneIndex0 = 0, weight0 = 1f },
                new BoneWeight { boneIndex0 = 0, weight0 = 0.5f, boneIndex1 = 1, weight1 = 0.5f },
                new BoneWeight { boneIndex0 = 1, weight0 = 0.75f, boneIndex1 = 0, weight1 = 0.25f },
                new BoneWeight { boneIndex0 = 1, weight0 = 1f },
            };
            _mesh.bindposes = new[] { Matrix4x4.identity, Matrix4x4.Translate(new Vector3(0, -1, 0)) };

            var data = MeshConverter.ConvertMesh(_mesh);

            Assert.AreEqual(4, data.BoneWeightCount);
            Assert.AreEqual(2, data.Bones.Count);
            Assert.AreEqual(1, data.BoneWeights[4 + 1].BoneIndex);
            Assert.AreEqual(0.5f, data.BoneWeights[4 + 1].Weight);
            Assert.AreEqual(0.75f, data.BoneWeights[8].Weight);
            Assert.AreEqual(0, data.BoneWeights[8 + 1].BoneIndex);
        }

        [Test]
        public void BlendShapeFramesAndDeltasAreCopied()
        {
            var deltas = new[] { new Vector3(0, 0, 0.5f), Vector3.zero, Vector3.zero, new Vector3(0, 0, -0.25f) };
            var noDeltas = new Vector3[4];
            _mesh.AddBlendShapeFrame("Smile", 50f, deltas, noDeltas, noDeltas);
            _mesh.AddBlendShapeFrame("Smile", 100f, deltas, noDeltas, noDeltas);

            var data = MeshConverter.ConvertMesh(_mesh);

            Assert.AreEqual(1, data.BlendShapes.Count);
            Assert.AreEqual("Smile", data.BlendShapes[0].Name);
            Assert.AreEqual(2, data.BlendShapes[0].Frames.Count);
            Assert.AreEqual(50f, data.BlendShapes[0].Frames[0].Position);
            Assert.AreEqual(100f, data.BlendShapes[0].Frames[1].Position);
            Assert.AreEqual(0.5f, data.BlendShapes[0].Frames[1].PositionDeltas[0].z);
            Assert.AreEqual(-0.25f, data.BlendShapes[0].Frames[1].PositionDeltas[3].z);
        }
    }
}
