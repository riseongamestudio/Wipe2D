using System;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

namespace RiseOn.Wipe2D {
    /// <summary>Sprite geometry baked into its logical rect, independent of atlas packing.</summary>
    internal sealed class WipeSpriteData {
        public RenderTexture Alpha { get; }
        public Matrix4x4 TextureUVToMaskUV { get; }

        public WipeSpriteData(Sprite sprite, Material material, GraphicsFormat format, int maxSize) {
            var vertices = sprite.vertices;
            var uv = sprite.uv;
            var indices = sprite.triangles;
            var size = sprite.rect.size;
            var positions = new Vector3[vertices.Length];

            for (var i = 0; i < vertices.Length; i++) {
                positions[i] = (vertices[i] * sprite.pixelsPerUnit + sprite.pivot) / size;
            }

            TextureUVToMaskUV = Map(uv, positions, indices);

            var scale = maxSize > 0 ? Mathf.Min(1, maxSize / Mathf.Max(size.x, size.y)) : 1;
            Alpha = new RenderTexture(Mathf.Max(1, Mathf.RoundToInt(size.x * scale)), Mathf.Max(1, Mathf.RoundToInt(size.y * scale)), 0, format) {
                name = "WipeSpriteAlpha"
              , filterMode = FilterMode.Bilinear
              , wrapMode = TextureWrapMode.Clamp
              , hideFlags = HideFlags.HideAndDontSave
            };

            var mesh = new Mesh { name = "WipeSpriteGeometry", hideFlags = HideFlags.HideAndDontSave };

            try {
                if (!Alpha.Create()) throw new InvalidOperationException("Wipe2D: could not create the sprite alpha texture.");

                var triangles = new int[indices.Length];
                for (var i = 0; i < indices.Length; i++) triangles[i] = indices[i];

                mesh.vertices = positions;
                mesh.uv = uv;
                mesh.triangles = triangles;

                material.SetTexture("_SpriteTex", sprite.texture);

                using var cmd = new CommandBuffer { name = "WipeSpriteAlpha" };
                cmd.SetRenderTarget(Alpha);
                cmd.ClearRenderTarget(false, true, Color.clear);
                cmd.SetViewProjectionMatrices(Matrix4x4.identity, Matrix4x4.Ortho(0, 1, 0, 1, -1, 1));
                cmd.DrawMesh(mesh, Matrix4x4.identity, material, 0, 4);
                Graphics.ExecuteCommandBuffer(cmd);
            } catch {
                Release();
                throw;
            } finally {
                WipeMask.SafeDestroy(mesh);
            }

            static Matrix4x4 Map(Vector2[] uv, Vector3[] positions, ushort[] indices) {
                for (var i = 0; i < indices.Length; i += 3) {
                    var a = indices[i];
                    var b = indices[i + 1];
                    var c = indices[i + 2];
                    var u = Basis(uv[a], uv[b], uv[c]);
                    if (Mathf.Abs(u.determinant) < 1e-12f) continue;

                    return Basis(positions[a], positions[b], positions[c]) * u.inverse;
                }

                throw new InvalidOperationException("Wipe2D: sprite has no nondegenerate UV triangle.");

                static Matrix4x4 Basis(Vector2 a, Vector2 b, Vector2 c) {
                    var matrix = Matrix4x4.identity;
                    matrix.SetColumn(0, new Vector4(b.x - a.x, b.y - a.y, 0, 0));
                    matrix.SetColumn(1, new Vector4(c.x - a.x, c.y - a.y, 0, 0));
                    matrix.SetColumn(3, new Vector4(a.x, a.y, 0, 1));
                    return matrix;
                }
            }
        }

        public void Release() {
            Alpha.Release();
            WipeMask.SafeDestroy(Alpha);
        }
    }
}