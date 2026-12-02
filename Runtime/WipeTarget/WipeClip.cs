using UnityEngine;

namespace RiseOn.Wipe2D {
    /// <summary>
    /// A shape baked into the mask at init: only where it passes does the sprite count as wipeable.<br/>
    /// Any sprite placed anywhere works, as long as the owner can map its mask UV into the clip's UV.
    /// </summary>
    internal readonly struct WipeClip {
        public readonly Sprite Sprite;
        public readonly Matrix4x4 MaskUVToClipUV;
        public readonly float Cutoff;
        public readonly bool Inside;

        // A null sprite uses a white rectangle; cutoff 0 passes the whole rect.
        public static WipeClip None => new(null, Matrix4x4.identity, 0f, true);

        public WipeClip(Sprite sprite, Matrix4x4 maskUVToClipUV, float cutoff, bool inside) {
            Sprite = sprite;
            MaskUVToClipUV = maskUVToClipUV;
            Cutoff = cutoff;
            Inside = inside;
        }
    }
}